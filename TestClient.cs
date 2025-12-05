using System;
using System.ServiceModel;
using System.Threading.Tasks;

namespace WcfServiceClient
{
    class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("=================================");
            Console.WriteLine("Cliente de Prueba - AdminService");
            Console.WriteLine("=================================\n");

            // Configurar endpoint del servicio
            var binding = new WSHttpBinding
            {
                MaxReceivedMessageSize = int.MaxValue,
                MaxBufferPoolSize = int.MaxValue,
                ReaderQuotas = new System.Xml.XmlDictionaryReaderQuotas
                {
                    MaxStringContentLength = int.MaxValue,
                    MaxArrayLength = int.MaxValue
                },
                Security = new WSHttpSecurity { Mode = SecurityMode.None }
            };

            var endpoint = new EndpointAddress("http://localhost:8080/AdminService");

            // Crear cliente
            using (var factory = new ChannelFactory<IAdminService>(binding, endpoint))
            {
                var client = factory.CreateChannel();

                try
                {
                    // 1. Listar ciudades
                    Console.WriteLine("1. Obteniendo todas las ciudades...");
                    var ciudadesResult = await client.ObtenerCiudades();
                    
                    if (ciudadesResult.Success)
                    {
                        Console.WriteLine($"   ✓ Se encontraron {ciudadesResult.Data.Count} ciudades:");
                        foreach (var ciudad in ciudadesResult.Data)
                        {
                            Console.WriteLine($"     - ID: {ciudad.Id}, Nombre: {ciudad.Nombre}");
                        }
                    }
                    else
                    {
                        Console.WriteLine($"   ✗ Error: {ciudadesResult.Message}");
                    }

                    Console.WriteLine();

                    // 2. Crear nueva ciudad
                    Console.WriteLine("2. Creando nueva ciudad 'Esmeraldas'...");
                    var nuevaCiudad = new CiudadDTO { Nombre = "Esmeraldas" };
                    var crearResult = await client.CrearCiudad(nuevaCiudad);
                    
                    if (crearResult.Success)
                    {
                        Console.WriteLine($"   ✓ Ciudad creada con ID: {crearResult.Data}");
                    }
                    else
                    {
                        Console.WriteLine($"   ✗ Error: {crearResult.Message}");
                    }

                    Console.WriteLine();

                    // 3. Listar especialidades
                    Console.WriteLine("3. Obteniendo especialidades...");
                    var especialidadesResult = await client.ObtenerEspecialidades();
                    
                    if (especialidadesResult.Success)
                    {
                        Console.WriteLine($"   ✓ Se encontraron {especialidadesResult.Data.Count} especialidades:");
                        foreach (var esp in especialidadesResult.Data.Take(5))
                        {
                            Console.WriteLine($"     - {esp.Nombre}");
                        }
                    }

                    Console.WriteLine();

                    // 4. Listar centros médicos
                    Console.WriteLine("4. Obteniendo centros médicos...");
                    var centrosResult = await client.ObtenerCentrosMedicos();
                    
                    if (centrosResult.Success)
                    {
                        Console.WriteLine($"   ✓ Se encontraron {centrosResult.Data.Count} centros médicos:");
                        foreach (var centro in centrosResult.Data.Take(5))
                        {
                            Console.WriteLine($"     - {centro.Nombre} ({centro.CiudadNombre})");
                        }
                    }

                    Console.WriteLine();

                    // 5. Listar médicos
                    Console.WriteLine("5. Obteniendo médicos...");
                    var medicosResult = await client.ObtenerMedicos();
                    
                    if (medicosResult.Success)
                    {
                        Console.WriteLine($"   ✓ Se encontraron {medicosResult.Data.Count} médicos:");
                        foreach (var medico in medicosResult.Data.Take(5))
                        {
                            Console.WriteLine($"     - Dr. {medico.Nombre} {medico.Apellido}");
                            Console.WriteLine($"       Especialidad: {medico.EspecialidadNombre}");
                            Console.WriteLine($"       Centro: {medico.CentroMedicoNombre}");
                            Console.WriteLine();
                        }
                    }

                    Console.WriteLine();

                    // 6. Crear nuevo médico
                    Console.WriteLine("6. Creando nuevo médico...");
                    var nuevoMedico = new MedicoDTO
                    {
                        Nombre = "María",
                        Apellido = "González",
                        Correo = "maria.gonzalez@hospital.com",
                        Telefono = "0987654321",
                        Cedula = "1234567890",
                        IdEspecialidad = 1, // Cardiología
                        IdCentroMedico = 1, // Hospital Metropolitano
                        Rol = "especialista",
                        Activo = true
                    };

                    var crearMedicoResult = await client.CrearMedico(nuevoMedico);
                    
                    if (crearMedicoResult.Success)
                    {
                        Console.WriteLine($"   ✓ Médico creado con ID: {crearMedicoResult.Data}");
                    }
                    else
                    {
                        Console.WriteLine($"   ✗ Error: {crearMedicoResult.Message}");
                        Console.WriteLine($"     Código: {crearMedicoResult.ErrorCode}");
                    }

                    Console.WriteLine();

                    // 7. Listar empleados
                    Console.WriteLine("7. Obteniendo empleados...");
                    var empleadosResult = await client.ObtenerEmpleados();
                    
                    if (empleadosResult.Success)
                    {
                        Console.WriteLine($"   ✓ Se encontraron {empleadosResult.Data.Count} empleados:");
                        foreach (var emp in empleadosResult.Data.Take(3))
                        {
                            Console.WriteLine($"     - {emp.Nombre} {emp.Apellido} - {emp.Cargo}");
                        }
                    }

                    Console.WriteLine();
                    Console.WriteLine("=================================");
                    Console.WriteLine("✓ Pruebas completadas");
                    Console.WriteLine("=================================");
                }
                catch (FaultException<ExceptionDetail> ex)
                {
                    Console.WriteLine($"\n✗ Error del servicio: {ex.Detail.Message}");
                    Console.WriteLine($"   Stack Trace: {ex.Detail.StackTrace}");
                }
                catch (CommunicationException ex)
                {
                    Console.WriteLine($"\n✗ Error de comunicación: {ex.Message}");
                    Console.WriteLine("   Asegúrate de que el servicio WCF esté corriendo.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\n✗ Error inesperado: {ex.Message}");
                }
                finally
                {
                    if (client is ICommunicationObject comm)
                    {
                        try
                        {
                            if (comm.State != CommunicationState.Faulted)
                                comm.Close();
                            else
                                comm.Abort();
                        }
                        catch
                        {
                            comm.Abort();
                        }
                    }
                }
            }

