using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using WcfService1.Database;

namespace WcfService1
{
    public partial class AdminService
    {
        #region Médicos

        public async Task<OperationResult<List<MedicoDTO>>> ObtenerMedicos()
        {
            try
            {
                var medicos = new List<MedicoDTO>();

                using (var connection = await _dbConnection.GetConnectionAsync())
                {
                    var query = @"SELECT m.id, m.nombre, m.apellido, m.correo, m.telefono, m.cedula,
                                        m.id_especialidad, m.id_centro_medico, m.rol, m.activo,
                                        m.created_at, m.updated_at,
                                        e.nombre AS especialidad_nombre,
                                        cm.nombre AS centro_medico_nombre
                                 FROM medico m
                                 INNER JOIN especialidad e ON m.id_especialidad = e.id
                                 INNER JOIN centro_medico cm ON m.id_centro_medico = cm.id
                                 ORDER BY m.apellido, m.nombre";

                    using (var command = new MySqlCommand(query, connection))
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            medicos.Add(new MedicoDTO
                            {
                                Id = reader.GetInt32ByName("id"),
                                Nombre = reader.GetStringByName("nombre"),
                                Apellido = reader.GetStringByName("apellido"),
                                Correo = reader.GetStringByName("correo"),
                                Telefono = reader.IsDBNull(reader.GetOrdinal("telefono")) ? null : reader.GetStringByName("telefono"),
                                Cedula = reader.IsDBNull(reader.GetOrdinal("cedula")) ? null : reader.GetStringByName("cedula"),
                                IdEspecialidad = reader.GetInt32ByName("id_especialidad"),
                                EspecialidadNombre = reader.GetStringByName("especialidad_nombre"),
                                IdCentroMedico = reader.GetInt32ByName("id_centro_medico"),
                                CentroMedicoNombre = reader.GetStringByName("centro_medico_nombre"),
                                Rol = reader.GetStringByName("rol"),
                                Activo = reader.GetBooleanByName("activo"),
                                CreatedAt = reader.IsDBNull(reader.GetOrdinal("created_at")) ? null : (DateTime?)reader.GetDateTimeByName("created_at"),
                                UpdatedAt = reader.IsDBNull(reader.GetOrdinal("updated_at")) ? null : (DateTime?)reader.GetDateTimeByName("updated_at")
                            });
                        }
                    }
                }

