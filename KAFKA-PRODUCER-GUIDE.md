# ============================================
# KAFKA PRODUCER - Documentación Completa
# ============================================

## 🚀 Características Implementadas

### ✅ Configuración Robusta
- **Acks.All**: Confirmación de todos los brokers (máxima confiabilidad)
- **Compression**: Snappy para mejor rendimiento
- **Idempotencia**: Evita mensajes duplicados
- **Batching**: Optimización de envío en lotes

### ✅ Retry Logic
- **Reintentos automáticos**: Configurable (default: 3 intentos)
- **Backoff exponencial**: Delay creciente entre reintentos
- **Logging detallado**: Registro de cada intento

### ✅ Topics Específicos

#### 1. centros-medicos-nuevos
```csharp
await kafkaProducer.SendCentroMedicoNuevoAsync(
    centroMedicoId: 1,
    nombre: "Hospital Metropolitano",
    ciudad: "Quito",
    operacion: "CREATE"
);
```

**Formato del mensaje:**
```json
{
  "CentroMedicoId": 1,
  "Nombre": "Hospital Metropolitano",
  "Ciudad": "Quito",
  "Operacion": "CREATE",
  "Timestamp": "2024-12-05T10:30:00Z",
  "Source": "AdminService"
}
```

#### 2. medicos-registrados
```csharp
await kafkaProducer.SendMedicoRegistradoAsync(
    medicoId: 1,
    nombreCompleto: "Dr. Carlos Pérez",
    especialidad: "Cardiología",
    centroMedico: "Hospital Metropolitano",
    operacion: "CREATE"
);
```

**Formato del mensaje:**
```json
{
  "MedicoId": 1,
  "NombreCompleto": "Dr. Carlos Pérez",
  "Especialidad": "Cardiología",
  "CentroMedico": "Hospital Metropolitano",
  "Operacion": "CREATE",
  "Timestamp": "2024-12-05T10:30:00Z",
  "Source": "AdminService"
}
```

#### 3. consultas-creadas
```csharp
await kafkaProducer.SendConsultaCreadaAsync(
    consultaId: 1,
    medicoId: 1,
    pacienteId: 1,
    fecha: DateTime.Now
);
```

**Formato del mensaje:**
```json
{
  "ConsultaId": 1,
  "MedicoId": 1,
  "PacienteId": 1,
  "Fecha": "2024-12-05T10:30:00Z",
  "Timestamp": "2024-12-05T10:30:00Z",
  "Source": "AdminService"
}
```

## 📝 Configuración en Web.config

```xml
<appSettings>
  <!-- Servidor Kafka -->
  <add key="KafkaBootstrapServers" value="localhost:9092" />
  
  <!-- Configuración de reintentos -->
  <add key="KafkaMaxRetries" value="3" />
  <add key="KafkaRetryDelayMs" value="1000" />
  
  <!-- Habilitar logging -->
  <add key="KafkaEnableLogging" value="true" />
</appSettings>
```

## 🔧 Uso en el Servicio WCF

### Ejemplo 1: Crear Centro Médico

```csharp
public async Task<OperationResult<int>> CrearCentroMedico(CentroMedicoDTO centroMedico)
{
    // ... código de validación y guardado en BD ...
    
    int nuevoId = 123; // ID obtenido de la BD
    
    // Enviar notificación a Kafka
    await _kafkaProducer.SendCentroMedicoNuevoAsync(
        nuevoId,
        centroMedico.Nombre,
        "Quito", // Nombre de la ciudad
        "CREATE"
    );
    
    return CreateSuccessResult(nuevoId, "Centro médico creado");
}
```

### Ejemplo 2: Actualizar Médico

```csharp
public async Task<OperationResult<bool>> ActualizarMedico(MedicoDTO medico)
{
    // ... código de actualización en BD ...
    
    // Notificar cambio en Kafka
    await _kafkaProducer.SendMedicoRegistradoAsync(
        medico.Id,
        $"{medico.Nombre} {medico.Apellido}",
        medico.EspecialidadNombre,
        medico.CentroMedicoNombre,
        "UPDATE"
    );
    
    return CreateSuccessResult(true, "Médico actualizado");
}
```

### Ejemplo 3: Envío en Lote

```csharp
var mensajes = new List<KeyValuePair<string, object>>();

mensajes.Add(new KeyValuePair<string, object>(
    "centro:1",
    new { Id = 1, Nombre = "Hospital A" }
));

mensajes.Add(new KeyValuePair<string, object>(
    "centro:2",
    new { Id = 2, Nombre = "Hospital B" }
));

var resultado = await _kafkaProducer.SendBatchMessagesAsync(
    "centros-medicos-nuevos",
    mensajes
);

Console.WriteLine($"Enviados: {resultado.SuccessCount}/{resultado.TotalMessages}");
```

## 🧪 Pruebas

### 1. Crear Topics

```bash
bash monitor-kafka.sh
# Seleccionar opción 8 (Crear topics)
```

O manualmente:
```bash
docker exec kafka kafka-topics --create \
  --bootstrap-server localhost:9092 \
  --topic centros-medicos-nuevos \
  --partitions 3 \
  --replication-factor 1
```

### 2. Monitorear Mensajes

```bash
# Opción A: Script interactivo
bash monitor-kafka.sh
# Seleccionar topic a monitorear

# Opción B: Comando directo
docker exec -it kafka kafka-console-consumer \
  --bootstrap-server localhost:9092 \
  --topic centros-medicos-nuevos \
  --from-beginning \
  --property print.timestamp=true \
  --property print.key=true
```

