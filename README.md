# 🏥 Sistema de Administración Hospitalaria - WCF Service

Sistema distribuido para la gestión administrativa de hospitales en Ecuador, implementado con WCF (Windows Communication Foundation), MariaDB en replicación maestro-esclavo, y mensajería asíncrona con Apache Kafka.

[![.NET Framework](https://img.shields.io/badge/.NET%20Framework-4.7.2-blue.svg)](https://dotnet.microsoft.com/)
[![MariaDB](https://img.shields.io/badge/MariaDB-10.6-green.svg)](https://mariadb.org/)
[![Kafka](https://img.shields.io/badge/Apache%20Kafka-7.2.2-red.svg)](https://kafka.apache.org/)
[![Docker](https://img.shields.io/badge/Docker-Compose-blue.svg)](https://www.docker.com/)

## 📋 Tabla de Contenidos

- [Descripción del Proyecto](#-descripción-del-proyecto)
- [Arquitectura del Sistema](#-arquitectura-del-sistema)
- [Características Principales](#-características-principales)
- [Prerequisitos](#-prerequisitos)
- [Guía de Inicio Rápido](#-guía-de-inicio-rápido)
- [Instalación Detallada](#-instalación-detallada)
- [Configuración](#-configuración)
- [Estructura del Proyecto](#-estructura-del-proyecto)
- [API Documentation](#-api-documentation)
- [Pruebas](#-pruebas)
- [Troubleshooting](#-troubleshooting)

---

## 🎯 Descripción del Proyecto

Sistema de administración hospitalaria distribuido diseñado para gestionar múltiples centros médicos en Ecuador. Implementa un servicio WCF con operaciones CRUD para la administración de:

- 🏙️ **Ciudades** - Ubicaciones geográficas
- 🏥 **Centros Médicos** - Hospitales y clínicas
- 🩺 **Especialidades** - Áreas médicas
- 👨‍⚕️ **Médicos** - Personal médico especializado
- 👥 **Empleados** - Personal administrativo y de enfermería

### Características Técnicas

- **Alta Disponibilidad**: 3 instancias MariaDB con replicación maestro-esclavo
- **Mensajería Asíncrona**: Apache Kafka para eventos de dominio
- **Validaciones Robustas**: Email, cédula ecuatoriana, roles, foreign keys
- **Reintentos Automáticos**: Kafka producer con retry logic y exponential backoff
- **Logging Completo**: Trazabilidad de todas las operaciones
- **Pruebas Automatizadas**: Colección SOAPUI con 30+ casos de prueba

---

## 🏗️ Arquitectura del Sistema

### Diagrama de Arquitectura General

```
┌─────────────────────────────────────────────────────────────────────┐
│                          CAPA DE CLIENTES                            │
│  ┌──────────────┐  ┌──────────────┐  ┌──────────────┐              │
│  │   SOAPUI     │  │   Postman    │  │  Cliente C#  │              │
│  └──────┬───────┘  └──────┬───────┘  └──────┬───────┘              │
│         │                  │                  │                       │
│         └──────────────────┼──────────────────┘                      │
│                            │                                          │
└────────────────────────────┼──────────────────────────────────────────┘
                             │ HTTP/SOAP
                             ▼
┌─────────────────────────────────────────────────────────────────────┐
│                       CAPA DE SERVICIO WCF                           │
│  ┌────────────────────────────────────────────────────────────┐    │
│  │              AdminService (IAdminService)                   │    │
│  │  ┌──────────┐ ┌──────────┐ ┌──────────┐ ┌──────────┐      │    │
│  │  │ Ciudades │ │ Centros  │ │Especial. │ │ Médicos  │ ...  │    │
│  │  │   CRUD   │ │   CRUD   │ │   CRUD   │ │   CRUD   │      │    │
│  │  └──────────┘ └──────────┘ └──────────┘ └──────────┘      │    │
│  │         │              │              │              │       │    │
│  │         ├──────────────┴──────────────┴──────────────┤      │    │
│  │         │          Validaciones & Logging             │      │    │
│  │         └─────────────────┬───────────────────────────┘      │    │
│  └───────────────────────────┼──────────────────────────────────┘    │
│                              │                                        │
└──────────────────────────────┼────────────────────────────────────────┘
                               │
                ┌──────────────┴──────────────┐
                │                             │
                ▼                             ▼
┌──────────────────────────────┐  ┌──────────────────────────┐
│    CAPA DE MENSAJERÍA        │  │   CAPA DE PERSISTENCIA   │
│  ┌────────────────────────┐  │  │  ┌────────────────────┐  │
│  │   Apache Kafka 7.2.2   │  │  │  │  MariaDB 10.6      │  │
│  │  ┌──────────────────┐  │  │  │  │  ┌──────────────┐  │  │
│  │  │  Zookeeper       │  │  │  │  │  │   MASTER     │  │  │
│  │  └──────────────────┘  │  │  │  │  │   (Quito)    │  │  │
│  │  Topics:               │  │  │  │  │  Port: 3306  │  │  │
│  │  • centros-medicos     │  │  │  │  └──────┬───────┘  │  │
│  │  • medicos-registrados │  │  │  │         │ Replica  │  │
│  │  • consultas-creadas   │  │  │  │         ├──────────┤  │
│  │  • empleados-eventos   │  │  │  │    ┌────▼────┐ ┌──▼──┐│
│  └────────────────────────┘  │  │  │    │ SLAVE 1 │ │SLAVE│││
│    Port: 9092                │  │  │    │(Guayaq.)│ │  2  │││
└──────────────────────────────┘  │  │    │  3307   │ │3308 │││
                                  │  │    └─────────┘ └─────┘││
                                  │  └────────────────────────┘│
                                  └────────────────────────────┘
```

### Arquitectura de Replicación MariaDB

```
                    ┌─────────────────────────┐
                    │   APLICACIÓN WCF        │
                    │   (Escritura/Lectura)   │
                    └───────────┬─────────────┘
                                │
                                │ Conexión Principal
                                ▼
                    ┌─────────────────────────┐
                    │   MARIADB MASTER        │
                    │   Server ID: 1          │
                    │   Port: 3306            │
                    │   Ciudad: Quito         │
                    │   ┌───────────────────┐ │
                    │   │  Binary Logs      │ │
                    │   │  Enabled          │ │
                    │   └───────────────────┘ │
                    └───────┬──────────┬──────┘
                            │          │
              ┌─────────────┘          └─────────────┐
              │ Replicación                Replicación│
              ▼                                      ▼
┌──────────────────────────┐          ┌──────────────────────────┐
│  MARIADB SLAVE 1         │          │  MARIADB SLAVE 2         │
│  Server ID: 2            │          │  Server ID: 3            │
│  Port: 3307              │          │  Port: 3308              │
│  Ciudad: Guayaquil       │          │  Ciudad: Cuenca          │
│  ┌────────────────────┐  │          │  ┌────────────────────┐  │
│  │  Relay Logs        │  │          │  │  Relay Logs        │  │
│  │  Read Only         │  │          │  │  Read Only         │  │
│  └────────────────────┘  │          │  └────────────────────┘  │
└──────────────────────────┘          └──────────────────────────┘
```

### Diagrama de Entidades (Modelo de Datos)

```
┌────────────────────┐
│      CIUDAD        │
│────────────────────│
│ PK id              │
│    nombre          │
│    fecha_creacion  │
└──────┬─────────────┘
       │ 1
       │
       │ N
┌──────▼─────────────────────┐
│    CENTRO_MEDICO           │
│────────────────────────────│
│ PK id                      │
│ FK id_ciudad               │
│    nombre                  │
│    direccion               │
│    telefono                │
│    email                   │
│    capacidad               │
│    tipo_centro             │◄───┐
│    fecha_creacion          │    │
└──────┬─────────────────────┘    │
       │ N                        │ N
       │                          │
       │ N                  ┌─────┴──────────────┐
┌──────▼─────────────┐      │   CONSULTA_MEDICA  │
│   ESPECIALIDAD     │      │────────────────────│
│────────────────────│      │ PK id              │
│ PK id              │      │ FK id_medico       │
│    nombre          │      │ FK id_paciente     │
│    descripcion     │      │ FK id_centro       │
│    fecha_creacion  │      │    fecha_consulta  │
└──────┬─────────────┘      │    diagnostico     │
       │ 1                  │    tratamiento     │
       │                    │    observaciones   │
       │ N                  │    costo           │
┌──────▼─────────────────┐  └────────────────────┘
│       MEDICO           │
│────────────────────────│
│ PK id                  │◄───────────┐
│ FK id_especialidad     │            │
│    nombres             │            │ N
│    apellidos           │      ┌─────┴──────────────┐
│    cedula              │      │   CITA_MEDICA      │
│    email               │      │────────────────────│
│    telefono            │      │ PK id              │
│    direccion           │      │ FK id_medico       │
│    fecha_nacimiento    │      │ FK id_paciente     │
│    genero              │      │    fecha_cita      │
│    rol                 │      │    hora_inicio     │
│    licencia_profesional│      │    hora_fin        │
│    fecha_contratacion  │      │    estado          │
│    salario             │      │    motivo          │
│    estado_activo       │      │    observaciones   │
└────────────────────────┘      └────────────────────┘
                                         │
                                         │ 1
                                         │
                                         │ 1
                                   ┌─────▼──────────────┐
                                   │      PACIENTE      │
                                   │────────────────────│
┌────────────────────┐             │ PK id              │
│     EMPLEADO       │             │    nombres         │
│────────────────────│             │    apellidos       │
│ PK id              │             │    cedula          │
│    nombres         │             │    email           │
│    apellidos       │             │    telefono        │
│    cedula          │             │    direccion       │
│    email           │             │    fecha_nacimiento│
│    telefono        │             │    genero          │
│    direccion       │             │    tipo_sangre     │
│    fecha_nacimiento│             │    alergias        │
│    genero          │             │    contacto_emerg  │
│    rol             │             │    fecha_registro  │
│    departamento    │             └────────┬───────────┘
│    fecha_contratac │                      │ 1
│    salario         │                      │
│    estado_activo   │                      │ N
└────────────────────┘                ┌─────▼────────────────┐
         │                            │  PACIENTE_HISTORIAL  │
         │ 1                          │──────────────────────│
         │                            │ PK id                │
         │ 1                          │ FK id_paciente       │
   ┌─────▼──────────┐                │    fecha_evento      │
   │    USUARIO     │                │    tipo_evento       │
   │────────────────│                │    descripcion       │
   │ PK id          │                │    medico_responsable│
   │ FK id_medico   │                │    observaciones     │
   │ FK id_empleado │                └──────────────────────┘
   │    username    │
   │    password    │
   │    email       │          ┌────────────────────┐
   │    rol         │          │    MEDICAMENTO     │
   │    estado_act  │          │────────────────────│
   │    ultimo_acce │          │ PK id              │
   │    fecha_crea  │          │    nombre          │
   └────────────────┘          │    descripcion     │
                               │    concentracion   │
                               │    presentacion    │
                               │    fabricante      │
                ┌──────────────┤    fecha_vencim    │
                │              │    precio          │
                │              │    stock           │
                │              └──────┬─────────────┘
                │ N                   │ N
                │                     │
          ┌─────▼─────────────────────▼──┐
          │   CITA_MEDICA_RECETA         │
          │──────────────────────────────│
          │ PK id                        │
          │ FK id_cita                   │
          │    fecha_emision             │
          │    diagnostico               │
          │    observaciones             │
          └──────┬───────────────────────┘
                 │ 1
                 │
                 │ N
          ┌──────▼───────────────────────┐
          │   RECETA_MEDICAMENTO         │
          │──────────────────────────────│
          │ PK id                        │
          │ FK id_receta                 │
          │ FK id_medicamento            │
          │    cantidad                  │
          │    dosis                     │
          │    frecuencia                │
          │    duracion_dias             │
          │    instrucciones             │
          └──────────────────────────────┘

┌────────────────────┐
│      FACTURA       │
│────────────────────│
│ PK id              │
│ FK id_consulta     │
│    numero_factura  │
│    fecha_emision   │
│    subtotal        │
│    impuestos       │
│    descuento       │
│    total           │
│    metodo_pago     │
│    estado_pago     │
│    fecha_pago      │
└────────────────────┘

LEYENDA:
─────────
PK = Primary Key
FK = Foreign Key
1  = Relación uno
N  = Relación muchos
```

### Descripción de Entidades Principales

| Entidad | Descripción | Campos Clave |
|---------|-------------|--------------|
| **CIUDAD** | Ubicaciones geográficas donde operan centros médicos | id, nombre |
| **CENTRO_MEDICO** | Hospitales y clínicas del sistema | id, id_ciudad, nombre, tipo_centro |
| **ESPECIALIDAD** | Áreas médicas especializadas | id, nombre, descripcion |
| **MEDICO** | Personal médico especializado | id, id_especialidad, cedula, licencia_profesional |
| **EMPLEADO** | Personal administrativo y de enfermería | id, cedula, rol, departamento |
| **PACIENTE** | Pacientes registrados en el sistema | id, cedula, tipo_sangre, alergias |
| **CONSULTA_MEDICA** | Consultas realizadas | id, id_medico, id_paciente, diagnostico |
| **CITA_MEDICA** | Citas programadas | id, id_medico, id_paciente, estado |
| **USUARIO** | Usuarios del sistema (médicos/empleados) | id, username, rol, id_medico/id_empleado |
| **MEDICAMENTO** | Catálogo de medicamentos | id, nombre, stock, precio |
| **RECETA** | Recetas médicas emitidas | id, id_cita, diagnostico |
| **FACTURA** | Facturación de servicios | id, id_consulta, total, estado_pago |

---

## ✨ Características Principales

### 🔐 Validaciones
- ✅ **Email**: Formato RFC 5322 con regex
- ✅ **Cédula**: 10 dígitos, validación de formato ecuatoriano
- ✅ **Roles**: ENUM validado (médicos: 4 roles, empleados: 4 roles)
- ✅ **Foreign Keys**: Verificación de existencia antes de INSERT
- ✅ **Duplicados**: Control de emails y cédulas únicas

### 🔄 Replicación de Base de Datos
- ✅ **Maestro-Esclavo**: 1 MASTER + 2 SLAVES
- ✅ **Replicación Binlog**: Asíncrona y automática
- ✅ **Alta Disponibilidad**: Failover manual disponible
- ✅ **Geografía**: Quito (Master), Guayaquil (Slave 1), Cuenca (Slave 2)

### 📨 Mensajería Kafka
- ✅ **4 Topics Especializados**: centros-medicos, medicos, consultas, empleados
- ✅ **Retry Logic**: 3 intentos con exponential backoff (1s, 2s, 3s)
- ✅ **Idempotencia**: EnableIdempotence=true
- ✅ **Compresión**: Snappy para optimizar ancho de banda
- ✅ **Logging**: Trazabilidad completa de mensajes

### 🧪 Testing
- ✅ **SOAPUI Project**: 20+ operaciones pre-configuradas
- ✅ **Test Suites**: 3 suites automatizados
- ✅ **Assertions**: Validaciones automáticas de respuestas
- ✅ **30 Casos de Prueba**: Documentados y categorizados

---

## 📦 Prerequisitos

### Software Requerido

| Software | Versión Mínima | Propósito |
|----------|---------------|-----------|
| **Windows** | 10/11 o Server 2019+ | Sistema operativo |
| **.NET Framework** | 4.7.2 | Runtime WCF |
| **Visual Studio** | 2019/2022 | IDE de desarrollo |
| **Docker Desktop** | 20.10+ | Contenedores |
| **Docker Compose** | 1.29+ | Orquestación |
| **Git** | 2.30+ | Control de versiones |

### Paquetes NuGet

```powershell
# WCF HTTP Binding
Install-Package System.ServiceModel.Http -Version 8.1.2

# MySQL Connector
Install-Package MySql.Data -Version 8.0.33

# Kafka Client
Install-Package Confluent.Kafka -Version 1.9.3

# JSON Serialization
Install-Package Newtonsoft.Json -Version 13.0.3
```

---

## 🚀 Guía de Inicio Rápido

### Opción 1: Script Automático (Recomendado)

```bash
# 1. Crear script quick-start.sh
cat > quick-start.sh << 'EOF'
#!/bin/bash
echo "🚀 Iniciando Sistema Hospitalario..."

# Levantar infraestructura
echo "📦 Iniciando contenedores Docker..."
docker-compose up -d
sleep 10

# Configurar replicación
echo "🔄 Configurando replicación MariaDB..."
bash setup-replication.sh

# Inicializar base de datos
echo "💾 Inicializando base de datos..."
bash init-database.sh

echo ""
echo "✅ Sistema listo!"
echo "📍 Siguiente paso: Abrir Visual Studio y presionar F5"
echo "🌐 WSDL: http://localhost:8080/AdminService?wsdl"
EOF

# 2. Ejecutar
chmod +x quick-start.sh
./quick-start.sh

# 3. Abrir Visual Studio
# File → Open → Project/Solution → WcfService1.sln
# Presionar F5

# 4. Verificar
# Abrir navegador: http://localhost:8080/AdminService?wsdl
```

### Opción 2: Manual Paso a Paso

```bash
# Paso 1: Levantar infraestructura
docker-compose up -d

# Paso 2: Configurar replicación
bash setup-replication.sh

# Paso 3: Inicializar BD
bash init-database.sh

# Paso 4: Abrir Visual Studio y presionar F5
```

---

## 🔧 Instalación Detallada

Ver [QUICK-START-GUIDE.md](QUICK-START-GUIDE.md) para instrucciones paso a paso completas.

---

## ⚙️ Configuración

### Connection Strings (Web.config)

```xml
<connectionStrings>
  <!-- MASTER - Escritura y lectura -->
  <add name="HospitalDB" 
       connectionString="Server=localhost;Port=3306;Database=hospital_db;Uid=hospital_admin;Pwd=admin123;" />
</connectionStrings>
```

### Kafka Settings (Web.config)

```xml
<appSettings>
  <add key="KafkaBootstrapServers" value="localhost:9092"/>
  <add key="KafkaMaxRetries" value="3"/>
  <add key="KafkaRetryDelayMs" value="1000"/>
</appSettings>
```

---

## 📂 Estructura del Proyecto

```
WcfService1/
├── 📄 README.md                          # Este archivo
├── 📄 docker-compose.yml                 # Infraestructura
├── 📄 schema.sql                         # BD Schema + Datos
│
├── 📁 WcfService1/                       # Proyecto WCF
│   ├── 📄 IAdminService.cs              # Contrato (25 operaciones)
│   ├── 📄 AdminService.cs               # Implementación
│   ├── 📄 Web.config                    # Configuración
│   ├── 📁 Database/
│   │   └── DatabaseConnection.cs        # MySQL Client
│   └── 📁 Kafka/
│       └── KafkaProducer.cs             # Kafka Producer
│
├── 📁 config/                            # Config MariaDB
│   ├── quito-master.cnf
│   ├── guayaquil-slave.cnf
│   └── cuenca-slave.cnf
│
├── 📁 scripts/
│   ├── setup-replication.sh             # Setup replicación
│   ├── init-database.sh                 # Inicializar BD
│   └── monitor-kafka.sh                 # Monitor Kafka
│
└── 📁 docs/                              # Documentación
    ├── SOAPUI-TESTING-GUIDE.md
    ├── SOAP-EXAMPLES.md
    └── KAFKA-PRODUCER-GUIDE.md
```

### Archivos Importantes

| Archivo | Propósito | ¿Modificar? |
|---------|-----------|-------------|
| `docker-compose.yml` | Infraestructura | ⚠️ Solo puertos |
| `Web.config` | Config WCF + BD | ✅ Sí |
| `schema.sql` | BD Schema | ✅ Sí |
| `IAdminService.cs` | Contrato servicio | ✅ Sí |
| `setup-replication.sh` | Setup BD | ⚠️ Solo si cambia BD |

---

## 📡 API Documentation

### Endpoints del Servicio WCF

El servicio WCF expone un único endpoint SOAP con 25 operaciones agrupadas por entidad:

**Base URL**: `http://localhost:58508/AdminService.svc`  
**WSDL**: `http://localhost:58508/AdminService.svc?wsdl`  
**Binding**: wsHttpBinding  
**Namespace**: `http://tempuri.org/`

### Operaciones Disponibles (25 endpoints)

#### 🏙️ CIUDADES (5 operaciones)

| Operación | Método SOAP | Descripción | Parámetros |
|-----------|-------------|-------------|------------|
| `ObtenerCiudades` | Request/Response | Lista todas las ciudades | Ninguno |
| `ObtenerCiudadPorId` | Request/Response | Obtiene una ciudad por ID | `int id` |
| `CrearCiudad` | Request/Response | Crea una nueva ciudad | `CiudadDTO ciudad` |
| `ActualizarCiudad` | Request/Response | Actualiza una ciudad existente | `CiudadDTO ciudad` |
| `EliminarCiudad` | Request/Response | Elimina una ciudad por ID | `int id` |

#### 🏥 CENTROS MÉDICOS (5 operaciones)

| Operación | Método SOAP | Descripción | Parámetros |
|-----------|-------------|-------------|------------|
| `ObtenerCentrosMedicos` | Request/Response | Lista todos los centros médicos | Ninguno |
| `ObtenerCentroMedicoPorId` | Request/Response | Obtiene un centro por ID | `int id` |
| `CrearCentroMedico` | Request/Response | Crea un nuevo centro médico | `CentroMedicoDTO centro` |
| `ActualizarCentroMedico` | Request/Response | Actualiza un centro existente | `CentroMedicoDTO centro` |
| `EliminarCentroMedico` | Request/Response | Elimina un centro por ID | `int id` |

#### 🩺 ESPECIALIDADES (5 operaciones)

| Operación | Método SOAP | Descripción | Parámetros |
|-----------|-------------|-------------|------------|
| `ObtenerEspecialidades` | Request/Response | Lista todas las especialidades | Ninguno |
| `ObtenerEspecialidadPorId` | Request/Response | Obtiene una especialidad por ID | `int id` |
| `CrearEspecialidad` | Request/Response | Crea una nueva especialidad | `EspecialidadDTO especialidad` |
| `ActualizarEspecialidad` | Request/Response | Actualiza una especialidad existente | `EspecialidadDTO especialidad` |
| `EliminarEspecialidad` | Request/Response | Elimina una especialidad por ID | `int id` |

#### 👨‍⚕️ MÉDICOS (5 operaciones)

| Operación | Método SOAP | Descripción | Parámetros |
|-----------|-------------|-------------|------------|
| `ObtenerMedicos` | Request/Response | Lista todos los médicos | Ninguno |
| `ObtenerMedicoPorId` | Request/Response | Obtiene un médico por ID | `int id` |
| `CrearMedico` | Request/Response | Crea un nuevo médico | `MedicoDTO medico` |
| `ActualizarMedico` | Request/Response | Actualiza un médico existente | `MedicoDTO medico` |
| `EliminarMedico` | Request/Response | Elimina un médico por ID | `int id` |

#### 👥 EMPLEADOS (5 operaciones)

| Operación | Método SOAP | Descripción | Parámetros |
|-----------|-------------|-------------|------------|
| `ObtenerEmpleados` | Request/Response | Lista todos los empleados | Ninguno |
| `ObtenerEmpleadoPorId` | Request/Response | Obtiene un empleado por ID | `int id` |
| `CrearEmpleado` | Request/Response | Crea un nuevo empleado | `EmpleadoDTO empleado` |
| `ActualizarEmpleado` | Request/Response | Actualiza un empleado existente | `EmpleadoDTO empleado` |
| `EliminarEmpleado` | Request/Response | Elimina un empleado por ID | `int id` |

### Estructura de Respuesta

Todas las operaciones retornan un objeto `ServiceResponse<T>` con la siguiente estructura:

```xml
<ServiceResponse>
  <Success>true</Success>
  <Message>Operación exitosa</Message>
  <Data><!-- Datos específicos según la operación --></Data>
</ServiceResponse>
```

### Data Transfer Objects (DTOs)

#### CiudadDTO
```xml
<CiudadDTO>
  <Id>1</Id>
  <Nombre>Quito</Nombre>
  <FechaCreacion>2024-01-15T10:30:00</FechaCreacion>
</CiudadDTO>
```

#### CentroMedicoDTO
```xml
<CentroMedicoDTO>
  <Id>1</Id>
  <IdCiudad>1</IdCiudad>
  <Nombre>Hospital Metropolitano</Nombre>
  <Direccion>Av. Mariana de Jesús y Occidental</Direccion>
  <Telefono>023998000</Telefono>
  <Email>contacto@metropolitano.ec</Email>
  <Capacidad>500</Capacidad>
  <TipoCentro>Hospital General</TipoCentro>
  <FechaCreacion>2024-01-15T10:30:00</FechaCreacion>
</CentroMedicoDTO>
```

#### EspecialidadDTO
```xml
<EspecialidadDTO>
  <Id>1</Id>
  <Nombre>Cardiología</Nombre>
  <Descripcion>Especialidad médica del corazón</Descripcion>
  <FechaCreacion>2024-01-15T10:30:00</FechaCreacion>
</EspecialidadDTO>
```

#### MedicoDTO
```xml
<MedicoDTO>
  <Id>1</Id>
  <IdEspecialidad>1</IdEspecialidad>
  <Nombres>Juan Carlos</Nombres>
  <Apellidos>Pérez García</Apellidos>
  <Cedula>1712345678</Cedula>
  <Email>juan.perez@hospital.ec</Email>
  <Telefono>0987654321</Telefono>
  <Direccion>Av. 6 de Diciembre N34-123</Direccion>
  <FechaNacimiento>1980-05-15</FechaNacimiento>
  <Genero>M</Genero>
  <Rol>Médico Especialista</Rol>
  <LicenciaProfesional>MSP-2023-001234</LicenciaProfesional>
  <FechaContratacion>2023-01-10</FechaContratacion>
  <Salario>3500.00</Salario>
  <EstadoActivo>true</EstadoActivo>
</MedicoDTO>
```

#### EmpleadoDTO
```xml
<EmpleadoDTO>
  <Id>1</Id>
  <Nombres>María</Nombres>
  <Apellidos>González López</Apellidos>
  <Cedula>1798765432</Cedula>
  <Email>maria.gonzalez@hospital.ec</Email>
  <Telefono>0991234567</Telefono>
  <Direccion>Calle Los Cipreses 234</Direccion>
  <FechaNacimiento>1992-08-20</FechaNacimiento>
  <Genero>F</Genero>
  <Rol>Enfermera</Rol>
  <Departamento>Emergencias</Departamento>
  <FechaContratacion>2022-06-01</FechaContratacion>
  <Salario>1200.00</Salario>
  <EstadoActivo>true</EstadoActivo>
</EmpleadoDTO>
```

### Ejemplos de Uso SOAP

#### Crear Ciudad

```xml
<!-- Crear Ciudad -->
<soapenv:Envelope xmlns:soapenv="http://schemas.xmlsoap.org/soap/envelope/" 
                  xmlns:tem="http://tempuri.org/" 
                  xmlns:wcf="http://schemas.datacontract.org/2004/07/WcfService1">
   <soapenv:Body>
      <tem:CrearCiudad>
         <tem:ciudad>
            <wcf:Nombre>Esmeraldas</wcf:Nombre>
         </tem:ciudad>
      </tem:CrearCiudad>
   </soapenv:Body>
</soapenv:Envelope>

<!-- Response -->
<CrearCiudadResult>
   <Success>true</Success>
   <Message>Ciudad creada exitosamente</Message>
   <Data>11</Data>
</CrearCiudadResult>
```

Ver documentación completa: [SOAP-EXAMPLES.md](SOAP-EXAMPLES.md)

### Códigos de Error

| Código | Descripción |
|--------|-------------|
| `INVALID_DATA` | Datos faltantes |
| `INVALID_EMAIL` | Email incorrecto |
| `INVALID_CEDULA` | Cédula inválida |
| `DUPLICATE_EMAIL` | Email duplicado |
| `NOT_FOUND` | No existe |
| `DATABASE_ERROR` | Error BD |

---

## 🧪 Pruebas

### Con SOAPUI (Recomendado)

```bash
# 1. Descargar: https://www.soapui.org/downloads/soapui/
# 2. Importar: AdminService-soapui-project.xml
# 3. Ejecutar Test Suite
```

### Con WCF Test Client

```bash
# Buscar en Windows: WcfTestClient.exe
# Agregar servicio: http://localhost:8080/AdminService?wsdl
```

### Con Postman

```bash
# New → SOAP Request
# URL: http://localhost:8080/AdminService
# Body: Copiar XML de SOAP-EXAMPLES.md
```

---

## 🔧 Troubleshooting

### Docker no inicia

```bash
docker ps  # Verificar Docker está corriendo
# Reiniciar Docker Desktop si falla
```

### Error conexión MariaDB

```bash
docker ps | grep mariadb  # Verificar contenedores
docker logs mariadb-quito-master  # Ver logs
```

### Servicio WCF no responde

```bash
# Verificar puerto 8080 no está ocupado
netstat -ano | findstr :8080

# Acceder WSDL
# http://localhost:8080/AdminService?wsdl
```

### Kafka no envía mensajes

```bash
docker logs kafka  # Ver logs Kafka
bash monitor-kafka.sh  # Monitorear topics
```

---

## 👥 Equipo de Desarrollo

### Distribución de Responsabilidades

| Integrante | Responsabilidades Backend | Responsabilidades Frontend/Testing |
|------------|---------------------------|-----------------------------------|
| **Josué García** | Arquitectura del sistema WCF y diseño de servicios. Implementación de `IAdminService` y contratos SOAP. Configuración de replicación MariaDB maestro-esclavo | Configuración de endpoints WCF. Documentación de API con ejemplos SOAP. Creación de colección SOAPUI para pruebas |
| **David Barragán** | Diseño e implementación de base de datos (schema.sql). Configuración de conexiones MySQL con `DatabaseConnection.cs`. Implementación de validaciones (email, cédula, foreign keys) | Desarrollo de módulo de pruebas con WCF Test Client. Creación de scripts de monitoreo de base de datos |
| **Joel Bonilla** | Implementación de operaciones CRUD para Ciudades, Centros Médicos y Especialidades en `AdminService.cs`. Manejo de transacciones y rollback | Diseño de casos de prueba para módulos de ciudades, centros médicos y especialidades. Testing de validaciones |
| **David Manjarres** | Implementación de operaciones CRUD para Médicos y Empleados en `AdminServicePartial.cs`. Integración con Kafka Producer (`KafkaProducer.cs`) para eventos asíncronos | Configuración de Docker Compose. Pruebas de integración con Kafka. Monitoreo de topics y mensajería |

*Distribución de trabajo en el equipo de desarrollo del Sistema Hospitalario WCF*

### Roles Técnicos Específicos

#### 🏗️ Arquitectura e Infraestructura
- **Líder**: Josué García
- **Responsabilidades**:
  - Diseño de arquitectura distribuida (WCF + MariaDB + Kafka)
  - Definición de contratos de servicio (`IAdminService`)
  - Configuración de binding SOAP (wsHttpBinding)
  - Documentación técnica y diagramas de arquitectura

#### 💾 Base de Datos y Persistencia
- **Líder**: David Barragán
- **Responsabilidades**:
  - Diseño del modelo de datos (13 tablas relacionadas)
  - Implementación de stored procedures y triggers
  - Configuración de replicación MariaDB (1 Master + 2 Slaves)
  - Optimización de queries y creación de índices
  - Validaciones de integridad referencial

#### 🔧 Lógica de Negocio (Módulo 1)
- **Líder**: Joel Bonilla
- **Responsabilidades**:
  - Implementación CRUD: `Ciudades`, `CentrosMedicos`, `Especialidades`
  - Validaciones de negocio para catálogos base
  - Manejo de errores y excepciones
  - Testing unitario de servicios

#### 👨‍⚕️ Lógica de Negocio (Módulo 2)
- **Líder**: David Manjarres
- **Responsabilidades**:
  - Implementación CRUD: `Medicos`, `Empleados`
  - Validaciones complejas (cédula ecuatoriana, roles, licencias)
  - Integración con Kafka para eventos de dominio
  - Configuración de retry logic y manejo de errores asíncronos

#### 📡 Mensajería y Eventos
- **Responsable**: David Manjarres (con soporte de Josué García)
- **Responsabilidades**:
  - Implementación de `KafkaProducer.cs`
  - Configuración de 4 topics especializados
  - Retry logic con exponential backoff (3 intentos)
  - Logging y trazabilidad de mensajes
  - Monitoreo de Kafka con scripts bash

#### 🧪 Testing y QA
- **Líder**: David Barragán (coordinación general)
- **Distribución**:
  - **Joel Bonilla**: Test suites para módulos de catálogos
  - **David Manjarres**: Test suites para módulos de personal médico
  - **Todos**: Creación de casos de prueba en SOAPUI (30+ casos)
- **Responsabilidades**:
  - Diseño de colección SOAPUI con assertions
  - Pruebas de integración (WCF + MariaDB + Kafka)
  - Pruebas de replicación y failover
  - Documentación de casos de prueba

#### 🐳 DevOps e Infraestructura
- **Líder**: David Manjarres
- **Responsabilidades**:
  - Configuración de `docker-compose.yml`
  - Scripts de automatización (setup-replication.sh, init-database.sh)
  - Monitoreo de contenedores Docker
  - Troubleshooting de problemas de infraestructura

### Matriz de Contribución por Componente

| Componente | Josué | David B. | Joel | David M. |
|------------|-------|----------|------|----------|
| **IAdminService.cs** (Contrato) | 🟢 Lead | 🟡 Review | 🟡 Review | 🟡 Review |
| **AdminService.cs** (Ciudades, Centros, Especialidades) | 🟡 Review | 🟡 Support | 🟢 Lead | ⚪ N/A |
| **AdminServicePartial.cs** (Médicos, Empleados) | 🟡 Review | 🟡 Support | ⚪ N/A | 🟢 Lead |
| **DatabaseConnection.cs** | 🟡 Review | 🟢 Lead | 🟡 Support | 🟡 Support |
| **KafkaProducer.cs** | 🟡 Review | ⚪ N/A | ⚪ N/A | 🟢 Lead |
| **schema.sql** | 🟡 Review | 🟢 Lead | 🟡 Input | 🟡 Input |
| **docker-compose.yml** | 🟢 Design | 🟡 Review | 🟡 Review | 🟢 Implement |
| **Web.config** | 🟢 Lead | 🟡 Support | ⚪ N/A | 🟡 Support |
| **SOAPUI Tests** | 🟡 Review | 🟢 Coordinate | 🟡 Create | 🟡 Create |
| **Documentación** | 🟢 Lead | 🟡 Contribute | 🟡 Contribute | 🟡 Contribute |

**Leyenda:**
- 🟢 **Lead**: Responsable principal (desarrollo, decisiones técnicas)
- 🟡 **Support/Review**: Soporte, revisión de código, input técnico
- ⚪ **N/A**: No aplica o involucramiento mínimo

---

## 📚 Documentación Adicional

- 📖 [Guía de Inicio Rápido](QUICK-START-GUIDE.md)
- 📖 [Testing con SOAPUI](SOAPUI-TESTING-GUIDE.md)
- 📖 [Ejemplos SOAP](SOAP-EXAMPLES.md)
- 📖 [Guía Kafka](KAFKA-PRODUCER-GUIDE.md)
- 📖 [Diseño BD](DATABASE.md)

---

## 📞 Comandos Útiles

```bash
# Ver logs contenedor
docker logs -f mariadb-quito-master

# Reiniciar todo
docker-compose restart

# Detener todo
docker-compose down

# Detener y eliminar datos
docker-compose down -v

# Ver estado replicación
docker exec mariadb-guayaquil-slave mysql -u root -prootpassword \
  -e "SHOW SLAVE STATUS\G" | grep Running

# Monitorear Kafka
bash monitor-kafka.sh
```

---

**Desarrollado con ❤️ para la gestión hospitalaria en Ecuador**

*Sistema Distribuido | WCF | MariaDB | Apache Kafka*
# File → Open → Project/Solution → WcfService1.sln
# Presionar F5

# 4. Verificar
# Abrir navegador: http://localhost:8080/AdminService?wsdl
```

### Opción 2: Manual Paso a Paso

```bash
# Paso 1: Levantar infraestructura
docker-compose up -d

# Paso 2: Configurar replicación
bash setup-replication.sh

# Paso 3: Inicializar BD
bash init-database.sh

# Paso 4: Abrir Visual Studio y presionar F5
bash setup-replication.sh
```

O manualmente:

#### Crear usuario de replicación en el MASTER
```bash
docker exec -it quito-db mysql -uroot -proot123 -e "
CREATE USER IF NOT EXISTS 'repl_user'@'%' IDENTIFIED BY 'repl_pass';
GRANT REPLICATION SLAVE ON *.* TO 'repl_user'@'%';
FLUSH PRIVILEGES;
"
```

#### Obtener posición del binlog
```bash
docker exec -it quito-db mysql -uroot -proot123 -e "SHOW MASTER STATUS\G"
```

#### Configurar cada SLAVE
```bash
# Guayaquil
docker exec -it guayaquil-db mysql -uroot -proot123 -e "
STOP SLAVE;
CHANGE MASTER TO
  MASTER_HOST='quito-db',
  MASTER_USER='repl_user',
  MASTER_PASSWORD='repl_pass',
  MASTER_LOG_FILE='mysql-bin.000001',
  MASTER_LOG_POS=0;
START SLAVE;
"

# Cuenca
docker exec -it cuenca-db mysql -uroot -proot123 -e "
STOP SLAVE;
CHANGE MASTER TO
  MASTER_HOST='quito-db',
  MASTER_USER='repl_user',
  MASTER_PASSWORD='repl_pass',
  MASTER_LOG_FILE='mysql-bin.000001',
  MASTER_LOG_POS=0;
START SLAVE;
"
```

### 4. Verificar replicación

```bash
# Verificar SLAVE Guayaquil
docker exec -it guayaquil-db mysql -uroot -proot123 -e "SHOW SLAVE STATUS\G" | grep Running

# Verificar SLAVE Cuenca
docker exec -it cuenca-db mysql -uroot -proot123 -e "SHOW SLAVE STATUS\G" | grep Running
```

Ambos deben mostrar:
- `Slave_IO_Running: Yes`
- `Slave_SQL_Running: Yes`

### 5. Probar la replicación

```bash
# Crear una tabla en el MASTER
docker exec -it quito-db mysql -uroot -proot123 hospital_db -e "
CREATE TABLE test_replication (
  id INT PRIMARY KEY AUTO_INCREMENT,
  mensaje VARCHAR(100),
  fecha TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);
INSERT INTO test_replication (mensaje) VALUES ('Test desde Quito');
"

# Verificar en los SLAVES
docker exec -it guayaquil-db mysql -uroot -proot123 hospital_db -e "SELECT * FROM test_replication;"
docker exec -it cuenca-db mysql -uroot -proot123 hospital_db -e "SELECT * FROM test_replication;"
```

## Conectarse a las Bases de Datos

### Desde aplicación local
```
Host: localhost
Puertos: 3306 (Quito), 3307 (Guayaquil), 3308 (Cuenca)
Usuario: hospital_user
Password: hospital_pass
Database: hospital_db
```

### Desde otro contenedor Docker
```
Host: quito-db / guayaquil-db / cuenca-db
Puerto: 3306
Usuario: hospital_user
Password: hospital_pass
Database: hospital_db
```

## Kafka

### Crear un topic
```bash
docker exec -it kafka kafka-topics --create \
  --bootstrap-server localhost:9092 \
  --topic hospital-events \
  --partitions 3 \
  --replication-factor 1
```

### Listar topics
```bash
docker exec -it kafka kafka-topics --list --bootstrap-server localhost:9092
```

### Producir mensajes
```bash
docker exec -it kafka kafka-console-producer \
  --bootstrap-server localhost:9092 \
  --topic hospital-events
```

### Consumir mensajes
```bash
docker exec -it kafka kafka-console-consumer \
  --bootstrap-server localhost:9092 \
  --topic hospital-events \
  --from-beginning
```

## Comandos Útiles

### Detener todos los servicios
```bash
docker-compose down
```

### Detener y eliminar volúmenes (CUIDADO: borra los datos)
```bash
docker-compose down -v
```

### Ver logs de un servicio
```bash
docker-compose logs -f quito-db
docker-compose logs -f kafka
```

### Reiniciar un servicio
```bash
docker-compose restart quito-db
```

## Estructura de Archivos

```
.
├── docker-compose.yml          # Configuración principal
├── config/
│   ├── quito-master.cnf       # Configuración MASTER
│   ├── guayaquil-slave.cnf    # Configuración SLAVE 1
│   └── cuenca-slave.cnf       # Configuración SLAVE 2
├── setup-replication.sh        # Script de configuración
└── README.md                   # Este archivo
```

## Troubleshooting

### La replicación no funciona
1. Verificar que el MASTER esté corriendo: `docker-compose ps`
2. Revisar logs: `docker-compose logs quito-db`
3. Verificar conectividad de red: `docker exec -it guayaquil-db ping quito-db`
4. Reconfigurar la replicación ejecutando nuevamente `setup-replication.sh`

### Kafka no se conecta
1. Esperar unos segundos después de levantar los contenedores
2. Verificar que Zookeeper esté corriendo: `docker-compose logs zookeeper`
3. Reiniciar Kafka: `docker-compose restart kafka`

### Error de permisos en volúmenes
Si hay problemas con permisos en Linux:
```bash
sudo chown -R 999:999 volumes/
```