                return CreateSuccessResult(medicos, $"Se encontraron {medicos.Count} médicos");
            }
            catch (Exception ex)
            {
                return CreateErrorResult<List<MedicoDTO>>($"Error al obtener médicos: {ex.Message}", "DB_ERROR");
            }
        }

        public async Task<OperationResult<MedicoDTO>> ObtenerMedicoPorId(int id)
        {
            try
            {
                if (id <= 0)
                    return CreateErrorResult<MedicoDTO>("El ID del médico debe ser mayor a 0", "INVALID_ID");

                MedicoDTO medico = null;

                using (var connection = await _dbConnection.GetConnectionAsync())
                {
                    var query = @"SELECT m.id, m.nombre, m.apellido, m.correo, m.telefono, m.cedula,
                                        m.id_especialidad, m.id_centro_medico, m.rol, m.activo,
                                        m.created_at, m.updated_at,
                                        e.nombre AS especialidad_nombre,
                                        cm.nombre AS centro_medico_nombre
                                 FROM medico m
                                 INNER JOIN especialidad e ON m.id_especialidad = e.id
                                 INNER JOIN centro_medico cm ON m.id_centro_medico = cm.id
                                 WHERE m.id = @id";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@id", id);

                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                medico = new MedicoDTO
                                {
                                    Id = reader.GetInt32ByName("id"),
                                    Nombre = reader.GetStringByName("nombre"),
                                    Apellido = reader.GetStringByName("apellido"),
                                    Correo = reader.GetStringByName("correo"),
                                    Telefono = reader.IsDBNull(reader.GetOrdinal("telefono")) ? null : reader.GetStringByName("telefono"),
                                    Cedula = reader.IsDBNull(reader.GetOrdinal("cedula")) ? null : reader.GetStringByName("cedula"),
                                    IdEspecialidad = reader.GetInt32ByName("id_especialidad"),
                                    EspecialidadNombre = reader.GetStringByName("especialidad_nombre"),
                                    IdCentroMedico = reader.GetInt32ByName("id_centro_medico"),
                                    CentroMedicoNombre = reader.GetStringByName("centro_medico_nombre"),
                                    Rol = reader.GetStringByName("rol"),
                                    Activo = reader.GetBooleanByName("activo"),
                                    CreatedAt = reader.IsDBNull(reader.GetOrdinal("created_at")) ? null : (DateTime?)reader.GetDateTimeByName("created_at"),
                                    UpdatedAt = reader.IsDBNull(reader.GetOrdinal("updated_at")) ? null : (DateTime?)reader.GetDateTimeByName("updated_at")
                                };
                            }
                        }
                    }
                }

                if (medico == null)
                    return CreateErrorResult<MedicoDTO>($"No se encontró el médico con ID {id}", "NOT_FOUND");

                return CreateSuccessResult(medico, "Médico encontrado");
            }
            catch (Exception ex)
            {
                return CreateErrorResult<MedicoDTO>($"Error al obtener médico: {ex.Message}", "DB_ERROR");
            }
        }

        public async Task<OperationResult<int>> CrearMedico(MedicoDTO medico)
        {
            try
            {
                // Validaciones
                if (medico == null)
                    return CreateErrorResult<int>("Los datos del médico son requeridos", "INVALID_DATA");

                if (string.IsNullOrWhiteSpace(medico.Nombre))
                    return CreateErrorResult<int>("El nombre del médico es requerido", "INVALID_DATA");

                if (string.IsNullOrWhiteSpace(medico.Apellido))
                    return CreateErrorResult<int>("El apellido del médico es requerido", "INVALID_DATA");

                if (string.IsNullOrWhiteSpace(medico.Correo))
                    return CreateErrorResult<int>("El correo del médico es requerido", "INVALID_DATA");

                if (!ValidarEmail(medico.Correo))
                    return CreateErrorResult<int>("El formato del correo electrónico no es válido", "INVALID_EMAIL");

                if (!string.IsNullOrWhiteSpace(medico.Cedula) && !ValidarCedula(medico.Cedula))
                    return CreateErrorResult<int>("El formato de la cédula no es válido (debe tener 10 dígitos)", "INVALID_CEDULA");

                if (medico.IdEspecialidad <= 0)
                    return CreateErrorResult<int>("Debe seleccionar una especialidad válida", "INVALID_DATA");

                if (medico.IdCentroMedico <= 0)
                    return CreateErrorResult<int>("Debe seleccionar un centro médico válido", "INVALID_DATA");

                var rolesValidos = new[] { "medico_general", "especialista", "cirujano", "jefe_servicio" };
                if (!string.IsNullOrWhiteSpace(medico.Rol) && !rolesValidos.Contains(medico.Rol))
                    return CreateErrorResult<int>("El rol especificado no es válido", "INVALID_ROLE");

                int nuevoId = 0;

                using (var connection = await _dbConnection.GetConnectionAsync())
                {
                    var query = @"INSERT INTO medico (nombre, apellido, correo, telefono, cedula, 
                                                     id_especialidad, id_centro_medico, rol, activo) 
                                 VALUES (@nombre, @apellido, @correo, @telefono, @cedula, 
                                        @idEspecialidad, @idCentroMedico, @rol, @activo); 
                                 SELECT LAST_INSERT_ID();";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@nombre", medico.Nombre.Trim());
                        command.Parameters.AddWithValue("@apellido", medico.Apellido.Trim());
                        command.Parameters.AddWithValue("@correo", medico.Correo.Trim());
                        command.Parameters.AddWithValue("@telefono", string.IsNullOrWhiteSpace(medico.Telefono) ? (object)DBNull.Value : medico.Telefono.Trim());
                        command.Parameters.AddWithValue("@cedula", string.IsNullOrWhiteSpace(medico.Cedula) ? (object)DBNull.Value : medico.Cedula.Trim());
                        command.Parameters.AddWithValue("@idEspecialidad", medico.IdEspecialidad);
                        command.Parameters.AddWithValue("@idCentroMedico", medico.IdCentroMedico);
                        command.Parameters.AddWithValue("@rol", string.IsNullOrWhiteSpace(medico.Rol) ? "medico_general" : medico.Rol);
                        command.Parameters.AddWithValue("@activo", medico.Activo);

                        nuevoId = Convert.ToInt32(await command.ExecuteScalarAsync());
                    }
                }

                // Publicar evento en Kafka con método específico
                await _kafkaProducer.SendMedicoRegistradoAsync(
                    nuevoId,
                    $"{medico.Nombre} {medico.Apellido}",
                    "Especialidad", // Se podría obtener el nombre de la especialidad
                    "Centro Médico", // Se podría obtener el nombre del centro
                    "CREATE"
                );

                return CreateSuccessResult(nuevoId, $"Médico creado exitosamente con ID {nuevoId}");
            }
            catch (MySqlException ex) when (ex.Number == 1062)
            {
                return CreateErrorResult<int>("Ya existe un médico con ese correo o cédula", "DUPLICATE_ENTRY");
            }
            catch (MySqlException ex) when (ex.Number == 1452)
            {
                return CreateErrorResult<int>("La especialidad o centro médico seleccionado no existe", "FOREIGN_KEY_ERROR");
            }
            catch (Exception ex)
            {
                return CreateErrorResult<int>($"Error al crear médico: {ex.Message}", "DB_ERROR");
            }
        }

        public async Task<OperationResult<bool>> ActualizarMedico(MedicoDTO medico)
        {
            try
            {
                // Validaciones
                if (medico == null)
                    return CreateErrorResult<bool>("Los datos del médico son requeridos", "INVALID_DATA");

                if (medico.Id <= 0)
                    return CreateErrorResult<bool>("El ID del médico debe ser mayor a 0", "INVALID_ID");

                if (string.IsNullOrWhiteSpace(medico.Nombre))
                    return CreateErrorResult<bool>("El nombre del médico es requerido", "INVALID_DATA");

                if (string.IsNullOrWhiteSpace(medico.Apellido))
                    return CreateErrorResult<bool>("El apellido del médico es requerido", "INVALID_DATA");

                if (string.IsNullOrWhiteSpace(medico.Correo))
                    return CreateErrorResult<bool>("El correo del médico es requerido", "INVALID_DATA");

                if (!ValidarEmail(medico.Correo))
                    return CreateErrorResult<bool>("El formato del correo electrónico no es válido", "INVALID_EMAIL");

                if (!string.IsNullOrWhiteSpace(medico.Cedula) && !ValidarCedula(medico.Cedula))
                    return CreateErrorResult<bool>("El formato de la cédula no es válido (debe tener 10 dígitos)", "INVALID_CEDULA");

                if (medico.IdEspecialidad <= 0)
                    return CreateErrorResult<bool>("Debe seleccionar una especialidad válida", "INVALID_DATA");

                if (medico.IdCentroMedico <= 0)
                    return CreateErrorResult<bool>("Debe seleccionar un centro médico válido", "INVALID_DATA");

                var rolesValidos = new[] { "medico_general", "especialista", "cirujano", "jefe_servicio" };
                if (!string.IsNullOrWhiteSpace(medico.Rol) && !rolesValidos.Contains(medico.Rol))
                    return CreateErrorResult<bool>("El rol especificado no es válido", "INVALID_ROLE");

                int rowsAffected = 0;

                using (var connection = await _dbConnection.GetConnectionAsync())
                {
                    var query = @"UPDATE medico 
                                 SET nombre = @nombre, apellido = @apellido, correo = @correo,
                                     telefono = @telefono, cedula = @cedula, 
                                     id_especialidad = @idEspecialidad, id_centro_medico = @idCentroMedico,
                                     rol = @rol, activo = @activo
                                 WHERE id = @id";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@id", medico.Id);
                        command.Parameters.AddWithValue("@nombre", medico.Nombre.Trim());
                        command.Parameters.AddWithValue("@apellido", medico.Apellido.Trim());
                        command.Parameters.AddWithValue("@correo", medico.Correo.Trim());
                        command.Parameters.AddWithValue("@telefono", string.IsNullOrWhiteSpace(medico.Telefono) ? (object)DBNull.Value : medico.Telefono.Trim());
                        command.Parameters.AddWithValue("@cedula", string.IsNullOrWhiteSpace(medico.Cedula) ? (object)DBNull.Value : medico.Cedula.Trim());
                        command.Parameters.AddWithValue("@idEspecialidad", medico.IdEspecialidad);
                        command.Parameters.AddWithValue("@idCentroMedico", medico.IdCentroMedico);
                        command.Parameters.AddWithValue("@rol", string.IsNullOrWhiteSpace(medico.Rol) ? "medico_general" : medico.Rol);
                        command.Parameters.AddWithValue("@activo", medico.Activo);

                        rowsAffected = await command.ExecuteNonQueryAsync();
                    }
                }

                if (rowsAffected == 0)
                    return CreateErrorResult<bool>($"No se encontró el médico con ID {medico.Id}", "NOT_FOUND");

                // Publicar evento en Kafka
                await _kafkaProducer.SendMedicoRegistradoAsync(
                    medico.Id,
                    $"{medico.Nombre} {medico.Apellido}",
                    "Especialidad",
                    "Centro Médico",
                    "UPDATE"
                );

                return CreateSuccessResult(true, "Médico actualizado exitosamente");
            }
            catch (MySqlException ex) when (ex.Number == 1062)
            {
                return CreateErrorResult<bool>("Ya existe un médico con ese correo o cédula", "DUPLICATE_ENTRY");
            }
            catch (MySqlException ex) when (ex.Number == 1452)
            {
                return CreateErrorResult<bool>("La especialidad o centro médico seleccionado no existe", "FOREIGN_KEY_ERROR");
            }
            catch (Exception ex)
            {
                return CreateErrorResult<bool>($"Error al actualizar médico: {ex.Message}", "DB_ERROR");
            }
        }

        public async Task<OperationResult<bool>> EliminarMedico(int id)
        {
            try
            {
                if (id <= 0)
                    return CreateErrorResult<bool>("El ID del médico debe ser mayor a 0", "INVALID_ID");

                int rowsAffected = 0;

                using (var connection = await _dbConnection.GetConnectionAsync())
                {
                    var query = "DELETE FROM medico WHERE id = @id";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@id", id);

                        rowsAffected = await command.ExecuteNonQueryAsync();
                    }
                }

                if (rowsAffected == 0)
                    return CreateErrorResult<bool>($"No se encontró el médico con ID {id}", "NOT_FOUND");

                // Publicar evento en Kafka
                await _kafkaProducer.SendMedicoRegistradoAsync(
                    id,
                    "Médico Eliminado",
                    "N/A",
                    "N/A",
                    "DELETE"
                );

                return CreateSuccessResult(true, "Médico eliminado exitosamente");
            }
            catch (MySqlException ex) when (ex.Number == 1451)
            {
                return CreateErrorResult<bool>("No se puede eliminar el médico porque tiene consultas médicas o usuarios asociados", "FOREIGN_KEY_CONSTRAINT");
            }
            catch (Exception ex)
            {
                return CreateErrorResult<bool>($"Error al eliminar médico: {ex.Message}", "DB_ERROR");
            }
        }

        #endregion

        #region Empleados

        public async Task<OperationResult<List<EmpleadoDTO>>> ObtenerEmpleados()
        {
            try
            {
                var empleados = new List<EmpleadoDTO>();

                using (var connection = await _dbConnection.GetConnectionAsync())
                {
                    var query = @"SELECT e.id, e.nombre, e.apellido, e.correo, e.telefono, e.cedula,
                                        e.cargo, e.id_centro_medico, e.rol, e.activo,
                                        e.created_at, e.updated_at,
                                        cm.nombre AS centro_medico_nombre
                                 FROM empleado e
                                 INNER JOIN centro_medico cm ON e.id_centro_medico = cm.id
                                 ORDER BY e.apellido, e.nombre";

                    using (var command = new MySqlCommand(query, connection))
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            empleados.Add(new EmpleadoDTO
                            {
                                Id = reader.GetInt32ByName("id"),
                                Nombre = reader.GetStringByName("nombre"),
                                Apellido = reader.GetStringByName("apellido"),
                                Correo = reader.GetStringByName("correo"),
                                Telefono = reader.IsDBNull(reader.GetOrdinal("telefono")) ? null : reader.GetStringByName("telefono"),
                                Cedula = reader.IsDBNull(reader.GetOrdinal("cedula")) ? null : reader.GetStringByName("cedula"),
                                Cargo = reader.GetStringByName("cargo"),
                                IdCentroMedico = reader.GetInt32ByName("id_centro_medico"),
                                CentroMedicoNombre = reader.GetStringByName("centro_medico_nombre"),
                                Rol = reader.GetStringByName("rol"),
                                Activo = reader.GetBooleanByName("activo"),
                                CreatedAt = reader.IsDBNull(reader.GetOrdinal("created_at")) ? null : (DateTime?)reader.GetDateTimeByName("created_at"),
                                UpdatedAt = reader.IsDBNull(reader.GetOrdinal("updated_at")) ? null : (DateTime?)reader.GetDateTimeByName("updated_at")
                            });
                        }
                    }
                }

                return CreateSuccessResult(empleados, $"Se encontraron {empleados.Count} empleados");
            }
            catch (Exception ex)
            {
                return CreateErrorResult<List<EmpleadoDTO>>($"Error al obtener empleados: {ex.Message}", "DB_ERROR");
            }
        }

        public async Task<OperationResult<EmpleadoDTO>> ObtenerEmpleadoPorId(int id)
        {
            try
            {
                if (id <= 0)
                    return CreateErrorResult<EmpleadoDTO>("El ID del empleado debe ser mayor a 0", "INVALID_ID");

                EmpleadoDTO empleado = null;

                using (var connection = await _dbConnection.GetConnectionAsync())
                {
                    var query = @"SELECT e.id, e.nombre, e.apellido, e.correo, e.telefono, e.cedula,
                                        e.cargo, e.id_centro_medico, e.rol, e.activo,
                                        e.created_at, e.updated_at,
                                        cm.nombre AS centro_medico_nombre
                                 FROM empleado e
                                 INNER JOIN centro_medico cm ON e.id_centro_medico = cm.id
                                 WHERE e.id = @id";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@id", id);

                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                empleado = new EmpleadoDTO
                                {
                                    Id = reader.GetInt32ByName("id"),
                                    Nombre = reader.GetStringByName("nombre"),
                                    Apellido = reader.GetStringByName("apellido"),
                                    Correo = reader.GetStringByName("correo"),
                                    Telefono = reader.IsDBNull(reader.GetOrdinal("telefono")) ? null : reader.GetStringByName("telefono"),
                                    Cedula = reader.IsDBNull(reader.GetOrdinal("cedula")) ? null : reader.GetStringByName("cedula"),
                                    Cargo = reader.GetStringByName("cargo"),
                                    IdCentroMedico = reader.GetInt32ByName("id_centro_medico"),
                                    CentroMedicoNombre = reader.GetStringByName("centro_medico_nombre"),
                                    Rol = reader.GetStringByName("rol"),
                                    Activo = reader.GetBooleanByName("activo"),
                                    CreatedAt = reader.IsDBNull(reader.GetOrdinal("created_at")) ? null : (DateTime?)reader.GetDateTimeByName("created_at"),
                                    UpdatedAt = reader.IsDBNull(reader.GetOrdinal("updated_at")) ? null : (DateTime?)reader.GetDateTimeByName("updated_at")
                                };
                            }
                        }
                    }
                }

                if (empleado == null)
                    return CreateErrorResult<EmpleadoDTO>($"No se encontró el empleado con ID {id}", "NOT_FOUND");

                return CreateSuccessResult(empleado, "Empleado encontrado");
            }
            catch (Exception ex)
            {
                return CreateErrorResult<EmpleadoDTO>($"Error al obtener empleado: {ex.Message}", "DB_ERROR");
            }
        }

        public async Task<OperationResult<int>> CrearEmpleado(EmpleadoDTO empleado)
        {
            try
            {
                // Validaciones
                if (empleado == null)
                    return CreateErrorResult<int>("Los datos del empleado son requeridos", "INVALID_DATA");

                if (string.IsNullOrWhiteSpace(empleado.Nombre))
                    return CreateErrorResult<int>("El nombre del empleado es requerido", "INVALID_DATA");

                if (string.IsNullOrWhiteSpace(empleado.Apellido))
                    return CreateErrorResult<int>("El apellido del empleado es requerido", "INVALID_DATA");

                if (string.IsNullOrWhiteSpace(empleado.Correo))
                    return CreateErrorResult<int>("El correo del empleado es requerido", "INVALID_DATA");

                if (!ValidarEmail(empleado.Correo))
                    return CreateErrorResult<int>("El formato del correo electrónico no es válido", "INVALID_EMAIL");

                if (!string.IsNullOrWhiteSpace(empleado.Cedula) && !ValidarCedula(empleado.Cedula))
                    return CreateErrorResult<int>("El formato de la cédula no es válido (debe tener 10 dígitos)", "INVALID_CEDULA");

                if (string.IsNullOrWhiteSpace(empleado.Cargo))
                    return CreateErrorResult<int>("El cargo del empleado es requerido", "INVALID_DATA");

                if (empleado.IdCentroMedico <= 0)
                    return CreateErrorResult<int>("Debe seleccionar un centro médico válido", "INVALID_DATA");

                var rolesValidos = new[] { "administrativo", "enfermero", "tecnico", "farmaceutico", "laboratorista" };
                if (!string.IsNullOrWhiteSpace(empleado.Rol) && !rolesValidos.Contains(empleado.Rol))
                    return CreateErrorResult<int>("El rol especificado no es válido", "INVALID_ROLE");

                int nuevoId = 0;

                using (var connection = await _dbConnection.GetConnectionAsync())
                {
                    var query = @"INSERT INTO empleado (nombre, apellido, correo, telefono, cedula, 
                                                       cargo, id_centro_medico, rol, activo) 
                                 VALUES (@nombre, @apellido, @correo, @telefono, @cedula, 
                                        @cargo, @idCentroMedico, @rol, @activo); 
                                 SELECT LAST_INSERT_ID();";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@nombre", empleado.Nombre.Trim());
                        command.Parameters.AddWithValue("@apellido", empleado.Apellido.Trim());
                        command.Parameters.AddWithValue("@correo", empleado.Correo.Trim());
                        command.Parameters.AddWithValue("@telefono", string.IsNullOrWhiteSpace(empleado.Telefono) ? (object)DBNull.Value : empleado.Telefono.Trim());
                        command.Parameters.AddWithValue("@cedula", string.IsNullOrWhiteSpace(empleado.Cedula) ? (object)DBNull.Value : empleado.Cedula.Trim());
                        command.Parameters.AddWithValue("@cargo", empleado.Cargo.Trim());
                        command.Parameters.AddWithValue("@idCentroMedico", empleado.IdCentroMedico);
                        command.Parameters.AddWithValue("@rol", string.IsNullOrWhiteSpace(empleado.Rol) ? "administrativo" : empleado.Rol);
                        command.Parameters.AddWithValue("@activo", empleado.Activo);

                        nuevoId = Convert.ToInt32(await command.ExecuteScalarAsync());
                    }
                }

                // Publicar evento en Kafka con método específico
                await _kafkaProducer.SendEmpleadoEventoAsync(
                    nuevoId,
                    $"{empleado.Nombre} {empleado.Apellido}",
                    empleado.Cargo,
                    "CREATE"
                );

                return CreateSuccessResult(nuevoId, $"Empleado creado exitosamente con ID {nuevoId}");
            }
            catch (MySqlException ex) when (ex.Number == 1062)
            {
                return CreateErrorResult<int>("Ya existe un empleado con ese correo o cédula", "DUPLICATE_ENTRY");
            }
            catch (MySqlException ex) when (ex.Number == 1452)
            {
                return CreateErrorResult<int>("El centro médico seleccionado no existe", "FOREIGN_KEY_ERROR");
            }
            catch (Exception ex)
            {
                return CreateErrorResult<int>($"Error al crear empleado: {ex.Message}", "DB_ERROR");
            }
        }

        public async Task<OperationResult<bool>> ActualizarEmpleado(EmpleadoDTO empleado)
        {
            try
            {
                // Validaciones
                if (empleado == null)
                    return CreateErrorResult<bool>("Los datos del empleado son requeridos", "INVALID_DATA");

                if (empleado.Id <= 0)
                    return CreateErrorResult<bool>("El ID del empleado debe ser mayor a 0", "INVALID_ID");

                if (string.IsNullOrWhiteSpace(empleado.Nombre))
                    return CreateErrorResult<bool>("El nombre del empleado es requerido", "INVALID_DATA");

                if (string.IsNullOrWhiteSpace(empleado.Apellido))
                    return CreateErrorResult<bool>("El apellido del empleado es requerido", "INVALID_DATA");

                if (string.IsNullOrWhiteSpace(empleado.Correo))
                    return CreateErrorResult<bool>("El correo del empleado es requerido", "INVALID_DATA");

                if (!ValidarEmail(empleado.Correo))
                    return CreateErrorResult<bool>("El formato del correo electrónico no es válido", "INVALID_EMAIL");

                if (!string.IsNullOrWhiteSpace(empleado.Cedula) && !ValidarCedula(empleado.Cedula))
                    return CreateErrorResult<bool>("El formato de la cédula no es válido (debe tener 10 dígitos)", "INVALID_CEDULA");

                if (string.IsNullOrWhiteSpace(empleado.Cargo))
                    return CreateErrorResult<bool>("El cargo del empleado es requerido", "INVALID_DATA");

                if (empleado.IdCentroMedico <= 0)
                    return CreateErrorResult<bool>("Debe seleccionar un centro médico válido", "INVALID_DATA");

                var rolesValidos = new[] { "administrativo", "enfermero", "tecnico", "farmaceutico", "laboratorista" };
                if (!string.IsNullOrWhiteSpace(empleado.Rol) && !rolesValidos.Contains(empleado.Rol))
                    return CreateErrorResult<bool>("El rol especificado no es válido", "INVALID_ROLE");

                int rowsAffected = 0;

                using (var connection = await _dbConnection.GetConnectionAsync())
                {
                    var query = @"UPDATE empleado 
                                 SET nombre = @nombre, apellido = @apellido, correo = @correo,
                                     telefono = @telefono, cedula = @cedula, cargo = @cargo,
                                     id_centro_medico = @idCentroMedico, rol = @rol, activo = @activo
                                 WHERE id = @id";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@id", empleado.Id);
                        command.Parameters.AddWithValue("@nombre", empleado.Nombre.Trim());
                        command.Parameters.AddWithValue("@apellido", empleado.Apellido.Trim());
                        command.Parameters.AddWithValue("@correo", empleado.Correo.Trim());
                        command.Parameters.AddWithValue("@telefono", string.IsNullOrWhiteSpace(empleado.Telefono) ? (object)DBNull.Value : empleado.Telefono.Trim());
                        command.Parameters.AddWithValue("@cedula", string.IsNullOrWhiteSpace(empleado.Cedula) ? (object)DBNull.Value : empleado.Cedula.Trim());
                        command.Parameters.AddWithValue("@cargo", empleado.Cargo.Trim());
                        command.Parameters.AddWithValue("@idCentroMedico", empleado.IdCentroMedico);
                        command.Parameters.AddWithValue("@rol", string.IsNullOrWhiteSpace(empleado.Rol) ? "administrativo" : empleado.Rol);
                        command.Parameters.AddWithValue("@activo", empleado.Activo);

                        rowsAffected = await command.ExecuteNonQueryAsync();
                    }
                }

                if (rowsAffected == 0)
                    return CreateErrorResult<bool>($"No se encontró el empleado con ID {empleado.Id}", "NOT_FOUND");

                // Publicar evento en Kafka
                await _kafkaProducer.SendEmpleadoEventoAsync(
                    empleado.Id,
                    $"{empleado.Nombre} {empleado.Apellido}",
                    empleado.Cargo,
                    "UPDATE"
                );

                return CreateSuccessResult(true, "Empleado actualizado exitosamente");
            }
            catch (MySqlException ex) when (ex.Number == 1062)
            {
                return CreateErrorResult<bool>("Ya existe un empleado con ese correo o cédula", "DUPLICATE_ENTRY");
            }
            catch (MySqlException ex) when (ex.Number == 1452)
            {
                return CreateErrorResult<bool>("El centro médico seleccionado no existe", "FOREIGN_KEY_ERROR");
            }
            catch (Exception ex)
            {
                return CreateErrorResult<bool>($"Error al actualizar empleado: {ex.Message}", "DB_ERROR");
            }
        }

        public async Task<OperationResult<bool>> EliminarEmpleado(int id)
        {
            try
            {
                if (id <= 0)
                    return CreateErrorResult<bool>("El ID del empleado debe ser mayor a 0", "INVALID_ID");

                int rowsAffected = 0;

                using (var connection = await _dbConnection.GetConnectionAsync())
                {
                    var query = "DELETE FROM empleado WHERE id = @id";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@id", id);

                        rowsAffected = await command.ExecuteNonQueryAsync();
                    }
                }

                if (rowsAffected == 0)
                    return CreateErrorResult<bool>($"No se encontró el empleado con ID {id}", "NOT_FOUND");

                // Publicar evento en Kafka
                await _kafkaProducer.SendEmpleadoEventoAsync(
                    id,
                    "Empleado Eliminado",
                    "N/A",
                    "DELETE"
                );

                return CreateSuccessResult(true, "Empleado eliminado exitosamente");
            }
            catch (MySqlException ex) when (ex.Number == 1451)
            {
                return CreateErrorResult<bool>("No se puede eliminar el empleado porque tiene usuarios asociados", "FOREIGN_KEY_CONSTRAINT");
            }
            catch (Exception ex)
            {
                return CreateErrorResult<bool>($"Error al eliminar empleado: {ex.Message}", "DB_ERROR");
            }
        }

        #endregion
    }
}
