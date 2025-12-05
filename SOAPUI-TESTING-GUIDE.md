# Guía de Pruebas con SOAPUI - AdminService

## 📋 Contenido

1. [Instalación y Configuración](#instalación-y-configuración)
2. [Importar Proyecto](#importar-proyecto)
3. [Estructura del Proyecto](#estructura-del-proyecto)
4. [Ejemplos de Mensajes SOAP](#ejemplos-de-mensajes-soap)
5. [Test Suites](#test-suites)
6. [Assertions y Validaciones](#assertions-y-validaciones)
7. [Troubleshooting](#troubleshooting)

---

## 🚀 Instalación y Configuración

### Requisitos Previos
- SOAPUI 5.7.0 o superior (Open Source o Pro)
- Servicio WCF AdminService ejecutándose en `http://localhost:8080/AdminService`
- Base de datos MariaDB con datos iniciales cargados

### Descargar SOAPUI
```bash
# Descargar desde:
https://www.soapui.org/downloads/soapui/

# O usar Postman (soporte SOAP):
https://www.postman.com/downloads/
```

---

## 📥 Importar Proyecto

### Método 1: SOAPUI Desktop

1. Abrir SOAPUI
2. File → Import Project
3. Seleccionar archivo: `AdminService-soapui-project.xml`
4. Click en "OK"

### Método 2: Crear desde WSDL

1. File → New SOAP Project
2. Project Name: `AdminService`
3. Initial WSDL: `http://localhost:8080/AdminService?wsdl`
4. Click en "OK"

---

## 🏗️ Estructura del Proyecto

```
AdminService/
├── AdminServiceSoap (Interface)
│   ├── Ciudades
│   │   ├── ObtenerCiudades
│   │   ├── CrearCiudad
│   │   ├── ActualizarCiudad
│   │   └── EliminarCiudad
│   ├── Centros Médicos
│   │   ├── ObtenerCentrosMedicos
│   │   ├── CrearCentroMedico
│   │   ├── ActualizarCentroMedico
│   │   └── EliminarCentroMedico
│   ├── Especialidades
│   │   ├── ObtenerEspecialidades
│   │   ├── CrearEspecialidad
│   │   ├── ActualizarEspecialidad
│   │   └── EliminarEspecialidad
│   ├── Médicos
│   │   ├── ObtenerMedicos
│   │   ├── CrearMedico
│   │   ├── ActualizarMedico
│   │   └── EliminarMedico
│   └── Empleados
│       ├── ObtenerEmpleados
│       ├── CrearEmpleado
│       ├── ActualizarEmpleado
│       └── EliminarEmpleado
└── Test Suites
    ├── CRUD Ciudades - Flujo Completo
    ├── Validación de Datos Inválidos
    └── CRUD Centro Médico - Flujo Completo
```

---

## 📨 Ejemplos de Mensajes SOAP

### 1. CIUDADES

#### 1.1 Crear Ciudad

**Request:**
```xml
<soapenv:Envelope xmlns:soapenv="http://schemas.xmlsoap.org/soap/envelope/" 
                  xmlns:tem="http://tempuri.org/" 
                  xmlns:wcf="http://schemas.datacontract.org/2004/07/WcfService1">
   <soapenv:Header/>
   <soapenv:Body>
      <tem:CrearCiudad>
         <tem:ciudad>
            <wcf:Id>0</wcf:Id>
            <wcf:Nombre>Esmeraldas</wcf:Nombre>
         </tem:ciudad>
      </tem:CrearCiudad>
   </soapenv:Body>
</soapenv:Envelope>
```

**Response Exitoso:**
```xml
<s:Envelope xmlns:s="http://schemas.xmlsoap.org/soap/envelope/">
   <s:Body>
      <CrearCiudadResponse xmlns="http://tempuri.org/">
         <CrearCiudadResult xmlns:a="http://schemas.datacontract.org/2004/07/WcfService1" 
                           xmlns:i="http://www.w3.org/2001/XMLSchema-instance">
            <a:Success>true</a:Success>
            <a:Message>Ciudad creada exitosamente</a:Message>
            <a:ErrorCode i:nil="true"/>
            <a:Data>11</a:Data>
         </CrearCiudadResult>
      </CrearCiudadResponse>
   </s:Body>
</s:Envelope>
```

**Response Error (Nombre vacío):**
```xml
<s:Envelope xmlns:s="http://schemas.xmlsoap.org/soap/envelope/">
   <s:Body>
      <CrearCiudadResponse xmlns="http://tempuri.org/">
         <CrearCiudadResult xmlns:a="http://schemas.datacontract.org/2004/07/WcfService1">
            <a:Success>false</a:Success>
            <a:Message>El nombre de la ciudad es requerido</a:Message>
            <a:ErrorCode>INVALID_DATA</a:ErrorCode>
            <a:Data>0</a:Data>
         </CrearCiudadResult>
      </CrearCiudadResponse>
   </s:Body>
</s:Envelope>
```

#### 1.2 Obtener Ciudades

**Request:**
```xml
<soapenv:Envelope xmlns:soapenv="http://schemas.xmlsoap.org/soap/envelope/" 
                  xmlns:tem="http://tempuri.org/">
   <soapenv:Header/>
   <soapenv:Body>
      <tem:ObtenerCiudades/>
   </soapenv:Body>
</soapenv:Envelope>
```

**Response:**
```xml
<s:Envelope xmlns:s="http://schemas.xmlsoap.org/soap/envelope/">
   <s:Body>
      <ObtenerCiudadesResponse xmlns="http://tempuri.org/">
         <ObtenerCiudadesResult xmlns:a="http://schemas.datacontract.org/2004/07/WcfService1">
            <a:Success>true</a:Success>
            <a:Message>Ciudades obtenidas exitosamente</a:Message>
            <a:ErrorCode i:nil="true"/>
            <a:Data xmlns:b="http://schemas.microsoft.com/2003/10/Serialization/Arrays">
               <b:anyType i:type="a:CiudadDto">
                  <a:Id>1</a:Id>
                  <a:Nombre>Quito</a:Nombre>
               </b:anyType>
               <b:anyType i:type="a:CiudadDto">
                  <a:Id>2</a:Id>
                  <a:Nombre>Guayaquil</a:Nombre>
               </b:anyType>
               <b:anyType i:type="a:CiudadDto">
                  <a:Id>3</a:Id>
                  <a:Nombre>Cuenca</a:Nombre>
               </b:anyType>
            </a:Data>
         </ObtenerCiudadesResult>
      </ObtenerCiudadesResponse>
   </s:Body>
</s:Envelope>
```

---

### 2. CENTROS MÉDICOS

#### 2.1 Crear Centro Médico

**Request:**
```xml
<soapenv:Envelope xmlns:soapenv="http://schemas.xmlsoap.org/soap/envelope/" 
                  xmlns:tem="http://tempuri.org/" 
                  xmlns:wcf="http://schemas.datacontract.org/2004/07/WcfService1">
   <soapenv:Header/>
   <soapenv:Body>
      <tem:CrearCentroMedico>
         <tem:centroMedico>
            <wcf:Id>0</wcf:Id>
            <wcf:Nombre>Hospital de Especialidades Los Ríos</wcf:Nombre>
            <wcf:Direccion>Av. Principal 456, Babahoyo</wcf:Direccion>
            <wcf:CiudadId>2</wcf:CiudadId>
            <wcf:Telefono>05-2730210</wcf:Telefono>
            <wcf:Email>contacto@hospitalesmeraldas.gob.ec</wcf:Email>
         </tem:centroMedico>
      </tem:CrearCentroMedico>
   </soapenv:Body>
</soapenv:Envelope>
```

**Response Exitoso:**
```xml
<s:Envelope xmlns:s="http://schemas.xmlsoap.org/soap/envelope/">
   <s:Body>
      <CrearCentroMedicoResponse xmlns="http://tempuri.org/">
         <CrearCentroMedicoResult xmlns:a="http://schemas.datacontract.org/2004/07/WcfService1">
            <a:Success>true</a:Success>
            <a:Message>Centro médico creado exitosamente</a:Message>
            <a:ErrorCode i:nil="true"/>
            <a:Data>11</a:Data>
         </CrearCentroMedicoResult>
      </CrearCentroMedicoResponse>
   </s:Body>
</s:Envelope>
```

**Response Error (Email inválido):**
```xml
<s:Envelope xmlns:s="http://schemas.xmlsoap.org/soap/envelope/">
   <s:Body>
      <CrearCentroMedicoResponse xmlns="http://tempuri.org/">
         <CrearCentroMedicoResult xmlns:a="http://schemas.datacontract.org/2004/07/WcfService1">
            <a:Success>false</a:Success>
            <a:Message>El correo electrónico no tiene un formato válido</a:Message>
            <a:ErrorCode>INVALID_EMAIL</a:ErrorCode>
            <a:Data>0</a:Data>
         </CrearCentroMedicoResult>
      </CrearCentroMedicoResponse>
   </s:Body>
</s:Envelope>
```

#### 2.2 Obtener Centros Médicos

**Request:**
```xml
<soapenv:Envelope xmlns:soapenv="http://schemas.xmlsoap.org/soap/envelope/" 
                  xmlns:tem="http://tempuri.org/">
   <soapenv:Header/>
   <soapenv:Body>
      <tem:ObtenerCentrosMedicos/>
   </soapenv:Body>
</soapenv:Envelope>
```

**Response:**
```xml
<s:Envelope xmlns:s="http://schemas.xmlsoap.org/soap/envelope/">
   <s:Body>
      <ObtenerCentrosMedicosResponse xmlns="http://tempuri.org/">
         <ObtenerCentrosMedicosResult xmlns:a="http://schemas.datacontract.org/2004/07/WcfService1">
            <a:Success>true</a:Success>
            <a:Message>Centros médicos obtenidos exitosamente</a:Message>
            <a:Data xmlns:b="http://schemas.microsoft.com/2003/10/Serialization/Arrays">
               <b:anyType i:type="a:CentroMedicoDto">
                  <a:Id>1</a:Id>
                  <a:Nombre>Hospital Metropolitano</a:Nombre>
                  <a:Direccion>Av. Mariana de Jesús Oe7-47</a:Direccion>
                  <a:CiudadId>1</a:CiudadId>
                  <a:NombreCiudad>Quito</a:NombreCiudad>
                  <a:Telefono>02-399-8000</a:Telefono>
                  <a:Email>info@hospitalmetropolitano.org</a:Email>
               </b:anyType>
            </a:Data>
         </ObtenerCentrosMedicosResult>
      </ObtenerCentrosMedicosResponse>
   </s:Body>
</s:Envelope>
```

---

### 3. MÉDICOS

#### 3.1 Crear Médico

**Request:**
```xml
<soapenv:Envelope xmlns:soapenv="http://schemas.xmlsoap.org/soap/envelope/" 
                  xmlns:tem="http://tempuri.org/" 
                  xmlns:wcf="http://schemas.datacontract.org/2004/07/WcfService1">
   <soapenv:Header/>
   <soapenv:Body>
      <tem:CrearMedico>
         <tem:medico>
            <wcf:Id>0</wcf:Id>
            <wcf:Nombre>Juan Carlos</wcf:Nombre>
            <wcf:Apellido>Pérez González</wcf:Apellido>
            <wcf:Correo>juan.perez@hospitalmetropolitano.org</wcf:Correo>
            <wcf:Telefono>0998765432</wcf:Telefono>
            <wcf:Cedula>1712345678</wcf:Cedula>
            <wcf:IdEspecialidad>1</wcf:IdEspecialidad>
            <wcf:IdCentroMedico>1</wcf:IdCentroMedico>
            <wcf:Rol>especialista</wcf:Rol>
            <wcf:Activo>true</wcf:Activo>
         </tem:medico>
      </tem:CrearMedico>
   </soapenv:Body>
</soapenv:Envelope>
```

**Valores válidos para Rol:**
- `medico_general`
- `especialista`
- `jefe_servicio`
- `residente`

**Response Exitoso:**
```xml
<s:Envelope xmlns:s="http://schemas.xmlsoap.org/soap/envelope/">
   <s:Body>
      <CrearMedicoResponse xmlns="http://tempuri.org/">
         <CrearMedicoResult xmlns:a="http://schemas.datacontract.org/2004/07/WcfService1">
            <a:Success>true</a:Success>
            <a:Message>Médico creado exitosamente</a:Message>
            <a:Data>11</a:Data>
         </CrearMedicoResult>
      </CrearMedicoResponse>
   </s:Body>
</s:Envelope>
```

**Response Error (Cédula duplicada):**
```xml
<s:Envelope xmlns:s="http://schemas.xmlsoap.org/soap/envelope/">
   <s:Body>
      <CrearMedicoResponse xmlns="http://tempuri.org/">
         <CrearMedicoResult xmlns:a="http://schemas.datacontract.org/2004/07/WcfService1">
            <a:Success>false</a:Success>
            <a:Message>Ya existe un médico con esa cédula</a:Message>
            <a:ErrorCode>DUPLICATE_CEDULA</a:ErrorCode>
            <a:Data>0</a:Data>
         </CrearMedicoResult>
      </CrearMedicoResponse>
   </s:Body>
</s:Envelope>
```

#### 3.2 Obtener Médicos

**Request:**
```xml
<soapenv:Envelope xmlns:soapenv="http://schemas.xmlsoap.org/soap/envelope/" 
                  xmlns:tem="http://tempuri.org/">
   <soapenv:Header/>
   <soapenv:Body>
      <tem:ObtenerMedicos/>
   </soapenv:Body>
</soapenv:Envelope>
```

**Response:**
```xml
<s:Envelope xmlns:s="http://schemas.xmlsoap.org/soap/envelope/">
   <s:Body>
      <ObtenerMedicosResponse xmlns="http://tempuri.org/">
         <ObtenerMedicosResult xmlns:a="http://schemas.datacontract.org/2004/07/WcfService1">
            <a:Success>true</a:Success>
            <a:Message>Médicos obtenidos exitosamente</a:Message>
            <a:Data xmlns:b="http://schemas.microsoft.com/2003/10/Serialization/Arrays">
               <b:anyType i:type="a:MedicoDto">
                  <a:Id>1</a:Id>
                  <a:Nombre>Carlos</a:Nombre>
                  <a:Apellido>Pérez</a:Apellido>
                  <a:Correo>carlos.perez@hospitalmetropolitano.org</a:Correo>
                  <a:Telefono>0998765432</a:Telefono>
                  <a:Cedula>1712345678</a:Cedula>
                  <a:IdEspecialidad>1</a:IdEspecialidad>
                  <a:NombreEspecialidad>Cardiología</a:NombreEspecialidad>
                  <a:IdCentroMedico>1</a:IdCentroMedico>
                  <a:NombreCentroMedico>Hospital Metropolitano</a:NombreCentroMedico>
                  <a:Rol>especialista</a:Rol>
                  <a:Activo>true</a:Activo>
               </b:anyType>
            </a:Data>
         </ObtenerMedicosResult>
      </ObtenerMedicosResponse>
   </s:Body>
</s:Envelope>
```

---

### 4. EMPLEADOS

#### 4.1 Crear Empleado

**Request:**
```xml
<soapenv:Envelope xmlns:soapenv="http://schemas.xmlsoap.org/soap/envelope/" 
                  xmlns:tem="http://tempuri.org/" 
                  xmlns:wcf="http://schemas.datacontract.org/2004/07/WcfService1">
   <soapenv:Header/>
   <soapenv:Body>
      <tem:CrearEmpleado>
         <tem:empleado>
            <wcf:Id>0</wcf:Id>
            <wcf:Nombre>María José</wcf:Nombre>
            <wcf:Apellido>Rodríguez López</wcf:Apellido>
            <wcf:Correo>maria.rodriguez@hospitalmetropolitano.org</wcf:Correo>
            <wcf:Telefono>0987654321</wcf:Telefono>
            <wcf:Cedula>1723456789</wcf:Cedula>
            <wcf:Cargo>Enfermera Jefe</wcf:Cargo>
            <wcf:IdCentroMedico>1</wcf:IdCentroMedico>
            <wcf:Rol>enfermero</wcf:Rol>
            <wcf:Activo>true</wcf:Activo>
         </tem:empleado>
      </tem:CrearEmpleado>
   </soapenv:Body>
</soapenv:Envelope>
```

**Valores válidos para Rol:**
- `administrativo`
- `enfermero`
- `auxiliar`
- `tecnico`

**Response:**
```xml
<s:Envelope xmlns:s="http://schemas.xmlsoap.org/soap/envelope/">
   <s:Body>
      <CrearEmpleadoResponse xmlns="http://tempuri.org/">
         <CrearEmpleadoResult xmlns:a="http://schemas.datacontract.org/2004/07/WcfService1">
            <a:Success>true</a:Success>
            <a:Message>Empleado creado exitosamente</a:Message>
            <a:Data>11</a:Data>
         </CrearEmpleadoResult>
      </CrearEmpleadoResponse>
   </s:Body>
</s:Envelope>
```

---

### 5. ESPECIALIDADES

#### 5.1 Crear Especialidad

**Request:**
```xml
<soapenv:Envelope xmlns:soapenv="http://schemas.xmlsoap.org/soap/envelope/" 
                  xmlns:tem="http://tempuri.org/" 
                  xmlns:wcf="http://schemas.datacontract.org/2004/07/WcfService1">
   <soapenv:Header/>
   <soapenv:Body>
      <tem:CrearEspecialidad>
         <tem:especialidad>
            <wcf:Id>0</wcf:Id>
            <wcf:Nombre>Endocrinología</wcf:Nombre>
            <wcf:Descripcion>Especialidad médica que estudia las glándulas endocrinas y las hormonas</wcf:Descripcion>
         </tem:especialidad>
      </tem:CrearEspecialidad>
   </soapenv:Body>
</soapenv:Envelope>
```

**Response:**
```xml
<s:Envelope xmlns:s="http://schemas.xmlsoap.org/soap/envelope/">
   <s:Body>
      <CrearEspecialidadResponse xmlns="http://tempuri.org/">
         <CrearEspecialidadResult xmlns:a="http://schemas.datacontract.org/2004/07/WcfService1">
            <a:Success>true</a:Success>
            <a:Message>Especialidad creada exitosamente</a:Message>
            <a:Data>11</a:Data>
         </CrearEspecialidadResult>
      </CrearEspecialidadResponse>
   </s:Body>
</s:Envelope>
```

---

## 🧪 Test Suites

### Test Suite 1: CRUD Ciudades - Flujo Completo

**Objetivo:** Validar el ciclo completo de creación, consulta y validación de ciudades.

**Pasos:**
1. **Listar Ciudades Iniciales** - Verifica que el servicio responde correctamente
2. **Crear Nueva Ciudad** - Crea una ciudad con timestamp único
3. **Extraer ID** - Script Groovy que extrae el ID de la ciudad creada
4. **Esperar 1 segundo** - Delay para asegurar la persistencia
5. **Verificar Ciudad Existe** - Confirma que la ciudad aparece en el listado

**Assertions:**
- HTTP Status 200
- `Success = true`
- Mensaje contiene "creada exitosamente"
- Respuesta contiene "Ciudad Test"

**Ejecutar:**
```bash
# Desde línea de comandos:
testrunner.bat -s"CRUD Ciudades - Flujo Completo" AdminService-soapui-project.xml

# O en SOAPUI:
Right click en TestCase → Run
```

---

### Test Suite 2: Validación de Datos Inválidos

**Objetivo:** Verificar que el servicio rechaza correctamente datos inválidos.

**Casos de prueba:**

#### Test 1: Centro Médico con Email Inválido
**Input:** `email-invalido` (sin @)
**Expected:**
- `Success = false`
- `ErrorCode = INVALID_EMAIL`

#### Test 2: Médico con Cédula Inválida
**Input:** Cédula de 3 dígitos
**Expected:**
- `Success = false`
- `ErrorCode = INVALID_CEDULA`

#### Test 3: Campo Requerido Faltante
**Input:** Nombre vacío
**Expected:**
- `Success = false`
- `ErrorCode = INVALID_DATA`

---

### Test Suite 3: CRUD Centro Médico - Flujo Completo

**Objetivo:** Validar operaciones CRUD sobre centros médicos.

**Pasos:**
1. Crear centro médico con datos válidos
2. Listar centros médicos y verificar que aparece el nuevo

**Assertions:**
- HTTP 200
- Success = true
- Respuesta contiene nombre del centro creado

---

## ✅ Assertions y Validaciones

### 1. Valid HTTP Status Codes
```xml
<con:assertion type="Valid HTTP Status Codes">
    <con:configuration>
        <codes>200</codes>
    </con:configuration>
</con:assertion>
```

### 2. XPath Match
```xml
<con:assertion type="XPath Match">
    <con:configuration>
        <path>//Success</path>
        <content>true</content>
        <allowWildcards>false</allowWildcards>
    </con:configuration>
</con:assertion>
```

### 3. Contains
```xml
<con:assertion type="Contains">
    <con:configuration>
        <token>creado exitosamente</token>
        <ignoreCase>true</ignoreCase>
    </con:configuration>
</con:assertion>
```

### 4. Script Assertion (Groovy)
```groovy
// Validar que la respuesta contiene al menos un elemento
def response = context.expand('${Request 1#Response}')
def slurper = new XmlSlurper().parseText(response)
def data = slurper.'**'.find { it.name() == 'Data' }

assert data != null, "Data no puede ser nulo"
assert data.children().size() > 0, "Debe haber al menos un elemento"
```

---

## 🔧 Troubleshooting

### Problema 1: Error de Conexión

**Síntoma:**
```
Connection refused: connect
```

**Solución:**
1. Verificar que el servicio WCF está ejecutándose:
   ```bash
   # En navegador:
   http://localhost:8080/AdminService?wsdl
   ```

2. Verificar el endpoint en SOAPUI:
   - Right click en Request → Edit Endpoint
   - Confirmar: `http://localhost:8080/AdminService`

---

### Problema 2: Error 500 - Internal Server Error

**Síntoma:**
```xml
<faultstring>Error del servidor en la aplicación '/'.</faultstring>
```

**Solución:**
1. Verificar logs del servicio WCF en Visual Studio (Output window)
2. Verificar conexión a base de datos:
   ```bash
   docker ps  # Verificar que MariaDB está corriendo
   ```
3. Revisar Web.config → connectionStrings

---

### Problema 3: Datos no se persisten

**Síntoma:** Crear operación retorna Success=true pero los datos no aparecen en consultas posteriores.

**Solución:**
1. Verificar que Kafka está corriendo:
   ```bash
   docker ps | grep kafka
   ```

2. Verificar logs de Kafka:
   ```bash
   bash monitor-kafka.sh
   # Seleccionar opción 1: centros-medicos-nuevos
   ```

3. Verificar transacciones de base de datos (Web.config):
   ```xml
   <add key="DatabaseTimeout" value="30"/>
   ```

---

### Problema 4: Assertion Fails - XPath no encuentra elemento

**Síntoma:**
```
XPath Match assertion failed for path [//Success] : No match
```

**Solución:**
1. Agregar namespaces al XPath:
   ```xpath
   declare namespace s='http://schemas.xmlsoap.org/soap/envelope/';
   declare namespace a='http://schemas.datacontract.org/2004/07/WcfService1';
   //a:Success
   ```

2. O usar XPath genérico:
   ```xpath
   //*[local-name()='Success']
   ```

---

## 📊 Ejemplos de Scripts Groovy

### Extraer y Guardar ID de Respuesta
```groovy
// Extraer ID de la respuesta
def response = context.expand('${CrearCentroMedico#Response}')
def slurper = new XmlSlurper().parseText(response)
slurper.declareNamespace(
    s: 'http://schemas.xmlsoap.org/soap/envelope/',
    a: 'http://schemas.datacontract.org/2004/07/WcfService1'
)

def id = slurper.'**'.find { it.name() == 'Data' }.text()
testRunner.testCase.setPropertyValue("centroMedicoId", id)
log.info("ID guardado: " + id)
```

### Generar Timestamp Único
```groovy
// Generar timestamp para datos únicos
def timestamp = System.currentTimeMillis()
testRunner.testCase.setPropertyValue("timestamp", timestamp.toString())
log.info("Timestamp: " + timestamp)
```

### Validar Email en Respuesta
```groovy
def response = context.expand('${Response}')
def slurper = new XmlSlurper().parseText(response)
def email = slurper.'**'.find { it.name() == 'Email' }.text()

assert email.contains("@"), "Email debe contener @"
assert email.endsWith(".com") || email.endsWith(".ec"), "Email debe terminar en .com o .ec"
```

---

## 📈 Reportes

### Generar Reporte HTML (SOAPUI Pro)

1. Right click en TestSuite → Generate Report
2. Seleccionar formato: HTML
3. Incluir:
   - ☑ Assertions Results
   - ☑ Request/Response Messages
   - ☑ Test Step Results
   - ☑ Coverage

### Generar Reporte desde CLI

```bash
testrunner.bat -r -f"C:\Reports" AdminService-soapui-project.xml
```

---

## 🎯 Mejores Prácticas

### 1. Usar Propiedades para Datos Reutilizables
```groovy
// En TestCase Properties:
baseUrl = http://localhost:8080/AdminService
ciudadIdTest = 1

// En Request:
${#TestCase#baseUrl}
${#TestCase#ciudadIdTest}
```

### 2. Separar Datos de Prueba
```groovy
// Crear archivo external-data.json
// Leer con Groovy:
def jsonSlurper = new JsonSlurper()
def data = jsonSlurper.parseText(new File("external-data.json").text)
```

### 3. Cleanup después de Tests
```groovy
// Test Step "Cleanup"
def idCreado = testRunner.testCase.getPropertyValue("centroMedicoId")
if (idCreado != null) {
    // Ejecutar DELETE request
    log.info("Limpiando ID: " + idCreado)
}
```

---

## 📚 Recursos Adicionales

- [Documentación SOAPUI](https://www.soapui.org/docs/)
- [WCF SOAP Services](https://docs.microsoft.com/en-us/dotnet/framework/wcf/)
- [XPath Tutorial](https://www.w3schools.com/xml/xpath_intro.asp)
- [Groovy Documentation](http://groovy-lang.org/documentation.html)

---

## 🚀 Quick Start Guide

### Ejecutar pruebas en 5 minutos:

```bash
# 1. Iniciar servicios
docker-compose up -d
bash setup-replication.sh
bash init-database.sh

# 2. Iniciar WCF Service (Visual Studio)
# Presionar F5

# 3. Importar proyecto en SOAPUI
# File → Import Project → AdminService-soapui-project.xml

# 4. Ejecutar Test Suite
# Right click en "CRUD Ciudades - Flujo Completo" → Run

# 5. Verificar resultados
# Ver panel "Test Results" - Todo debe estar verde ✅
```

---

**Autor:** Sistema de Administración Hospitalaria  
**Versión:** 1.0.0  
**Fecha:** Diciembre 2025