### 3. Verificar Mensajes con jq (formato JSON)

```bash
docker exec kafka kafka-console-consumer \
  --bootstrap-server localhost:9092 \
  --topic medicos-registrados \
  --from-beginning | jq '.'
```

## 📊 Logging

El KafkaProducer registra eventos en diferentes niveles:

### INFO
- Inicialización del producer
- Mensajes enviados exitosamente
- Flush completado

**Ejemplo:**
```
[INFO] [KafkaProducer] 2024-12-05 10:30:00 - Kafka Producer inicializado. Bootstrap Servers: localhost:9092
[INFO] [KafkaProducer] 2024-12-05 10:30:15 - ✓ Mensaje enviado - Topic: centros-medicos-nuevos, Key: centro-medico:1, Partition: 0, Offset: 42, Attempt: 1
```

### WARNING
- Mensajes no persistidos
- Reintentos en progreso

**Ejemplo:**
```
[WARN] [KafkaProducer] 2024-12-05 10:30:20 - Mensaje no persistido - Status: NotPersisted, Topic: medicos-registrados, Attempt: 2
```

### ERROR
- Fallos en el envío
- Excepciones

**Ejemplo:**
```
[ERROR] [KafkaProducer] 2024-12-05 10:30:25 - ProduceException en intento 1/3 - Topic: consultas-creadas, Error: Broker not available
[ERROR] [KafkaProducer] 2024-12-05 10:30:30 - ✗ Falló el envío después de 3 intentos - Topic: consultas-creadas, Key: consulta:123
```

## 🔍 Debugging

### Ver estadísticas de Kafka

```bash
docker exec kafka kafka-run-class kafka.tools.ConsumerGroupCommand \
  --bootstrap-server localhost:9092 \
  --describe \
  --group wcf-hospital-service
```

### Ver información del topic

```bash
docker exec kafka kafka-topics \
  --bootstrap-server localhost:9092 \
  --describe \
  --topic centros-medicos-nuevos
```

### Ver mensajes con offset específico

```bash
docker exec kafka kafka-console-consumer \
  --bootstrap-server localhost:9092 \
  --topic medicos-registrados \
  --partition 0 \
  --offset 10 \
  --max-messages 5
```

## ⚡ Optimización de Rendimiento

### 1. Ajustar Batching

```csharp
// En ProducerConfig
LingerMs = 10,        // Esperar 10ms para agrupar mensajes
BatchSize = 16384,    // Tamaño máximo de batch en bytes
```

### 2. Ajustar Compresión

```csharp
CompressionType = CompressionType.Snappy  // Snappy (rápido)
// O
CompressionType = CompressionType.Gzip    // Gzip (mejor compresión)
// O
CompressionType = CompressionType.Lz4     // LZ4 (balance)
```

### 3. Ajustar Acks

```csharp
Acks = Acks.All      // Máxima confiabilidad (más lento)
Acks = Acks.Leader   // Balance
Acks = Acks.None     // Máxima velocidad (sin garantías)
```

## 🚨 Manejo de Errores

### Códigos de Error Comunes

1. **BROKER_NOT_AVAILABLE**: Kafka no está corriendo
   ```bash
   docker-compose restart kafka
   ```

2. **UNKNOWN_TOPIC_OR_PARTITION**: Topic no existe
   ```bash
   docker exec kafka kafka-topics --create --bootstrap-server localhost:9092 --topic <topic-name>
   ```

3. **MESSAGE_TOO_LARGE**: Mensaje excede el tamaño máximo
   - Reducir el tamaño del mensaje
   - Aumentar `max.message.bytes` en Kafka

4. **REQUEST_TIMED_OUT**: Timeout en la solicitud
   - Aumentar `RequestTimeoutMs`
   - Verificar conectividad de red

## 📈 Métricas Disponibles

### BatchResult

```csharp
var resultado = await producer.SendBatchMessagesAsync(topic, mensajes);

Console.WriteLine($"Total: {resultado.TotalMessages}");
Console.WriteLine($"Exitosos: {resultado.SuccessCount}");
Console.WriteLine($"Fallidos: {resultado.FailureCount}");
Console.WriteLine($"Tasa de éxito: {resultado.SuccessRate}%");

foreach (var error in resultado.Errors)
{
    Console.WriteLine($"Error: {error}");
}
```

## 🔒 Producción

### Cambios recomendados para producción:

1. **Usar TLS/SSL**
```xml
<add key="KafkaBootstrapServers" value="kafka.production.com:9093" />
<add key="KafkaSaslMechanism" value="PLAIN" />
<add key="KafkaSecurityProtocol" value="SASL_SSL" />
```

2. **Aumentar reintentos**
```xml
<add key="KafkaMaxRetries" value="10" />
<add key="KafkaRetryDelayMs" value="2000" />
```

3. **Configurar logging externo**
```csharp
// Usar Serilog, NLog, o log4net en lugar de Debug/Trace
```

4. **Monitoreo con Prometheus**
```csharp
// Integrar métricas de Kafka con Prometheus.Net
```

## 📚 Recursos Adicionales

- [Confluent Kafka .NET Documentation](https://docs.confluent.io/kafka-clients/dotnet/current/overview.html)
- [Kafka Producer Configuration](https://kafka.apache.org/documentation/#producerconfigs)
- [Best Practices](https://docs.confluent.io/platform/current/clients/producer.html)
