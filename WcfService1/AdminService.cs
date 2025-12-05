using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using WcfService1.Database;
using WcfService1.Kafka;
using System.Text.RegularExpressions;

namespace WcfService1
{
    public partial class AdminService : IAdminService
    {
        private readonly DatabaseConnection _dbConnection;
        private readonly KafkaProducer _kafkaProducer;

        public AdminService()
        {
            _dbConnection = new DatabaseConnection();
            _kafkaProducer = new KafkaProducer();
        }

        #region Métodos Auxiliares

        private OperationResult<T> CreateSuccessResult<T>(T data, string message = "Operación exitosa")
        {
            return new OperationResult<T>
            {
                Success = true,
                Message = message,
                Data = data,
                ErrorCode = null
            };
        }

        private OperationResult<T> CreateErrorResult<T>(string message, string errorCode = "ERROR")
        {
            return new OperationResult<T>
            {
                Success = false,
                Message = message,
                Data = default(T),
                ErrorCode = errorCode
            };
        }

        private bool ValidarEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            try
            {
                var regex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");
                return regex.IsMatch(email);
            }
            catch
            {
                return false;
            }
        }

        private bool ValidarCedula(string cedula)
        {
            if (string.IsNullOrWhiteSpace(cedula))
                return false;

            return cedula.Length == 10 && cedula.All(char.IsDigit);
        }

        #endregion

        #region Ciudades

        public async Task<OperationResult<List<CiudadDTO>>> ObtenerCiudades()
        {
            try
            {
                var ciudades = new List<CiudadDTO>();

                using (var connection = await _dbConnection.GetConnectionAsync())
                {
                    var query = "SELECT id, nombre, created_at, updated_at FROM ciudad ORDER BY nombre";

                    using (var command = new MySqlCommand(query, connection))
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            ciudades.Add(new CiudadDTO
                            {
                                Id = reader.GetInt32ByName("id"),
                                Nombre = reader.GetStringByName("nombre"),
                                CreatedAt = reader.IsDBNull(reader.GetOrdinal("created_at")) ? null : (DateTime?)reader.GetDateTimeByName("created_at"),
                                UpdatedAt = reader.IsDBNull(reader.GetOrdinal("updated_at")) ? null : (DateTime?)reader.GetDateTimeByName("updated_at")
                            });
                        }
                    }
                }

