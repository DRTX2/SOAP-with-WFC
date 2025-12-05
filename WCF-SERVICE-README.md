# Servicio WCF - Sistema Hospitalario

Servicio WCF completo con operaciones CRUD para gestión administrativa del sistema hospitalario distribuido.

## 📋 Estructura del Proyecto

```
WcfService1/
├── IAdminService.cs           # Contrato del servicio con [ServiceContract]
├── AdminService.cs            # Implementación principal (Ciudades, Centros, Especialidades)
├── AdminServicePartial.cs     # Implementación parcial (Médicos, Empleados)
├── AdminService.svc           # Archivo de endpoint del servicio
├── Database/
│   └── DatabaseConnection.cs  # Clase para conexión a MySQL/MariaDB
├── Kafka/
│   └── KafkaProducer.cs      # Publicador de eventos en Kafka
└── Web.config                # Configuración del servicio y conexiones
```

## 🎯 Características Implementadas

### ✅ Contratos de Servicio
- **IAdminService**: Interfaz con [ServiceContract] y [OperationContract]
- **DTOs**: DataContracts para todas las entidades
  - `CiudadDTO`
  - `CentroMedicoDTO`
  - `EspecialidadDTO`
  - `MedicoDTO`
  - `EmpleadoDTO`
  - `OperationResult<T>` (resultado genérico con Success, Message, Data, ErrorCode)

### ✅ Operaciones CRUD

#### Ciudades
- `ObtenerCiudades()` - Listar todas
- `ObtenerCiudadPorId(int id)` - Obtener una
- `CrearCiudad(CiudadDTO)` - Crear nueva
- `ActualizarCiudad(CiudadDTO)` - Actualizar existente
- `EliminarCiudad(int id)` - Eliminar

#### Centros Médicos
- `ObtenerCentrosMedicos()` - Listar todos con ciudad
- `ObtenerCentroMedicoPorId(int id)` - Obtener uno
- `CrearCentroMedico(CentroMedicoDTO)` - Crear nuevo
- `ActualizarCentroMedico(CentroMedicoDTO)` - Actualizar
- `EliminarCentroMedico(int id)` - Eliminar

#### Especialidades
- `ObtenerEspecialidades()` - Listar todas
- `ObtenerEspecialidadPorId(int id)` - Obtener una
- `CrearEspecialidad(EspecialidadDTO)` - Crear nueva
- `ActualizarEspecialidad(EspecialidadDTO)` - Actualizar
- `EliminarEspecialidad(int id)` - Eliminar

#### Médicos
- `ObtenerMedicos()` - Listar todos con especialidad y centro médico
- `ObtenerMedicoPorId(int id)` - Obtener uno
- `CrearMedico(MedicoDTO)` - Crear nuevo
- `ActualizarMedico(MedicoDTO)` - Actualizar
- `EliminarMedico(int id)` - Eliminar

#### Empleados
- `ObtenerEmpleados()` - Listar todos con centro médico
- `ObtenerEmpleadoPorId(int id)` - Obtener uno
- `CrearEmpleado(EmpleadoDTO)` - Crear nuevo
- `ActualizarEmpleado(EmpleadoDTO)` - Actualizar
- `EliminarEmpleado(int id)` - Eliminar

### ✅ Validaciones Implementadas
- ✅ Validación de IDs (> 0)
- ✅ Validación de campos requeridos
- ✅ Validación de formato de email (regex)
- ✅ Validación de cédula ecuatoriana (10 dígitos)
- ✅ Validación de roles (ENUM)
- ✅ Manejo de claves foráneas
- ✅ Detección de duplicados (email, cédula)

### ✅ Integración con Kafka
- Publicación automática de eventos CRUD
- Topics por entidad: `hospital-{entidad}-events`
- Formato de eventos:
  ```json
  {
    "Entity": "Medico",
    "Operation": "CREATE|UPDATE|DELETE",
    "EntityId": 123,
    "Timestamp": "2024-12-05T10:30:00Z",
    "Data": { ...dto... }
  }
  ```

