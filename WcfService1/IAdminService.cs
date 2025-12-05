using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Threading.Tasks;

namespace WcfService1
{
    [ServiceContract]
    public interface IAdminService
    {
        #region Ciudades
        [OperationContract]
        Task<OperationResult<List<CiudadDTO>>> ObtenerCiudades();

        [OperationContract]
        Task<OperationResult<CiudadDTO>> ObtenerCiudadPorId(int id);

        [OperationContract]
        Task<OperationResult<int>> CrearCiudad(CiudadDTO ciudad);

        [OperationContract]
        Task<OperationResult<bool>> ActualizarCiudad(CiudadDTO ciudad);

        [OperationContract]
        Task<OperationResult<bool>> EliminarCiudad(int id);
        #endregion

        #region Centros Médicos
        [OperationContract]
        Task<OperationResult<List<CentroMedicoDTO>>> ObtenerCentrosMedicos();

        [OperationContract]
        Task<OperationResult<CentroMedicoDTO>> ObtenerCentroMedicoPorId(int id);

        [OperationContract]
        Task<OperationResult<int>> CrearCentroMedico(CentroMedicoDTO centroMedico);

        [OperationContract]
        Task<OperationResult<bool>> ActualizarCentroMedico(CentroMedicoDTO centroMedico);

        [OperationContract]
        Task<OperationResult<bool>> EliminarCentroMedico(int id);
        #endregion

        #region Especialidades
        [OperationContract]
        Task<OperationResult<List<EspecialidadDTO>>> ObtenerEspecialidades();

        [OperationContract]
        Task<OperationResult<EspecialidadDTO>> ObtenerEspecialidadPorId(int id);

        [OperationContract]
        Task<OperationResult<int>> CrearEspecialidad(EspecialidadDTO especialidad);

        [OperationContract]
        Task<OperationResult<bool>> ActualizarEspecialidad(EspecialidadDTO especialidad);

        [OperationContract]
        Task<OperationResult<bool>> EliminarEspecialidad(int id);
        #endregion

        #region Médicos
        [OperationContract]
        Task<OperationResult<List<MedicoDTO>>> ObtenerMedicos();

        [OperationContract]
        Task<OperationResult<MedicoDTO>> ObtenerMedicoPorId(int id);

        [OperationContract]
        Task<OperationResult<int>> CrearMedico(MedicoDTO medico);

        [OperationContract]
        Task<OperationResult<bool>> ActualizarMedico(MedicoDTO medico);

        [OperationContract]
        Task<OperationResult<bool>> EliminarMedico(int id);
        #endregion

        #region Empleados
        [OperationContract]
        Task<OperationResult<List<EmpleadoDTO>>> ObtenerEmpleados();

        [OperationContract]
        Task<OperationResult<EmpleadoDTO>> ObtenerEmpleadoPorId(int id);

        [OperationContract]
        Task<OperationResult<int>> CrearEmpleado(EmpleadoDTO empleado);

        [OperationContract]
        Task<OperationResult<bool>> ActualizarEmpleado(EmpleadoDTO empleado);

        [OperationContract]
        Task<OperationResult<bool>> EliminarEmpleado(int id);
        #endregion
    }

    #region Data Contracts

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

    #endregion
}