                return CreateSuccessResult(ciudades, $"Se encontraron {ciudades.Count} ciudades");
            }
            catch (Exception ex)
            {
                return CreateErrorResult<List<CiudadDTO>>($"Error al obtener ciudades: {ex.Message}", "DB_ERROR");
            }
        }

        public async Task<OperationResult<CiudadDTO>> ObtenerCiudadPorId(int id)
        {
            try
            {
                if (id <= 0)
                    return CreateErrorResult<CiudadDTO>("El ID de la ciudad debe ser mayor a 0", "INVALID_ID");

                CiudadDTO ciudad = null;

                using (var connection = await _dbConnection.GetConnectionAsync())
                {
                    var query = "SELECT id, nombre, created_at, updated_at FROM ciudad WHERE id = @id";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@id", id);

                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                ciudad = new CiudadDTO
                                {
                                    Id = reader.GetInt32ByName("id"),
                                    Nombre = reader.GetStringByName("nombre"),
                                    CreatedAt = reader.IsDBNull(reader.GetOrdinal("created_at")) ? null : (DateTime?)reader.GetDateTimeByName("created_at"),
                                    UpdatedAt = reader.IsDBNull(reader.GetOrdinal("updated_at")) ? null : (DateTime?)reader.GetDateTimeByName("updated_at")
                                };
                            }
                        }
                    }
                }

                if (ciudad == null)
                    return CreateErrorResult<CiudadDTO>($"No se encontró la ciudad con ID {id}", "NOT_FOUND");

                return CreateSuccessResult(ciudad, "Ciudad encontrada");
            }
            catch (Exception ex)
            {
                return CreateErrorResult<CiudadDTO>($"Error al obtener ciudad: {ex.Message}", "DB_ERROR");
            }
        }

        public async Task<OperationResult<int>> CrearCiudad(CiudadDTO ciudad)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"[CrearCiudad] Inicio - Ciudad: {ciudad?.Nombre}, Id: {ciudad?.Id}, CreatedAt: {ciudad?.CreatedAt}, UpdatedAt: {ciudad?.UpdatedAt}");

                // Validaciones
                if (ciudad == null)
                    return CreateErrorResult<int>("Los datos de la ciudad son requeridos", "INVALID_DATA");

                if (string.IsNullOrWhiteSpace(ciudad.Nombre))
                    return CreateErrorResult<int>("El nombre de la ciudad es requerido", "INVALID_DATA");

                // Limpiar campos de timestamp (solo lectura)
                ciudad.CreatedAt = null;
                ciudad.UpdatedAt = null;

                System.Diagnostics.Debug.WriteLine($"[CrearCiudad] Después de limpiar - CreatedAt: {ciudad.CreatedAt}, UpdatedAt: {ciudad.UpdatedAt}");

                int nuevoId = 0;

                using (var connection = await _dbConnection.GetConnectionAsync())
                {
                    var query = "INSERT INTO ciudad (nombre) VALUES (@nombre); SELECT LAST_INSERT_ID();";

                    System.Diagnostics.Debug.WriteLine($"[CrearCiudad] Query: {query}, Parámetro: {ciudad.Nombre.Trim()}");

                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@nombre", ciudad.Nombre.Trim());

                        System.Diagnostics.Debug.WriteLine($"[CrearCiudad] Antes de ExecuteScalarAsync");
                        nuevoId = Convert.ToInt32(await command.ExecuteScalarAsync());
                        System.Diagnostics.Debug.WriteLine($"[CrearCiudad] Después de ExecuteScalarAsync - ID: {nuevoId}");
                    }
                }

                // Publicar evento en Kafka
                var kafkaData = new { Id = nuevoId, Nombre = ciudad.Nombre.Trim() };
                await _kafkaProducer.PublishCrudEventAsync("Ciudad", "CREATE", nuevoId, kafkaData);

                return CreateSuccessResult(nuevoId, $"Ciudad creada exitosamente con ID {nuevoId}");
            }
            catch (MySqlException ex) when (ex.Number == 1062) // Duplicate entry
            {
                System.Diagnostics.Debug.WriteLine($"[CrearCiudad] MySqlException 1062: {ex.Message}");
                return CreateErrorResult<int>("Ya existe una ciudad con ese nombre", "DUPLICATE_ENTRY");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[CrearCiudad] Exception: {ex.GetType().Name} - {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"[CrearCiudad] StackTrace: {ex.StackTrace}");
                return CreateErrorResult<int>($"Error al crear ciudad: {ex.Message}", "DB_ERROR");
            }
        }

        public async Task<OperationResult<bool>> ActualizarCiudad(CiudadDTO ciudad)
        {
            try
            {
                // Validaciones
                if (ciudad == null)
                    return CreateErrorResult<bool>("Los datos de la ciudad son requeridos", "INVALID_DATA");

                if (ciudad.Id <= 0)
                    return CreateErrorResult<bool>("El ID de la ciudad debe ser mayor a 0", "INVALID_ID");

                if (string.IsNullOrWhiteSpace(ciudad.Nombre))
                    return CreateErrorResult<bool>("El nombre de la ciudad es requerido", "INVALID_DATA");

                // Limpiar campos de timestamp (solo lectura)
                ciudad.CreatedAt = null;
                ciudad.UpdatedAt = null;

                int rowsAffected = 0;

                using (var connection = await _dbConnection.GetConnectionAsync())
                {
                    var query = "UPDATE ciudad SET nombre = @nombre WHERE id = @id";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@id", ciudad.Id);
                        command.Parameters.AddWithValue("@nombre", ciudad.Nombre.Trim());

                        rowsAffected = await command.ExecuteNonQueryAsync();
                    }
                }

                if (rowsAffected == 0)
                    return CreateErrorResult<bool>($"No se encontró la ciudad con ID {ciudad.Id}", "NOT_FOUND");

                // Publicar evento en Kafka
                var kafkaData = new { Id = ciudad.Id, Nombre = ciudad.Nombre.Trim() };
                await _kafkaProducer.PublishCrudEventAsync("Ciudad", "UPDATE", ciudad.Id, kafkaData);

                return CreateSuccessResult(true, "Ciudad actualizada exitosamente");
            }
            catch (MySqlException ex) when (ex.Number == 1062)
            {
                return CreateErrorResult<bool>("Ya existe una ciudad con ese nombre", "DUPLICATE_ENTRY");
            }
            catch (Exception ex)
            {
                return CreateErrorResult<bool>($"Error al actualizar ciudad: {ex.Message}", "DB_ERROR");
            }
        }

        public async Task<OperationResult<bool>> EliminarCiudad(int id)
        {
            try
            {
                if (id <= 0)
                    return CreateErrorResult<bool>("El ID de la ciudad debe ser mayor a 0", "INVALID_ID");

                int rowsAffected = 0;

                using (var connection = await _dbConnection.GetConnectionAsync())
                {
                    var query = "DELETE FROM ciudad WHERE id = @id";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@id", id);

                        rowsAffected = await command.ExecuteNonQueryAsync();
                    }
                }

                if (rowsAffected == 0)
                    return CreateErrorResult<bool>($"No se encontró la ciudad con ID {id}", "NOT_FOUND");

                // Publicar evento en Kafka
                await _kafkaProducer.PublishCrudEventAsync("Ciudad", "DELETE", id, new { Id = id });

                return CreateSuccessResult(true, "Ciudad eliminada exitosamente");
            }
            catch (MySqlException ex) when (ex.Number == 1451) // Foreign key constraint
            {
                return CreateErrorResult<bool>("No se puede eliminar la ciudad porque tiene centros médicos asociados", "FOREIGN_KEY_CONSTRAINT");
            }
            catch (Exception ex)
            {
                return CreateErrorResult<bool>($"Error al eliminar ciudad: {ex.Message}", "DB_ERROR");
            }
        }

        #endregion

        #region Centros Médicos

        public async Task<OperationResult<List<CentroMedicoDTO>>> ObtenerCentrosMedicos()
        {
            try
            {
                var centros = new List<CentroMedicoDTO>();

                using (var connection = await _dbConnection.GetConnectionAsync())
                {
                    var query = @"SELECT cm.id, cm.nombre, cm.direccion, cm.ciudad_id, 
                                        cm.telefono, cm.email, cm.created_at, cm.updated_at,
                                        c.nombre AS ciudad_nombre
                                 FROM centro_medico cm
                                 INNER JOIN ciudad c ON cm.ciudad_id = c.id
                                 ORDER BY cm.nombre";

                    using (var command = new MySqlCommand(query, connection))
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            centros.Add(new CentroMedicoDTO
                            {
                                Id = reader.GetInt32ByName("id"),
                                Nombre = reader.GetStringByName("nombre"),
                                Direccion = reader.GetStringByName("direccion"),
                                CiudadId = reader.GetInt32ByName("ciudad_id"),
                                CiudadNombre = reader.GetStringByName("ciudad_nombre"),
                                Telefono = reader.IsDBNull(reader.GetOrdinal("telefono")) ? null : reader.GetStringByName("telefono"),
                                Email = reader.IsDBNull(reader.GetOrdinal("email")) ? null : reader.GetStringByName("email"),
                                CreatedAt = reader.IsDBNull(reader.GetOrdinal("created_at")) ? null : (DateTime?)reader.GetDateTimeByName("created_at"),
                                UpdatedAt = reader.IsDBNull(reader.GetOrdinal("updated_at")) ? null : (DateTime?)reader.GetDateTimeByName("updated_at")
                            });
                        }
                    }
                }

                return CreateSuccessResult(centros, $"Se encontraron {centros.Count} centros médicos");
            }
            catch (Exception ex)
            {
                return CreateErrorResult<List<CentroMedicoDTO>>($"Error al obtener centros médicos: {ex.Message}", "DB_ERROR");
            }
        }

        public async Task<OperationResult<CentroMedicoDTO>> ObtenerCentroMedicoPorId(int id)
        {
            try
            {
                if (id <= 0)
                    return CreateErrorResult<CentroMedicoDTO>("El ID del centro médico debe ser mayor a 0", "INVALID_ID");

                CentroMedicoDTO centro = null;

                using (var connection = await _dbConnection.GetConnectionAsync())
                {
                    var query = @"SELECT cm.id, cm.nombre, cm.direccion, cm.ciudad_id, 
                                        cm.telefono, cm.email, cm.created_at, cm.updated_at,
                                        c.nombre AS ciudad_nombre
                                 FROM centro_medico cm
                                 INNER JOIN ciudad c ON cm.ciudad_id = c.id
                                 WHERE cm.id = @id";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@id", id);

                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                centro = new CentroMedicoDTO
                                {
                                    Id = reader.GetInt32ByName("id"),
                                    Nombre = reader.GetStringByName("nombre"),
                                    Direccion = reader.GetStringByName("direccion"),
                                    CiudadId = reader.GetInt32ByName("ciudad_id"),
                                    CiudadNombre = reader.GetStringByName("ciudad_nombre"),
                                    Telefono = reader.IsDBNull(reader.GetOrdinal("telefono")) ? null : reader.GetStringByName("telefono"),
                                    Email = reader.IsDBNull(reader.GetOrdinal("email")) ? null : reader.GetStringByName("email"),
                                    CreatedAt = reader.IsDBNull(reader.GetOrdinal("created_at")) ? null : (DateTime?)reader.GetDateTimeByName("created_at"),
                                    UpdatedAt = reader.IsDBNull(reader.GetOrdinal("updated_at")) ? null : (DateTime?)reader.GetDateTimeByName("updated_at")
                                };
                            }
                        }
                    }
                }

                if (centro == null)
                    return CreateErrorResult<CentroMedicoDTO>($"No se encontró el centro médico con ID {id}", "NOT_FOUND");

                return CreateSuccessResult(centro, "Centro médico encontrado");
            }
            catch (Exception ex)
            {
                return CreateErrorResult<CentroMedicoDTO>($"Error al obtener centro médico: {ex.Message}", "DB_ERROR");
            }
        }

        public async Task<OperationResult<int>> CrearCentroMedico(CentroMedicoDTO centroMedico)
        {
            try
            {
                // Validaciones
                if (centroMedico == null)
                    return CreateErrorResult<int>("Los datos del centro médico son requeridos", "INVALID_DATA");

                if (string.IsNullOrWhiteSpace(centroMedico.Nombre))
                    return CreateErrorResult<int>("El nombre del centro médico es requerido", "INVALID_DATA");

                if (string.IsNullOrWhiteSpace(centroMedico.Direccion))
                    return CreateErrorResult<int>("La dirección es requerida", "INVALID_DATA");

                if (centroMedico.CiudadId <= 0)
                    return CreateErrorResult<int>("Debe seleccionar una ciudad válida", "INVALID_DATA");

                if (!string.IsNullOrWhiteSpace(centroMedico.Email) && !ValidarEmail(centroMedico.Email))
                    return CreateErrorResult<int>("El formato del correo electrónico no es válido", "INVALID_EMAIL");

                int nuevoId = 0;

                using (var connection = await _dbConnection.GetConnectionAsync())
                {
                    var query = @"INSERT INTO centro_medico (nombre, direccion, ciudad_id, telefono, email) 
                                 VALUES (@nombre, @direccion, @ciudadId, @telefono, @email); 
                                 SELECT LAST_INSERT_ID();";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@nombre", centroMedico.Nombre.Trim());
                        command.Parameters.AddWithValue("@direccion", centroMedico.Direccion.Trim());
                        command.Parameters.AddWithValue("@ciudadId", centroMedico.CiudadId);
                        command.Parameters.AddWithValue("@telefono", string.IsNullOrWhiteSpace(centroMedico.Telefono) ? (object)DBNull.Value : centroMedico.Telefono.Trim());
                        command.Parameters.AddWithValue("@email", string.IsNullOrWhiteSpace(centroMedico.Email) ? (object)DBNull.Value : centroMedico.Email.Trim());

                        nuevoId = Convert.ToInt32(await command.ExecuteScalarAsync());
                    }
                }

                // Publicar evento en Kafka con método específico
                await _kafkaProducer.SendCentroMedicoNuevoAsync(
                    nuevoId, 
                    centroMedico.Nombre, 
                    "N/A", // Se podría obtener el nombre de la ciudad
                    "CREATE"
                );

                return CreateSuccessResult(nuevoId, $"Centro médico creado exitosamente con ID {nuevoId}");
            }
            catch (MySqlException ex) when (ex.Number == 1452) // Foreign key constraint
            {
                return CreateErrorResult<int>("La ciudad seleccionada no existe", "FOREIGN_KEY_ERROR");
            }
            catch (Exception ex)
            {
                return CreateErrorResult<int>($"Error al crear centro médico: {ex.Message}", "DB_ERROR");
            }
        }

        public async Task<OperationResult<bool>> ActualizarCentroMedico(CentroMedicoDTO centroMedico)
        {
            try
            {
                // Validaciones
                if (centroMedico == null)
                    return CreateErrorResult<bool>("Los datos del centro médico son requeridos", "INVALID_DATA");

                if (centroMedico.Id <= 0)
                    return CreateErrorResult<bool>("El ID del centro médico debe ser mayor a 0", "INVALID_ID");

                if (string.IsNullOrWhiteSpace(centroMedico.Nombre))
                    return CreateErrorResult<bool>("El nombre del centro médico es requerido", "INVALID_DATA");

                if (string.IsNullOrWhiteSpace(centroMedico.Direccion))
                    return CreateErrorResult<bool>("La dirección es requerida", "INVALID_DATA");

                if (centroMedico.CiudadId <= 0)
                    return CreateErrorResult<bool>("Debe seleccionar una ciudad válida", "INVALID_DATA");

                if (!string.IsNullOrWhiteSpace(centroMedico.Email) && !ValidarEmail(centroMedico.Email))
                    return CreateErrorResult<bool>("El formato del correo electrónico no es válido", "INVALID_EMAIL");

                int rowsAffected = 0;

                using (var connection = await _dbConnection.GetConnectionAsync())
                {
                    var query = @"UPDATE centro_medico 
                                 SET nombre = @nombre, direccion = @direccion, ciudad_id = @ciudadId,
                                     telefono = @telefono, email = @email
                                 WHERE id = @id";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@id", centroMedico.Id);
                        command.Parameters.AddWithValue("@nombre", centroMedico.Nombre.Trim());
                        command.Parameters.AddWithValue("@direccion", centroMedico.Direccion.Trim());
                        command.Parameters.AddWithValue("@ciudadId", centroMedico.CiudadId);
                        command.Parameters.AddWithValue("@telefono", string.IsNullOrWhiteSpace(centroMedico.Telefono) ? (object)DBNull.Value : centroMedico.Telefono.Trim());
                        command.Parameters.AddWithValue("@email", string.IsNullOrWhiteSpace(centroMedico.Email) ? (object)DBNull.Value : centroMedico.Email.Trim());

                        rowsAffected = await command.ExecuteNonQueryAsync();
                    }
                }

                if (rowsAffected == 0)
                    return CreateErrorResult<bool>($"No se encontró el centro médico con ID {centroMedico.Id}", "NOT_FOUND");

                // Publicar evento en Kafka
                await _kafkaProducer.SendCentroMedicoNuevoAsync(
                    centroMedico.Id,
                    centroMedico.Nombre,
                    "N/A",
                    "UPDATE"
                );

                return CreateSuccessResult(true, "Centro médico actualizado exitosamente");
            }
            catch (MySqlException ex) when (ex.Number == 1452)
            {
                return CreateErrorResult<bool>("La ciudad seleccionada no existe", "FOREIGN_KEY_ERROR");
            }
            catch (Exception ex)
            {
                return CreateErrorResult<bool>($"Error al actualizar centro médico: {ex.Message}", "DB_ERROR");
            }
        }

        public async Task<OperationResult<bool>> EliminarCentroMedico(int id)
        {
            try
            {
                if (id <= 0)
                    return CreateErrorResult<bool>("El ID del centro médico debe ser mayor a 0", "INVALID_ID");

                int rowsAffected = 0;

                using (var connection = await _dbConnection.GetConnectionAsync())
                {
                    var query = "DELETE FROM centro_medico WHERE id = @id";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@id", id);

                        rowsAffected = await command.ExecuteNonQueryAsync();
                    }
                }

                if (rowsAffected == 0)
                    return CreateErrorResult<bool>($"No se encontró el centro médico con ID {id}", "NOT_FOUND");

                // Publicar evento en Kafka
                await _kafkaProducer.SendCentroMedicoNuevoAsync(
                    id,
                    "Centro Médico Eliminado",
                    "N/A",
                    "DELETE"
                );

                return CreateSuccessResult(true, "Centro médico eliminado exitosamente");
            }
            catch (MySqlException ex) when (ex.Number == 1451)
            {
                return CreateErrorResult<bool>("No se puede eliminar el centro médico porque tiene médicos o empleados asociados", "FOREIGN_KEY_CONSTRAINT");
            }
            catch (Exception ex)
            {
                return CreateErrorResult<bool>($"Error al eliminar centro médico: {ex.Message}", "DB_ERROR");
            }
        }

        #endregion

        #region Especialidades

        public async Task<OperationResult<List<EspecialidadDTO>>> ObtenerEspecialidades()
        {
            try
            {
                var especialidades = new List<EspecialidadDTO>();

                using (var connection = await _dbConnection.GetConnectionAsync())
                {
                    var query = "SELECT id, nombre, descripcion, created_at, updated_at FROM especialidad ORDER BY nombre";

                    using (var command = new MySqlCommand(query, connection))
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            especialidades.Add(new EspecialidadDTO
                            {
                                Id = reader.GetInt32ByName("id"),
                                Nombre = reader.GetStringByName("nombre"),
                                Descripcion = reader.IsDBNull(reader.GetOrdinal("descripcion")) ? null : reader.GetStringByName("descripcion"),
                                CreatedAt = reader.IsDBNull(reader.GetOrdinal("created_at")) ? null : (DateTime?)reader.GetDateTimeByName("created_at"),
                                UpdatedAt = reader.IsDBNull(reader.GetOrdinal("updated_at")) ? null : (DateTime?)reader.GetDateTimeByName("updated_at")
                            });
                        }
                    }
                }

                return CreateSuccessResult(especialidades, $"Se encontraron {especialidades.Count} especialidades");
            }
            catch (Exception ex)
            {
                return CreateErrorResult<List<EspecialidadDTO>>($"Error al obtener especialidades: {ex.Message}", "DB_ERROR");
            }
        }

        public async Task<OperationResult<EspecialidadDTO>> ObtenerEspecialidadPorId(int id)
        {
            try
            {
                if (id <= 0)
                    return CreateErrorResult<EspecialidadDTO>("El ID de la especialidad debe ser mayor a 0", "INVALID_ID");

                EspecialidadDTO especialidad = null;

                using (var connection = await _dbConnection.GetConnectionAsync())
                {
                    var query = "SELECT id, nombre, descripcion, created_at, updated_at FROM especialidad WHERE id = @id";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@id", id);

                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                especialidad = new EspecialidadDTO
                                {
                                    Id = reader.GetInt32ByName("id"),
                                    Nombre = reader.GetStringByName("nombre"),
                                    Descripcion = reader.IsDBNull(reader.GetOrdinal("descripcion")) ? null : reader.GetStringByName("descripcion"),
                                    CreatedAt = reader.IsDBNull(reader.GetOrdinal("created_at")) ? null : (DateTime?)reader.GetDateTimeByName("created_at"),
                                    UpdatedAt = reader.IsDBNull(reader.GetOrdinal("updated_at")) ? null : (DateTime?)reader.GetDateTimeByName("updated_at")
                                };
                            }
                        }
                    }
                }

                if (especialidad == null)
                    return CreateErrorResult<EspecialidadDTO>($"No se encontró la especialidad con ID {id}", "NOT_FOUND");

                return CreateSuccessResult(especialidad, "Especialidad encontrada");
            }
            catch (Exception ex)
            {
                return CreateErrorResult<EspecialidadDTO>($"Error al obtener especialidad: {ex.Message}", "DB_ERROR");
            }
        }

        public async Task<OperationResult<int>> CrearEspecialidad(EspecialidadDTO especialidad)
        {
            try
            {
                // Validaciones
                if (especialidad == null)
                    return CreateErrorResult<int>("Los datos de la especialidad son requeridos", "INVALID_DATA");

                if (string.IsNullOrWhiteSpace(especialidad.Nombre))
                    return CreateErrorResult<int>("El nombre de la especialidad es requerido", "INVALID_DATA");

                int nuevoId = 0;

                using (var connection = await _dbConnection.GetConnectionAsync())
                {
                    var query = @"INSERT INTO especialidad (nombre, descripcion) 
                                 VALUES (@nombre, @descripcion); 
                                 SELECT LAST_INSERT_ID();";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@nombre", especialidad.Nombre.Trim());
                        command.Parameters.AddWithValue("@descripcion", string.IsNullOrWhiteSpace(especialidad.Descripcion) ? (object)DBNull.Value : especialidad.Descripcion.Trim());

                        nuevoId = Convert.ToInt32(await command.ExecuteScalarAsync());
                    }
                }

                // Publicar evento en Kafka
                await _kafkaProducer.PublishCrudEventAsync("Especialidad", "CREATE", nuevoId, especialidad);

                return CreateSuccessResult(nuevoId, $"Especialidad creada exitosamente con ID {nuevoId}");
            }
            catch (MySqlException ex) when (ex.Number == 1062)
            {
                return CreateErrorResult<int>("Ya existe una especialidad con ese nombre", "DUPLICATE_ENTRY");
            }
            catch (Exception ex)
            {
                return CreateErrorResult<int>($"Error al crear especialidad: {ex.Message}", "DB_ERROR");
            }
        }

        public async Task<OperationResult<bool>> ActualizarEspecialidad(EspecialidadDTO especialidad)
        {
            try
            {
                // Validaciones
                if (especialidad == null)
                    return CreateErrorResult<bool>("Los datos de la especialidad son requeridos", "INVALID_DATA");

                if (especialidad.Id <= 0)
                    return CreateErrorResult<bool>("El ID de la especialidad debe ser mayor a 0", "INVALID_ID");

                if (string.IsNullOrWhiteSpace(especialidad.Nombre))
                    return CreateErrorResult<bool>("El nombre de la especialidad es requerido", "INVALID_DATA");

                int rowsAffected = 0;

                using (var connection = await _dbConnection.GetConnectionAsync())
                {
                    var query = @"UPDATE especialidad 
                                 SET nombre = @nombre, descripcion = @descripcion 
                                 WHERE id = @id";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@id", especialidad.Id);
                        command.Parameters.AddWithValue("@nombre", especialidad.Nombre.Trim());
                        command.Parameters.AddWithValue("@descripcion", string.IsNullOrWhiteSpace(especialidad.Descripcion) ? (object)DBNull.Value : especialidad.Descripcion.Trim());

                        rowsAffected = await command.ExecuteNonQueryAsync();
                    }
                }

                if (rowsAffected == 0)
                    return CreateErrorResult<bool>($"No se encontró la especialidad con ID {especialidad.Id}", "NOT_FOUND");

                // Publicar evento en Kafka
                await _kafkaProducer.PublishCrudEventAsync("Especialidad", "UPDATE", especialidad.Id, especialidad);

                return CreateSuccessResult(true, "Especialidad actualizada exitosamente");
            }
            catch (MySqlException ex) when (ex.Number == 1062)
            {
                return CreateErrorResult<bool>("Ya existe una especialidad con ese nombre", "DUPLICATE_ENTRY");
            }
            catch (Exception ex)
            {
                return CreateErrorResult<bool>($"Error al actualizar especialidad: {ex.Message}", "DB_ERROR");
            }
        }

        public async Task<OperationResult<bool>> EliminarEspecialidad(int id)
        {
            try
            {
                if (id <= 0)
                    return CreateErrorResult<bool>("El ID de la especialidad debe ser mayor a 0", "INVALID_ID");

                int rowsAffected = 0;

                using (var connection = await _dbConnection.GetConnectionAsync())
                {
                    var query = "DELETE FROM especialidad WHERE id = @id";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@id", id);

                        rowsAffected = await command.ExecuteNonQueryAsync();
                    }
                }

                if (rowsAffected == 0)
                    return CreateErrorResult<bool>($"No se encontró la especialidad con ID {id}", "NOT_FOUND");

                // Publicar evento en Kafka
                await _kafkaProducer.PublishCrudEventAsync("Especialidad", "DELETE", id, new { Id = id });

                return CreateSuccessResult(true, "Especialidad eliminada exitosamente");
            }
            catch (MySqlException ex) when (ex.Number == 1451)
            {
                return CreateErrorResult<bool>("No se puede eliminar la especialidad porque tiene médicos asociados", "FOREIGN_KEY_CONSTRAINT");
            }
            catch (Exception ex)
            {
                return CreateErrorResult<bool>($"Error al eliminar especialidad: {ex.Message}", "DB_ERROR");
            }
        }

        #endregion

        // Continuará en la siguiente parte...
    }
}
