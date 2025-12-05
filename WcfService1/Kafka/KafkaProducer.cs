using System;
using System.Threading.Tasks;
using Confluent.Kafka;
using System.Configuration;
using Newtonsoft.Json;
using System.Diagnostics;
using System.Collections.Generic;

namespace WcfService1.Kafka
{
    /// <summary>
    /// Producer de Kafka para envío de mensajes del sistema hospitalario
    /// </summary>
    public class KafkaProducer : IDisposable
    {
        private readonly IProducer<string, string> _producer;
        private readonly string _bootstrapServers;
        private readonly int _maxRetries;
        private readonly int _retryDelayMs;
        private bool _disposed = false;

        // Topics específicos del sistema
        public const string TOPIC_CENTROS_MEDICOS = "centros-medicos-nuevos";
        public const string TOPIC_MEDICOS_REGISTRADOS = "medicos-registrados";
        public const string TOPIC_CONSULTAS_CREADAS = "consultas-creadas";
        public const string TOPIC_EMPLEADOS_EVENTOS = "empleados-eventos";
        public const string TOPIC_ESPECIALIDADES_EVENTOS = "especialidades-eventos";
        public const string TOPIC_CIUDADES_EVENTOS = "ciudades-eventos";

        public KafkaProducer()
        {
            _bootstrapServers = ConfigurationManager.AppSettings["KafkaBootstrapServers"] ?? "localhost:9092";
            _maxRetries = int.Parse(ConfigurationManager.AppSettings["KafkaMaxRetries"] ?? "3");
            _retryDelayMs = int.Parse(ConfigurationManager.AppSettings["KafkaRetryDelayMs"] ?? "1000");
            
            var config = new ProducerConfig
            {
                BootstrapServers = _bootstrapServers,
                ClientId = "wcf-hospital-service",
                
                // Configuración de confirmación - All para máxima confiabilidad
                Acks = Acks.All,
                
                // Configuración de compresión para eficiencia
                CompressionType = CompressionType.Snappy,
                
                // Configuración de timeouts
                MessageTimeoutMs = 30000,
                RequestTimeoutMs = 10000,
                
                // Idempotencia para evitar duplicados
                EnableIdempotence = true,
                MaxInFlight = 5,
                
                // Configuración de reintentos
                MessageSendMaxRetries = 3,
                RetryBackoffMs = 1000,
                
                // Configuración de batching para mejor rendimiento
                LingerMs = 10,
                BatchSize = 16384,
                
                // Configuración de buffers
                QueueBufferingMaxMessages = 100000,
                QueueBufferingMaxKbytes = 1048576
            };

            _producer = new ProducerBuilder<string, string>(config)
                .SetErrorHandler((_, e) =>
                {
                    LogError($"Error en Kafka Producer: {e.Reason} - Code: {e.Code}");
                })
                .SetLogHandler((_, log) =>
                {
                    if (log.Level <= SyslogLevel.Warning)
                    {
                        LogWarning($"Kafka Log [{log.Level}]: {log.Message}");
                    }
                })
                .Build();

            LogInfo($"Kafka Producer inicializado. Bootstrap Servers: {_bootstrapServers}");
        }

        #region Métodos Principales

        /// <summary>
        /// Envía un mensaje a un topic específico con retry logic
        /// </summary>
        public async Task<bool> SendMessageAsync(string topic, string key, object message)
        {
            if (string.IsNullOrWhiteSpace(topic))
                throw new ArgumentNullException(nameof(topic));

            if (message == null)
                throw new ArgumentNullException(nameof(message));

            int attempt = 0;
            Exception lastException = null;

            while (attempt < _maxRetries)
            {
                try
                {
                    attempt++;
                    
                    var jsonMessage = JsonConvert.SerializeObject(message, new JsonSerializerSettings
                    {
                        NullValueHandling = NullValueHandling.Ignore,
                        DateFormatString = "yyyy-MM-ddTHH:mm:ss.fffZ"
                    });

                    var kafkaMessage = new Message<string, string>
                    {
                        Key = key ?? Guid.NewGuid().ToString(),
                        Value = jsonMessage,
                        Timestamp = Timestamp.Default,
                        Headers = new Headers
                        {
                            { "source", System.Text.Encoding.UTF8.GetBytes("WcfService1") },
                            { "timestamp", System.Text.Encoding.UTF8.GetBytes(DateTime.UtcNow.ToString("o")) },
                            { "attempt", System.Text.Encoding.UTF8.GetBytes(attempt.ToString()) }
                        }
                    };

                    var result = await _producer.ProduceAsync(topic, kafkaMessage);
                    
                    if (result.Status == PersistenceStatus.Persisted)
                    {
                        LogInfo($"✓ Mensaje enviado - Topic: {topic}, Key: {key}, Partition: {result.Partition}, Offset: {result.Offset}, Attempt: {attempt}");
                        return true;
                    }
                    else
                    {
                        LogWarning($"Mensaje no persistido - Status: {result.Status}, Topic: {topic}, Attempt: {attempt}");
                    }
                }
                catch (ProduceException<string, string> ex)
                {
                    lastException = ex;
                    LogError($"ProduceException en intento {attempt}/{_maxRetries} - Topic: {topic}, Error: {ex.Error.Reason}");
                    
                    if (attempt < _maxRetries)
                    {
                        await Task.Delay(_retryDelayMs * attempt);
                    }
                }
                catch (Exception ex)
                {
                    lastException = ex;
                    LogError($"Exception en intento {attempt}/{_maxRetries} - Topic: {topic}, Error: {ex.Message}");
                    
                    if (attempt < _maxRetries)
                    {
                        await Task.Delay(_retryDelayMs * attempt);
                    }
                }
            }

            LogError($"✗ Falló el envío después de {_maxRetries} intentos - Topic: {topic}, Key: {key}");
            LogError($"  Última excepción: {lastException?.Message}");
            return false;
        }

