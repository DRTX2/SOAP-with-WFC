# 🏗️ Arquitectura del Sistema - Documentación Técnica

## 📋 Tabla de Contenidos

- [Vista General](#vista-general)
- [Diagrama de Arquitectura](#diagrama-de-arquitectura)
- [Flujos de Datos](#flujos-de-datos)
- [Secuencias de Operación](#secuencias-de-operación)
- [Componentes del Sistema](#componentes-del-sistema)
- [Patrones de Diseño](#patrones-de-diseño)
- [Escalabilidad](#escalabilidad)

---

## 🎯 Vista General

El sistema implementa una arquitectura distribuida de 3 capas con alta disponibilidad, replicación de datos y mensajería asíncrona.

### Características Arquitectónicas

- **Patrón**: Service-Oriented Architecture (SOA)
- **Protocolo**: SOAP sobre HTTP
- **Persistencia**: MariaDB con replicación maestro-esclavo
- **Mensajería**: Apache Kafka con topics especializados
- **Alta Disponibilidad**: 3 nodos de base de datos
- **Consistencia**: Eventual (replicación asíncrona)

---

## 🏗️ Diagrama de Arquitectura

### Arquitectura Completa

```
┌─────────────────────────────────────────────────────────────────────────────────┐
│                              CAPA DE PRESENTACIÓN                                │
│                                                                                  │
│   ┌─────────────┐  ┌─────────────┐  ┌─────────────┐  ┌─────────────┐         │
│   │   Browser   │  │   SOAPUI    │  │   Postman   │  │  Cliente C# │         │
│   │  (WSDL UI)  │  │  (Testing)  │  │   (API)     │  │  (Desktop)  │         │
│   └──────┬──────┘  └──────┬──────┘  └──────┬──────┘  └──────┬──────┘         │
│          │                 │                 │                 │                 │
│          └─────────────────┴─────────────────┴─────────────────┘                │
│                                      │                                           │
└──────────────────────────────────────┼───────────────────────────────────────────┘
                                       │
                                       │ HTTP/SOAP (XML)
                                       │ Port: 8080
                                       │
┌──────────────────────────────────────▼───────────────────────────────────────────┐
│                          CAPA DE LÓGICA DE NEGOCIO                               │
│                                                                                  │
│   ┌──────────────────────────────────────────────────────────────────────┐     │
│   │                     AdminService (WCF Service)                        │     │
│   │  ┌────────────────────────────────────────────────────────────────┐  │     │
│   │  │              IAdminService Interface Contract                   │  │     │
│   │  │  ┌──────────┐ ┌──────────┐ ┌──────────┐ ┌──────────┐ ┌──────┐ │  │     │
│   │  │  │ Ciudad   │ │ Centro   │ │Especial. │ │ Médico   │ │Empleado││  │     │
│   │  │  │ Manager  │ │ Médico   │ │ Manager  │ │ Manager  │ │Manager││  │     │
│   │  │  │          │ │ Manager  │ │          │ │          │ │       ││  │     │
│   │  │  │ 5 ops    │ │ 5 ops    │ │ 5 ops    │ │ 5 ops    │ │ 5 ops ││  │     │
│   │  │  └────┬─────┘ └────┬─────┘ └────┬─────┘ └────┬─────┘ └───┬──┘│  │     │
│   │  │       │            │             │            │            │    │  │     │
│   │  └───────┼────────────┼─────────────┼────────────┼────────────┼────┘  │     │
│   │          │            │             │            │            │       │     │
│   │  ┌───────▼────────────▼─────────────▼────────────▼────────────▼────┐  │     │
│   │  │                    Validation Layer                            │  │     │
│   │  │  • ValidarEmail()         • ValidarCamposRequeridos()         │  │     │
│   │  │  • ValidarCedula()        • ValidarRoles()                    │  │     │
│   │  │  • ValidarDuplicados()    • ValidarForeignKeys()              │  │     │
│   │  └──────────────────────────┬─────────────────────────────────────┘  │     │
│   │                             │                                        │     │
│   │  ┌──────────────────────────▼─────────────────────────────────────┐  │     │
│   │  │                    Logging & Monitoring                        │  │     │
│   │  │  • Debug.WriteLine()      • Trace.Write()                      │  │     │
│   │  │  • Exception Handling     • Operation Results                  │  │     │
│   │  └────────────────────────────────────────────────────────────────┘  │     │
│   └──────────────────────────────────────────────────────────────────────┘     │
│                                      │                                           │
└──────────────────────────────────────┼───────────────────────────────────────────┘
                                       │
                        ┌──────────────┴──────────────┐
                        │                             │
                        ▼                             ▼
┌────────────────────────────────────┐  ┌──────────────────────────────────────┐
│       CAPA DE MENSAJERÍA           │  │     CAPA DE PERSISTENCIA             │
│                                    │  │                                       │
│  ┌──────────────────────────────┐  │  │  ┌────────────────────────────────┐  │
│  │    KafkaProducer Component   │  │  │  │   DatabaseConnection Manager   │  │
│  │  ┌────────────────────────┐  │  │  │  │  ┌──────────────────────────┐  │  │
│  │  │  ProducerConfig        │  │  │  │  │  │  Connection Pooling      │  │  │
│  │  │  • Acks: All           │  │  │  │  │  │  • Max Pool Size: 100    │  │  │
│  │  │  • Idempotence: true   │  │  │  │  │  │  • Timeout: 30s          │  │  │
│  │  │  • Compression: Snappy │  │  │  │  │  │  • Async Support         │  │  │
│  │  │  • Retries: 3          │  │  │  │  │  └──────────────────────────┘  │  │
│  │  └────────────────────────┘  │  │  │  │                                │  │
│  │                               │  │  │  │  ┌──────────────────────────┐  │  │
│  │  ┌────────────────────────┐  │  │  │  │  │  SQL Query Executor      │  │  │
│  │  │  Retry Logic           │  │  │  │  │  │  • Prepared Statements   │  │  │
│  │  │  • Max: 3 attempts     │  │  │  │  │  │  • Transaction Support   │  │  │
│  │  │  • Delay: Exponential  │  │  │  │  │  │  • Error Handling        │  │  │
│  │  │  • Backoff: 1s,2s,3s   │  │  │  │  │  └──────────────────────────┘  │  │
│  │  └────────────────────────┘  │  │  │  └────────────────────────────────┘  │
│  └──────────────┬───────────────┘  │  │                   │                   │
│                 │                   │  │                   │                   │
│                 ▼                   │  │                   ▼                   │
│  ┌──────────────────────────────┐  │  │  ┌────────────────────────────────┐  │
│  │     Apache Kafka 7.2.2       │  │  │  │        MariaDB Cluster         │  │
│  │  Port: 9092                  │  │  │  │                                │  │
│  │  ┌────────────────────────┐  │  │  │  │  ┌──────────────────────────┐  │  │
│  │  │  Zookeeper             │  │  │  │  │  │   MASTER (Quito)         │  │  │
│  │  │  Port: 2181            │  │  │  │  │  │   Port: 3306             │  │  │
│  │  │  • Leader Election     │  │  │  │  │  │   Server ID: 1           │  │  │
│  │  │  • Configuration Mgmt  │  │  │  │  │  │   ┌────────────────────┐ │  │  │
│  │  └────────────────────────┘  │  │  │  │  │   │  Binary Logging   │ │  │  │
│  │                               │  │  │  │  │   │  Enabled          │ │  │  │
│  │  Topics (4):                  │  │  │  │  │   │  Format: ROW      │ │  │  │
│  │  ┌────────────────────────┐  │  │  │  │  │   └────────────────────┘ │  │  │
│  │  │ centros-medicos-nuevos │  │  │  │  │  │   Read/Write             │  │  │
│  │  ├────────────────────────┤  │  │  │  │  └────────┬──────────┬──────┘  │  │
│  │  │ medicos-registrados    │  │  │  │  │           │          │         │  │
│  │  ├────────────────────────┤  │  │  │  │     Binlog│Repl.     │Binlog   │  │
│  │  │ consultas-creadas      │  │  │  │  │           │          │Repl.    │  │  │
│  │  ├────────────────────────┤  │  │  │  │           ▼          ▼         │  │
│  │  │ empleados-eventos      │  │  │  │  │  ┌────────────┐ ┌───────────┐  │  │
│  │  └────────────────────────┘  │  │  │  │  │  SLAVE 1   │ │  SLAVE 2  │  │  │
│  │                               │  │  │  │  │ (Guayaquil)│ │  (Cuenca) │  │  │
│  │  Partitions: 3 per topic      │  │  │  │  │  Port:3307 │ │ Port:3308 │  │  │
│  │  Replication: 1               │  │  │  │  │  Server:2  │ │ Server:3  │  │  │
│  │  Retention: 7 days            │  │  │  │  │  Read-Only │ │ Read-Only │  │  │
│  └──────────────────────────────┘  │  │  │  └────────────┘ └───────────┘  │  │
│                                    │  │  └────────────────────────────────────┘  │
└────────────────────────────────────┘  └──────────────────────────────────────────┘
                  ▲                                          │
                  │                                          │
                  │         Event Notifications              │  Query Results
                  └──────────────────────────────────────────┘
```

---

## 🔄 Flujos de Datos

### Flujo 1: Operación CREATE (Escritura)

```
┌──────────┐                                                    ┌──────────────┐
│ Cliente  │                                                    │   Master DB  │
└────┬─────┘                                                    └──────┬───────┘
     │                                                                 │
     │  1. SOAP Request: CrearCentroMedico()                          │
     ├─────────────────────────────────────────────────────────►      │
     │                                                                 │
┌────▼─────┐                                                          │
│   WCF    │  2. ValidarEmail(email)                                 │
│ Service  │  3. ValidarCamposRequeridos()                           │
└────┬─────┘  4. ValidarCiudadExiste(ciudadId)                       │
     │                                                                 │
     │  5. INSERT INTO centro_medico VALUES (...)                     │
     ├─────────────────────────────────────────────────────────►      │
     │                                                                 │
     │  6. ID: 123, Rows Affected: 1                                  │
     ◄─────────────────────────────────────────────────────────       │
     │                                                                 │
     │                                                           7. Binary Log Event
     │                                                                 ├──────────┐
     │                                                                 │          │
     │                                                           ┌─────▼────┐ ┌──▼────┐
     │                                                           │ Slave 1  │ │Slave 2│
     │                                                           │ (Async)  │ │(Async)│
┌────▼─────┐                                                    └──────────┘ └───────┘
│  Kafka   │  8. SendCentroMedicoNuevoAsync()
│ Producer │     Topic: centros-medicos-nuevos
└────┬─────┘     Message: {id:123, action:"CREATE", ...}
     │
     │  9. Retry Logic (max 3 intentos)
     │     • Attempt 1: Success → ACK
     │     • (si falla) Attempt 2: Wait 1s → Retry
     │     • (si falla) Attempt 3: Wait 2s → Retry
     │
     │  10. Produce to Kafka
     ├──────────────────────────────────►
     │                                   ┌────────────┐
     │  11. ACK                          │   Kafka    │
     ◄───────────────────────────────────┤  Broker    │
     │                                   │  Topic:    │
┌────▼─────┐                             │  centros-  │
│   WCF    │                             │  medicos   │
│ Service  │                             └────────────┘
└────┬─────┘
     │
     │  12. OperationResult{Success:true, Data:123}
     ├─────────────────────────────────────────────────────────►
     │                                                    ┌──────────┐
     │                                                    │ Cliente  │
     │                                                    └──────────┘
```

### Flujo 2: Operación READ (Lectura)

```
┌──────────┐
│ Cliente  │
└────┬─────┘
     │
     │  1. SOAP Request: ObtenerCentrosMedicos()
     ├─────────────────────────────────────────────────►
     │                                            ┌─────────┐
     │                                            │   WCF   │
     │                                            │ Service │
     │                                            └────┬────┘
     │                                                 │
     │                                                 │  2. SELECT * FROM centro_medico
     │                                                 │     JOIN ciudad ON ...
     │                                                 │
     │  Puede leer de MASTER o SLAVE                   ▼
     │  (configuración en Web.config)         ┌──────────────────┐
     │                                        │   MariaDB Node   │
     │                                        │  (Master/Slave)  │
     │                                        └────────┬─────────┘
     │                                                 │
     │                                                 │  3. ResultSet (10 rows)
     │                                                 ▼
     │                                            ┌─────────┐
     │                                            │   WCF   │
     │                                            │ Service │
     │                                            └────┬────┘
     │                                                 │
     │                                                 │  4. Map to DTOs
     │                                                 │     List<CentroMedicoDto>
     │                                                 │
     │  5. OperationResult{Success:true, Data:[...]}   │
     ◄─────────────────────────────────────────────────┤
     │                                                 │
┌────▼─────┐
│ Cliente  │
└──────────┘
```

### Flujo 3: Replicación MariaDB

```
                    ┌─────────────────────────┐
                    │   MASTER (Quito)        │
                    │   Port: 3306            │
                    │                         │
                    │   1. INSERT/UPDATE/     │
                    │      DELETE executed    │
                    │                         │
                    │   2. Write to Binary Log│
                    │      ┌─────────────────┐│
                    │      │ binlog.000001   ││
                    │      │ Position: 12345 ││
                    │      └─────────────────┘│
                    └───────────┬─────────────┘
                                │
                                │ Binary Log Stream
                                │
                ┌───────────────┴───────────────┐
                │                               │
                ▼                               ▼
    ┌──────────────────────┐        ┌──────────────────────┐
    │  SLAVE 1 (Guayaquil) │        │  SLAVE 2 (Cuenca)    │
    │  Port: 3307          │        │  Port: 3308          │
    │                      │        │                      │
    │  1. IO Thread        │        │  1. IO Thread        │
    │     • Connect Master │        │     • Connect Master │
    │     • Read Binlog    │        │     • Read Binlog    │
    │     • Write Relay Log│        │     • Write Relay Log│
    │                      │        │                      │
    │  2. SQL Thread       │        │  2. SQL Thread       │
    │     • Read Relay Log │        │     • Read Relay Log │
    │     • Execute Events │        │     • Execute Events │
    │     • Update Data    │        │     • Update Data    │
    │                      │        │                      │
    │  ┌────────────────┐  │        │  ┌────────────────┐  │
    │  │ Relay Log      │  │        │  │ Relay Log      │  │
    │  │ relay.000001   │  │        │  │ relay.000001   │  │
    │  └────────────────┘  │        │  └────────────────┘  │
    │                      │        │                      │
    │  Status:             │        │  Status:             │
    │  Slave_IO: Running   │        │  Slave_IO: Running   │
    │  Slave_SQL: Running  │        │  Slave_SQL: Running  │
    │  Lag: ~100ms         │        │  Lag: ~100ms         │
    └──────────────────────┘        └──────────────────────┘
```

---

## 🎬 Secuencias de Operación

### Secuencia 1: Crear Centro Médico con Validaciones

```mermaid
sequenceDiagram
    participant C as Cliente
    participant WCF as AdminService
    participant V as Validadores
    participant DB as MariaDB Master
    participant K as KafkaProducer
    participant T as Kafka Topic
    
    C->>WCF: CrearCentroMedico(centroMedicoDto)
    
    WCF->>V: ValidarCamposRequeridos()
    V-->>WCF: OK
    
    WCF->>V: ValidarEmail(email)
    alt Email inválido
        V-->>WCF: Error: INVALID_EMAIL
        WCF-->>C: OperationResult{Success:false}
    else Email válido
        V-->>WCF: OK
    end
    
    WCF->>DB: SELECT id FROM ciudad WHERE id=?
    alt Ciudad no existe
        DB-->>WCF: Empty ResultSet
        WCF-->>C: Error: FOREIGN_KEY_ERROR
    else Ciudad existe
        DB-->>WCF: Row found
    end
    
    WCF->>DB: INSERT INTO centro_medico VALUES (...)
    DB-->>WCF: ID: 123
    
    DB->>DB: Write to Binary Log
    Note over DB: Async replication to slaves
    
    WCF->>K: SendCentroMedicoNuevoAsync(data)
    
    loop Retry hasta 3 intentos
        K->>T: Produce message
        alt Kafka OK
            T-->>K: ACK
        else Kafka Error
            K->>K: Wait exponential backoff
        end
    end
    
    K-->>WCF: Success/Failure
    WCF-->>C: OperationResult{Success:true, Data:123}
```

### Secuencia 2: Failover de Base de Datos (Manual)

```
┌──────────┐                                               ┌─────────────┐
│   App    │                                               │   Master    │
│   WCF    │───────────────────────────────────────────────│  (FAILED)   │
└────┬─────┘      Connection attempts failing              └─────────────┘
     │
     │  1. Connection Error
     │     Exception: Unable to connect
     │
     │  2. Admin reconfigures connection string
     │     Change Port: 3306 → 3307
     │     (Point to Guayaquil Slave)
     │
     │  3. Promote Slave to Master
     │     docker exec mariadb-guayaquil-slave mysql
     │     STOP SLAVE;
     │     RESET SLAVE ALL;
     │
┌────▼─────┐                                               ┌─────────────┐
│   App    │                                               │   NEW       │
│   WCF    │───────────────────────────────────────────────│  Master     │
└──────────┘       Connection successful                   │ (Guayaquil) │
                                                            │  Port: 3307 │
                                                            └─────────────┘
```

---

## 🧩 Componentes del Sistema

### 1. WCF Service Layer

**Responsabilidades:**
- Exponer endpoints SOAP
- Validar datos de entrada
- Ejecutar lógica de negocio
- Gestionar transacciones
- Notificar eventos via Kafka

**Tecnologías:**
- .NET Framework 4.7.2
- System.ServiceModel
- wsHttpBinding

**Archivos clave:**
- `IAdminService.cs` - Contrato
- `AdminService.cs` - Implementación
- `Web.config` - Configuración

### 2. Database Layer

**Responsabilidades:**
- Almacenar datos persistentes
- Replicar cambios entre nodos
- Garantizar integridad referencial
- Optimizar consultas

**Tecnologías:**
- MariaDB 10.6
- MySQL Connector 8.0.33
- InnoDB Engine

**Configuración:**
- 1 Master (escritura)
- 2 Slaves (lectura)
- Replicación binlog asíncrona

### 3. Messaging Layer

**Responsabilidades:**
- Publicar eventos de dominio
- Garantizar entrega de mensajes
- Retry logic automático
- Serialización JSON

**Tecnologías:**
- Apache Kafka 7.2.2
- Confluent.Kafka Client 1.9.3
- Zookeeper 3.x

**Topics:**
- `centros-medicos-nuevos`
- `medicos-registrados`
- `consultas-creadas`
- `empleados-eventos`

---

## 🎨 Patrones de Diseño

### 1. Service Layer Pattern

```
┌─────────────────────────────────┐
│      IAdminService              │
│      (Interface/Contract)        │
│  • ObtenerCiudades()            │
│  • CrearCiudad()                │
│  • ActualizarCiudad()           │
│  • EliminarCiudad()             │
└─────────────┬───────────────────┘
              │
              │ implements
              │
┌─────────────▼───────────────────┐
│      AdminService               │
│      (Implementation)            │
│  • Business Logic               │
│  • Validation                   │
│  • Database Access              │
│  • Kafka Notifications          │
└─────────────────────────────────┘
```

### 2. Data Transfer Object (DTO) Pattern

```csharp
// Separación entre entidad de BD y DTO de servicio
[DataContract]
public class CentroMedicoDto
{
    [DataMember] public int Id { get; set; }
    [DataMember] public string Nombre { get; set; }
    [DataMember] public string Direccion { get; set; }
    [DataMember] public int CiudadId { get; set; }
    [DataMember] public string NombreCiudad { get; set; } // JOIN
}
```

### 3. Result Pattern

```csharp
// Wrapper para respuestas consistentes
public class OperationResult<T>
{
    public bool Success { get; set; }
    public string Message { get; set; }
    public string ErrorCode { get; set; }
    public T Data { get; set; }
}
```

### 4. Retry Pattern (Kafka)

```csharp
// Reintentos con exponential backoff
int attempt = 0;
while (attempt < _maxRetries)
{
    try {
        await _producer.ProduceAsync(topic, message);
        return true;
    }
    catch (Exception ex) {
        attempt++;
        await Task.Delay(_retryDelayMs * attempt);
    }
}
return false;
```

### 5. Connection Pool Pattern

```csharp
// MySqlConnection usa pooling interno
// Max Pool Size=100, Min Pool Size=10
// Connection Timeout=30s
```

---

## 📈 Escalabilidad

### Escalabilidad Horizontal

#### Base de Datos
```
ACTUAL:
┌────────┐
│ Master │
└───┬────┘
    ├────► Slave 1
    └────► Slave 2

ESCALADO:
┌────────┐
│ Master │
└───┬────┘
    ├────► Slave 1
    ├────► Slave 2
    ├────► Slave 3 (nuevo)
    └────► Slave 4 (nuevo)

Beneficio: Más lectura distribuida
```

#### Kafka
```
ACTUAL:
┌───────┐
│ Kafka │ (1 broker)
└───────┘

ESCALADO:
┌───────┐  ┌───────┐  ┌───────┐
│Kafka 1│  │Kafka 2│  │Kafka 3│
└───────┘  └───────┘  └───────┘
   (Cluster con replicación)

Beneficio: Alta disponibilidad + throughput
```

#### WCF Service
```
ACTUAL:
┌─────────────┐
│ IIS/WCF     │
│ localhost   │
│ Port: 8080  │
└─────────────┘

ESCALADO:
┌─────────────┐  ┌─────────────┐  ┌─────────────┐
│ IIS/WCF 1   │  │ IIS/WCF 2   │  │ IIS/WCF 3   │
│ server1:8080│  │ server2:8080│  │ server3:8080│
└─────────────┘  └─────────────┘  └─────────────┘
        │                │                │
        └────────────────┼────────────────┘
                         │
                  ┌──────▼──────┐
                  │ Load        │
                  │ Balancer    │
                  │ (IIS ARR/   │
                  │  Nginx)     │
                  └─────────────┘

Beneficio: Distribución de carga
```

### Límites de Capacidad Actuales

| Componente | Límite | Bottleneck |
|------------|--------|-----------|
| WCF Service | ~1000 req/s | CPU + Thread Pool |
| MariaDB Master | ~5000 writes/s | Disco I/O |
| MariaDB Slaves | ~10000 reads/s | Network |
| Kafka | ~100k msg/s | Disco |

### Optimizaciones Recomendadas

1. **Caching**
```csharp
// Agregar MemoryCache para ciudades/especialidades
private static MemoryCache _cache = new MemoryCache("AdminCache");
```

2. **Índices de BD**
```sql
-- Ya implementados
CREATE INDEX idx_medico_cedula ON medico(cedula);
CREATE INDEX idx_medico_correo ON medico(correo);
```

3. **Connection Pooling**
```xml
<!-- Web.config -->
Max Pool Size=100; Min Pool Size=10
```

4. **Async/Await**
```csharp
// Ya implementado en todas las operaciones
public async Task<OperationResult<List<CiudadDto>>> ObtenerCiudades()
```

---

## 🔒 Seguridad

### Actual
- Autenticación: None (servicio interno)
- Transporte: HTTP (no HTTPS)
- Inyección SQL: Prevención con parámetros

### Recomendaciones Producción
```xml
<!-- Web.config -->
<wsHttpBinding>
  <binding name="SecureBinding">
    <security mode="Transport">
      <transport clientCredentialType="Windows"/>
    </security>
  </binding>
</wsHttpBinding>
```

---

**Ver también:**
- [README.md](README.md) - Guía principal
- [QUICK-START-GUIDE.md](QUICK-START-GUIDE.md) - Inicio rápido
- [API-DOCUMENTATION.md](API-DOCUMENTATION.md) - Documentación de API