### ✅ Manejo de Errores
- Excepciones MySQL específicas (duplicados, FK constraints)
- Mensajes de error descriptivos
- Códigos de error categorizados:
  - `INVALID_DATA` - Datos inválidos
  - `INVALID_ID` - ID inválido
  - `INVALID_EMAIL` - Email mal formado
  - `INVALID_CEDULA` - Cédula mal formada
  - `INVALID_ROLE` - Rol no válido
  - `NOT_FOUND` - Registro no encontrado
  - `DUPLICATE_ENTRY` - Entrada duplicada
  - `FOREIGN_KEY_ERROR` - Error de clave foránea
  - `FOREIGN_KEY_CONSTRAINT` - No se puede eliminar por FK
  - `DB_ERROR` - Error general de BD

## 🚀 Configuración

### 1. Cadenas de Conexión (Web.config)

```xml
<connectionStrings>
  <!-- MASTER (Quito) - Escritura -->
  <add name="HospitalDB" 
       connectionString="Server=localhost;Port=3306;Database=hospital_db;Uid=hospital_user;Pwd=hospital_pass;CharSet=utf8mb4;" />
  
  <!-- SLAVE (Guayaquil) - Solo lectura -->
  <add name="HospitalDB_Guayaquil" 
       connectionString="Server=localhost;Port=3307;Database=hospital_db;..." />
  
  <!-- SLAVE (Cuenca) - Solo lectura -->
  <add name="HospitalDB_Cuenca" 
       connectionString="Server=localhost;Port=3308;Database=hospital_db;..." />
</connectionStrings>
```

### 2. Configuración de Kafka (Web.config)

```xml
<appSettings>
  <add key="KafkaBootstrapServers" value="localhost:9092" />
</appSettings>
```

### 3. Endpoint del Servicio

```xml
<service name="WcfService1.AdminService">
  <endpoint address="" 
            binding="wsHttpBinding" 
            bindingConfiguration="wsHttpBindingConfig" 
            contract="WcfService1.IAdminService" />
  <host>
    <baseAddresses>
      <add baseAddress="http://localhost:8080/AdminService" />
    </baseAddresses>
  </host>
</service>
```

## 📦 Dependencias NuGet Requeridas

```xml
<packages>
  <package id="MySql.Data" version="9.5.0" />
  <package id="Confluent.Kafka" version="2.12.0" />
  <package id="Newtonsoft.Json" version="13.0.3" />
  <package id="System.ServiceModel.Http" version="10.0.652802" />
</packages>
```

## 🔧 Instalación de Dependencias

```bash
# Instalar paquetes NuGet necesarios
Install-Package MySql.Data -Version 9.5.0
Install-Package Confluent.Kafka -Version 2.12.0
Install-Package Newtonsoft.Json -Version 13.0.3
```

## ▶️ Ejecutar el Servicio

### Opción 1: IIS Express (Visual Studio)
1. Abrir el proyecto en Visual Studio
2. Presionar F5 o hacer clic en "Start"
3. El servicio estará disponible en: `http://localhost:8080/AdminService`

### Opción 2: IIS
1. Publicar el proyecto
2. Configurar en IIS
3. Acceder al WSDL: `http://localhost:8080/AdminService?wsdl`

## 🧪 Probar el Servicio

### 1. Ver el WSDL
```
http://localhost:8080/AdminService?wsdl
```

### 2. Probar con WCF Test Client
```bash
# Ejecutar WCF Test Client
WcfTestClient.exe

# Agregar servicio:
# http://localhost:8080/AdminService
```

### 3. Ejemplo de código cliente C#