        /// <summary>
        /// Envía un mensaje a un topic con valor genérico (sin retry adicional)
        /// </summary>
        public async Task<bool> PublishEventAsync(string topic, string key, object data)
        {
            return await SendMessageAsync(topic, key, data);
        }

        /// <summary>
        /// Publica un evento CRUD genérico
        /// </summary>
        public async Task<bool> PublishCrudEventAsync(string entity, string operation, int entityId, object data)
        {
            var topic = $"hospital-{entity.ToLower()}-events";
            var key = $"{entity}:{entityId}";
            
            var eventData = new CrudEvent
            {
                Entity = entity,
                Operation = operation, // CREATE, UPDATE, DELETE
                EntityId = entityId,
                Timestamp = DateTime.UtcNow,
                Data = data,
                Source = "WcfService1",
                Version = "1.0"
            };

            return await SendMessageAsync(topic, key, eventData);
        }

        #endregion

        #region Métodos Específicos por Topic

        /// <summary>
        /// Envía notificación de nuevo centro médico
        /// </summary>
        public async Task<bool> SendCentroMedicoNuevoAsync(int centroMedicoId, string nombre, string ciudad, string operacion = "CREATE")
        {
            var mensaje = new
            {
                CentroMedicoId = centroMedicoId,
                Nombre = nombre,
                Ciudad = ciudad,
                Operacion = operacion,
                Timestamp = DateTime.UtcNow,
                Source = "AdminService"
            };

            var key = $"centro-medico:{centroMedicoId}";
            var success = await SendMessageAsync(TOPIC_CENTROS_MEDICOS, key, mensaje);
            
            if (success)
            {
                LogInfo($"Centro médico notificado: {nombre} ({operacion})");
            }
            
            return success;
        }

        /// <summary>
        /// Envía notificación de médico registrado
        /// </summary>
        public async Task<bool> SendMedicoRegistradoAsync(int medicoId, string nombreCompleto, string especialidad, string centroMedico, string operacion = "CREATE")
        {
            var mensaje = new
            {
                MedicoId = medicoId,
                NombreCompleto = nombreCompleto,
                Especialidad = especialidad,
                CentroMedico = centroMedico,
                Operacion = operacion,
                Timestamp = DateTime.UtcNow,
                Source = "AdminService"
            };

            var key = $"medico:{medicoId}";
            var success = await SendMessageAsync(TOPIC_MEDICOS_REGISTRADOS, key, mensaje);
            
            if (success)
            {
                LogInfo($"Médico notificado: {nombreCompleto} ({operacion})");
            }
            
            return success;
        }

        /// <summary>
        /// Envía notificación de consulta médica creada
        /// </summary>
        public async Task<bool> SendConsultaCreadaAsync(int consultaId, int medicoId, int pacienteId, DateTime fecha)
        {
            var mensaje = new
            {
                ConsultaId = consultaId,
                MedicoId = medicoId,
                PacienteId = pacienteId,
                Fecha = fecha,
                Timestamp = DateTime.UtcNow,
                Source = "AdminService"
            };

            var key = $"consulta:{consultaId}";
            var success = await SendMessageAsync(TOPIC_CONSULTAS_CREADAS, key, mensaje);
            
            if (success)
            {
                LogInfo($"Consulta notificada: ID {consultaId}");
            }
            
            return success;
        }

        /// <summary>
        /// Envía notificación de empleado
        /// </summary>
        public async Task<bool> SendEmpleadoEventoAsync(int empleadoId, string nombreCompleto, string cargo, string operacion)
        {
            var mensaje = new
            {
                EmpleadoId = empleadoId,
                NombreCompleto = nombreCompleto,
                Cargo = cargo,
                Operacion = operacion,
                Timestamp = DateTime.UtcNow,
                Source = "AdminService"
            };

            var key = $"empleado:{empleadoId}";
            return await SendMessageAsync(TOPIC_EMPLEADOS_EVENTOS, key, mensaje);
        }