            Console.WriteLine("\nPresiona cualquier tecla para salir...");
            Console.ReadKey();
        }
    }

    // Definición del contrato de servicio (debe coincidir con IAdminService)
    [ServiceContract]
    public interface IAdminService
    {
        [OperationContract]
        Task<OperationResult<List<CiudadDTO>>> ObtenerCiudades();

        [OperationContract]
        Task<OperationResult<int>> CrearCiudad(CiudadDTO ciudad);

        [OperationContract]
        Task<OperationResult<List<EspecialidadDTO>>> ObtenerEspecialidades();

        [OperationContract]
        Task<OperationResult<List<CentroMedicoDTO>>> ObtenerCentrosMedicos();

        [OperationContract]
        Task<OperationResult<List<MedicoDTO>>> ObtenerMedicos();

        [OperationContract]
        Task<OperationResult<int>> CrearMedico(MedicoDTO medico);

        [OperationContract]
        Task<OperationResult<List<EmpleadoDTO>>> ObtenerEmpleados();
    }

    // DTOs (deben coincidir con los del servicio)
    [DataContract]
    public class OperationResult<T>
    {
        [DataMember]
        public bool Success { get; set; }

        [DataMember]
        public string Message { get; set; }

        [DataMember]
        public T Data { get; set; }

        [DataMember]
        public string ErrorCode { get; set; }
    }

    [DataContract]
    public class CiudadDTO
    {
        [DataMember(IsRequired = false)]
        public int Id { get; set; }

        [DataMember(IsRequired = true)]
        public string Nombre { get; set; }

        [DataMember(IsRequired = false, EmitDefaultValue = false)]
        public DateTime? CreatedAt { get; set; }

        [DataMember(IsRequired = false, EmitDefaultValue = false)]
        public DateTime? UpdatedAt { get; set; }
    }

    [DataContract]
    public class CentroMedicoDTO
    {
        [DataMember]
        public int Id { get; set; }

        [DataMember]
        public string Nombre { get; set; }

        [DataMember]
        public string Direccion { get; set; }

        [DataMember]
        public int CiudadId { get; set; }

        [DataMember]
        public string CiudadNombre { get; set; }

        [DataMember]
        public string Telefono { get; set; }

        [DataMember]
        public string Email { get; set; }

        [DataMember]
        public DateTime? CreatedAt { get; set; }

        [DataMember]
        public DateTime? UpdatedAt { get; set; }
    }

    [DataContract]
    public class EspecialidadDTO
    {
        [DataMember]
        public int Id { get; set; }

        [DataMember]
        public string Nombre { get; set; }

        [DataMember]
        public string Descripcion { get; set; }

        [DataMember]
        public DateTime? CreatedAt { get; set; }

        [DataMember]
        public DateTime? UpdatedAt { get; set; }
    }

    [DataContract]
    public class MedicoDTO
    {
        [DataMember]
        public int Id { get; set; }

        [DataMember]
        public string Nombre { get; set; }

        [DataMember]
        public string Apellido { get; set; }

        [DataMember]
        public string Correo { get; set; }

        [DataMember]
        public string Telefono { get; set; }

        [DataMember]
        public string Cedula { get; set; }

        [DataMember]
        public int IdEspecialidad { get; set; }

        [DataMember]
        public string EspecialidadNombre { get; set; }

        [DataMember]
        public int IdCentroMedico { get; set; }

        [DataMember]
        public string CentroMedicoNombre { get; set; }

        [DataMember]
        public string Rol { get; set; }

        [DataMember]
        public bool Activo { get; set; }

        [DataMember]
        public DateTime? CreatedAt { get; set; }

        [DataMember]
        public DateTime? UpdatedAt { get; set; }
    }

    [DataContract]
    public class EmpleadoDTO
    {
        [DataMember]
        public int Id { get; set; }

        [DataMember]
        public string Nombre { get; set; }

        [DataMember]
        public string Apellido { get; set; }

        [DataMember]
        public string Correo { get; set; }

        [DataMember]
        public string Telefono { get; set; }

        [DataMember]
        public string Cedula { get; set; }

        [DataMember]
        public string Cargo { get; set; }

        [DataMember]
        public int IdCentroMedico { get; set; }

        [DataMember]
        public string CentroMedicoNombre { get; set; }

        [DataMember]
        public string Rol { get; set; }

        [DataMember]
        public bool Activo { get; set; }

        [DataMember]
        public DateTime? CreatedAt { get; set; }

        [DataMember]
        public DateTime? UpdatedAt { get; set; }
    }
}