```csharp
// Agregar Service Reference al proyecto cliente
// URL: http://localhost:8080/AdminService

using (var client = new AdminServiceClient())
{
    // Listar ciudades
    var result = await client.ObtenerCiudadesAsync();
    if (result.Success)
    {
        foreach (var ciudad in result.Data)
        {
            Console.WriteLine($"Ciudad: {ciudad.Nombre}");
        }
    }
    
    // Crear ciudad
    var nuevaCiudad = new CiudadDTO { Nombre = "Esmeraldas" };
    var createResult = await client.CrearCiudadAsync(nuevaCiudad);
    if (createResult.Success)
    {
        Console.WriteLine($"Ciudad creada con ID: {createResult.Data}");
    }
    
    // Crear médico
    var nuevoMedico = new MedicoDTO
    {
        Nombre = "Juan",
        Apellido = "Pérez",
        Correo = "juan.perez@hospital.com",
        Cedula = "1234567890",
        IdEspecialidad = 1,
        IdCentroMedico = 1,
        Rol = "especialista",
        Activo = true
    };
    var medicoResult = await client.CrearMedicoAsync(nuevoMedico);
}
```

### 4. Ejemplo con PowerShell

```powershell
# Crear cliente del servicio
$uri = "http://localhost:8080/AdminService?wsdl"
$proxy = New-WebServiceProxy -Uri $uri -Namespace Hospital

# Listar ciudades
$resultado = $proxy.ObtenerCiudades()
$resultado.Data | Format-Table

# Crear ciudad
$ciudad = New-Object Hospital.CiudadDTO
$ciudad.Nombre = "Esmeraldas"
$resultado = $proxy.CrearCiudad($ciudad)
Write-Host "Ciudad creada con ID: $($resultado.Data)"
```

## 📊 Verificar Eventos en Kafka

```bash
# Consumir eventos de médicos
docker exec -it kafka kafka-console-consumer \
  --bootstrap-server localhost:9092 \
  --topic hospital-medico-events \
  --from-beginning

# Consumir eventos de ciudades
docker exec -it kafka kafka-console-consumer \
  --bootstrap-server localhost:9092 \
  --topic hospital-ciudad-events \
  --from-beginning
```

## 🔐 Seguridad

### Para Producción (modificar Web.config):
```xml
<!-- Cambiar includeExceptionDetailInFaults a false -->
<serviceDebug includeExceptionDetailInFaults="false" />

<!-- Habilitar HTTPS -->
<security mode="Transport">
  <transport clientCredentialType="None" />
</security>
```

## 📝 Notas Importantes

1. **Async/Await**: Todos los métodos son asíncronos usando `Task<T>`
2. **Transacciones**: Cada operación es atómica en la BD
3. **Kafka**: Los eventos se publican después de confirmar en BD
4. **Validaciones**: Se realizan antes de cualquier operación en BD
5. **Claves Foráneas**: Se respetan las restricciones de integridad referencial
6. **Timestamps**: `created_at` y `updated_at` se manejan automáticamente en la BD

## 🐛 Troubleshooting

### Error: No se puede conectar a MySQL
```bash
# Verificar que Docker esté corriendo
docker-compose ps

# Verificar conectividad
docker exec -it quito-db mysql -uroot -proot123 -e "SELECT 1"
```

### Error: No se puede conectar a Kafka
```bash
# Reiniciar Kafka
docker-compose restart kafka zookeeper

# Verificar logs
docker-compose logs -f kafka
```

### Error: Servicio WCF no inicia
1. Verificar que el puerto 8080 esté disponible
2. Revisar el archivo Web.config
3. Verificar que todas las dependencias estén instaladas
4. Revisar el Event Viewer de Windows

## 📚 Recursos Adicionales

- [Documentación WCF](https://docs.microsoft.com/en-us/dotnet/framework/wcf/)
- [MySql.Data Documentation](https://dev.mysql.com/doc/connector-net/en/)
- [Confluent Kafka .NET](https://docs.confluent.io/kafka-clients/dotnet/current/overview.html)