        /// <summary>
        /// Envía múltiples mensajes en lote
        /// </summary>
        public async Task<BatchResult> SendBatchMessagesAsync(string topic, List<KeyValuePair<string, object>> messages)
        {
            var result = new BatchResult
            {
                TotalMessages = messages.Count,
                SuccessCount = 0,
                FailureCount = 0,
                Errors = new List<string>()
            };

            foreach (var msg in messages)
            {
                try
                {
                    var success = await SendMessageAsync(topic, msg.Key, msg.Value);
                    if (success)
                    {
                        result.SuccessCount++;
                    }
                    else
                    {
                        result.FailureCount++;
                        result.Errors.Add($"Failed to send message with key: {msg.Key}");
                    }
                }
                catch (Exception ex)
                {
                    result.FailureCount++;
                    result.Errors.Add($"Exception for key {msg.Key}: {ex.Message}");
                }
            }

            LogInfo($"Batch enviado - Topic: {topic}, Total: {result.TotalMessages}, Success: {result.SuccessCount}, Failed: {result.FailureCount}");
            
            return result;
        }

        #endregion

        #region Métodos de Logging

        private void LogInfo(string message)
        {
            Debug.WriteLine($"[INFO] [KafkaProducer] {DateTime.Now:yyyy-MM-dd HH:mm:ss} - {message}");
            Trace.TraceInformation($"[KafkaProducer] {message}");
        }

        private void LogWarning(string message)
        {
            Debug.WriteLine($"[WARN] [KafkaProducer] {DateTime.Now:yyyy-MM-dd HH:mm:ss} - {message}");
            Trace.TraceWarning($"[KafkaProducer] {message}");
        }

        private void LogError(string message)
        {
            Debug.WriteLine($"[ERROR] [KafkaProducer] {DateTime.Now:yyyy-MM-dd HH:mm:ss} - {message}");
            Trace.TraceError($"[KafkaProducer] {message}");
        }

        #endregion

        #region Métodos de Utilidad

        /// <summary>
        /// Fuerza el envío de todos los mensajes pendientes
        /// </summary>
        public void Flush(TimeSpan timeout)
        {
            try
            {
                LogInfo($"Flushing producer con timeout de {timeout.TotalSeconds}s...");
                var remaining = _producer?.Flush(timeout) ?? 0;
                
                if (remaining > 0)
                {
                    LogWarning($"Quedaron {remaining} mensajes sin enviar después del flush");
                }
                else
                {
                    LogInfo("Flush completado exitosamente");
                }
            }
            catch (Exception ex)
            {
                LogError($"Error durante flush: {ex.Message}");
            }
        }

        /// <summary>
        /// Obtiene estadísticas del producer
        /// </summary>
        public string GetStatistics()
        {
            try
            {
                // Las estadísticas se obtienen a través del handler configurado
                return "Statistics available through SetStatisticsHandler";
            }
            catch (Exception ex)
            {
                LogError($"Error obteniendo estadísticas: {ex.Message}");
                return null;
            }
        }

        #endregion

        #region IDisposable

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                if (disposing)
                {
                    try
                    {
                        LogInfo("Disposing Kafka Producer...");
                        
                        // Flush con timeout de 10 segundos
                        _producer?.Flush(TimeSpan.FromSeconds(10));
                        
                        // Dispose del producer
                        _producer?.Dispose();
                        
                        LogInfo("Kafka Producer disposed exitosamente");
                    }
                    catch (Exception ex)
                    {
                        LogError($"Error durante dispose: {ex.Message}");
                    }
                }
                _disposed = true;
            }
        }

        ~KafkaProducer()
        {
            Dispose(false);
        }

        #endregion
    }

    #region Clases de Modelo

    /// <summary>
    /// Evento CRUD genérico
    /// </summary>
    public class CrudEvent
    {
        public string Entity { get; set; }
        public string Operation { get; set; }
        public int EntityId { get; set; }
        public DateTime Timestamp { get; set; }
        public object Data { get; set; }
        public string Source { get; set; }
        public string Version { get; set; }
    }

    /// <summary>
    /// Resultado de envío en lote
    /// </summary>
    public class BatchResult
    {
        public int TotalMessages { get; set; }
        public int SuccessCount { get; set; }
        public int FailureCount { get; set; }
        public List<string> Errors { get; set; }

        public bool IsSuccess => FailureCount == 0;
        public double SuccessRate => TotalMessages > 0 ? (double)SuccessCount / TotalMessages * 100 : 0;
    }

    /// <summary>
    /// Evento Kafka (compatibilidad con código existente)
    /// </summary>
    public class KafkaEvent
    {
        public string Entity { get; set; }
        public string Operation { get; set; }
        public int EntityId { get; set; }
        public DateTime Timestamp { get; set; }
        public object Data { get; set; }
    }

    #endregion
}
