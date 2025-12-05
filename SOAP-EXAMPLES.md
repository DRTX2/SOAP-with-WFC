# Ejemplos de Requests/Responses SOAP - AdminService

## 📋 Tabla de Contenidos

1. [Casos de Éxito](#casos-de-éxito)
2. [Casos de Error](#casos-de-error)
3. [Escenarios de Validación](#escenarios-de-validación)
4. [Pruebas de Integración](#pruebas-de-integración)

---

## ✅ CASOS DE ÉXITO

### Escenario 1: Crear Ciudad → Crear Centro Médico → Crear Médico

#### Paso 1: Crear Ciudad
```xml
<!-- REQUEST -->
<soapenv:Envelope xmlns:soapenv="http://schemas.xmlsoap.org/soap/envelope/" 
                  xmlns:tem="http://tempuri.org/" 
                  xmlns:wcf="http://schemas.datacontract.org/2004/07/WcfService1">
   <soapenv:Header/>
   <soapenv:Body>
      <tem:CrearCiudad>
         <tem:ciudad>
            <wcf:Id>0</wcf:Id>
            <wcf:Nombre>Manta</wcf:Nombre>
         </tem:ciudad>
      </tem:CrearCiudad>
   </soapenv:Body>
</soapenv:Envelope>

<!-- RESPONSE -->
<s:Envelope xmlns:s="http://schemas.xmlsoap.org/soap/envelope/">
   <s:Body>
      <CrearCiudadResponse xmlns="http://tempuri.org/">
         <CrearCiudadResult xmlns:a="http://schemas.datacontract.org/2004/07/WcfService1" 
                           xmlns:i="http://www.w3.org/2001/XMLSchema-instance">
            <a:Success>true</a:Success>
            <a:Message>Ciudad creada exitosamente</a:Message>
            <a:ErrorCode i:nil="true"/>
            <a:Data>4</a:Data>  <!-- ID de la nueva ciudad -->
         </CrearCiudadResult>
      </CrearCiudadResponse>
   </s:Body>
</s:Envelope>
```

#### Paso 2: Crear Centro Médico en Manta
```xml
<!-- REQUEST -->
<soapenv:Envelope xmlns:soapenv="http://schemas.xmlsoap.org/soap/envelope/" 
                  xmlns:tem="http://tempuri.org/" 
                  xmlns:wcf="http://schemas.datacontract.org/2004/07/WcfService1">
   <soapenv:Header/>
   <soapenv:Body>
      <tem:CrearCentroMedico>
         <tem:centroMedico>
            <wcf:Id>0</wcf:Id>
            <wcf:Nombre>Hospital General Manta</wcf:Nombre>
            <wcf:Direccion>Av. 4 de Noviembre y Calle 13</wcf:Direccion>
            <wcf:CiudadId>4</wcf:CiudadId>  <!-- ID de Manta -->
            <wcf:Telefono>05-2626969</wcf:Telefono>
            <wcf:Email>info@hospitalmanta.gob.ec</wcf:Email>
         </tem:centroMedico>
      </tem:CrearCentroMedico>
   </soapenv:Body>
</soapenv:Envelope>

<!-- RESPONSE -->
<s:Envelope xmlns:s="http://schemas.xmlsoap.org/soap/envelope/">
   <s:Body>
      <CrearCentroMedicoResponse xmlns="http://tempuri.org/">
         <CrearCentroMedicoResult xmlns:a="http://schemas.datacontract.org/2004/07/WcfService1">
            <a:Success>true</a:Success>
            <a:Message>Centro médico creado exitosamente</a:Message>
            <a:Data>11</a:Data>  <!-- ID del nuevo centro -->
         </CrearCentroMedicoResult>
      </CrearCentroMedicoResponse>
   </s:Body>
</s:Envelope>
```

#### Paso 3: Crear Especialidad
```xml
<!-- REQUEST -->
<soapenv:Envelope xmlns:soapenv="http://schemas.xmlsoap.org/soap/envelope/" 
                  xmlns:tem="http://tempuri.org/" 
                  xmlns:wcf="http://schemas.datacontract.org/2004/07/WcfService1">
   <soapenv:Header/>
   <soapenv:Body>
      <tem:CrearEspecialidad>
         <tem:especialidad>
            <wcf:Id>0</wcf:Id>
            <wcf:Nombre>Neumología</wcf:Nombre>
            <wcf:Descripcion>Especialidad médica que se ocupa del estudio del aparato respiratorio</wcf:Descripcion>
         </tem:especialidad>
      </tem:CrearEspecialidad>
   </soapenv:Body>
</soapenv:Envelope>

<!-- RESPONSE -->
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

#### Paso 4: Crear Médico
```xml
<!-- REQUEST -->
<soapenv:Envelope xmlns:soapenv="http://schemas.xmlsoap.org/soap/envelope/" 
                  xmlns:tem="http://tempuri.org/" 
                  xmlns:wcf="http://schemas.datacontract.org/2004/07/WcfService1">
   <soapenv:Header/>
   <soapenv:Body>
      <tem:CrearMedico>
         <tem:medico>
            <wcf:Id>0</wcf:Id>
            <wcf:Nombre>Patricia</wcf:Nombre>
            <wcf:Apellido>Mendoza Salazar</wcf:Apellido>
            <wcf:Correo>patricia.mendoza@hospitalmanta.gob.ec</wcf:Correo>
            <wcf:Telefono>0992345678</wcf:Telefono>
            <wcf:Cedula>1312345678</wcf:Cedula>
            <wcf:IdEspecialidad>11</wcf:IdEspecialidad>  <!-- Neumología -->
            <wcf:IdCentroMedico>11</wcf:IdCentroMedico>  <!-- Hospital Manta -->
            <wcf:Rol>especialista</wcf:Rol>
            <wcf:Activo>true</wcf:Activo>
         </tem:medico>
      </tem:CrearMedico>
   </soapenv:Body>
</soapenv:Envelope>

<!-- RESPONSE -->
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

---

## ❌ CASOS DE ERROR

### Error 1: Email Inválido
```xml
<!-- REQUEST con email sin @ -->
<soapenv:Envelope xmlns:soapenv="http://schemas.xmlsoap.org/soap/envelope/" 
                  xmlns:tem="http://tempuri.org/" 
                  xmlns:wcf="http://schemas.datacontract.org/2004/07/WcfService1">
   <soapenv:Header/>
   <soapenv:Body>
      <tem:CrearCentroMedico>
         <tem:centroMedico>
            <wcf:Nombre>Hospital Test</wcf:Nombre>
            <wcf:Direccion>Calle Test 123</wcf:Direccion>
            <wcf:CiudadId>1</wcf:CiudadId>
            <wcf:Email>email-sin-arroba</wcf:Email>
         </tem:centroMedico>
      </tem:CrearCentroMedico>
   </soapenv:Body>
</soapenv:Envelope>

<!-- RESPONSE ERROR -->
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

### Error 2: Cédula Inválida (longitud incorrecta)
```xml
<!-- REQUEST con cédula de 5 dígitos -->
<soapenv:Envelope xmlns:soapenv="http://schemas.xmlsoap.org/soap/envelope/" 
                  xmlns:tem="http://tempuri.org/" 
                  xmlns:wcf="http://schemas.datacontract.org/2004/07/WcfService1">
   <soapenv:Header/>
   <soapenv:Body>
      <tem:CrearMedico>
         <tem:medico>
            <wcf:Nombre>Juan</wcf:Nombre>
            <wcf:Apellido>Pérez</wcf:Apellido>
            <wcf:Correo>juan.perez@test.com</wcf:Correo>
            <wcf:Cedula>12345</wcf:Cedula>  <!-- INVÁLIDA -->
            <wcf:IdEspecialidad>1</wcf:IdEspecialidad>
            <wcf:IdCentroMedico>1</wcf:IdCentroMedico>
            <wcf:Rol>medico_general</wcf:Rol>
            <wcf:Activo>true</wcf:Activo>
         </tem:medico>
      </tem:CrearMedico>
   </soapenv:Body>
</soapenv:Envelope>

<!-- RESPONSE ERROR -->
<s:Envelope xmlns:s="http://schemas.xmlsoap.org/soap/envelope/">
   <s:Body>
      <CrearMedicoResponse xmlns="http://tempuri.org/">
         <CrearMedicoResult xmlns:a="http://schemas.datacontract.org/2004/07/WcfService1">
            <a:Success>false</a:Success>
            <a:Message>La cédula debe tener exactamente 10 dígitos</a:Message>
            <a:ErrorCode>INVALID_CEDULA</a:ErrorCode>
            <a:Data>0</a:Data>
         </CrearMedicoResult>
      </CrearMedicoResponse>
   </s:Body>
</s:Envelope>
```

### Error 3: Cédula Duplicada
```xml
<!-- REQUEST con cédula que ya existe -->
<soapenv:Envelope xmlns:soapenv="http://schemas.xmlsoap.org/soap/envelope/" 
                  xmlns:tem="http://tempuri.org/" 
                  xmlns:wcf="http://schemas.datacontract.org/2004/07/WcfService1">
   <soapenv:Header/>
   <soapenv:Body>
      <tem:CrearMedico>
         <tem:medico>
            <wcf:Nombre>Otro</wcf:Nombre>
            <wcf:Apellido>Doctor</wcf:Apellido>
            <wcf:Correo>otro@test.com</wcf:Correo>
            <wcf:Cedula>1712345678</wcf:Cedula>  <!-- Ya existe en BD -->
            <wcf:IdEspecialidad>1</wcf:IdEspecialidad>
            <wcf:IdCentroMedico>1</wcf:IdCentroMedico>
            <wcf:Rol>medico_general</wcf:Rol>
            <wcf:Activo>true</wcf:Activo>
         </tem:medico>
      </tem:CrearMedico>
   </soapenv:Body>
</soapenv:Envelope>

<!-- RESPONSE ERROR -->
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

### Error 4: Rol Inválido
```xml
<!-- REQUEST con rol que no existe en ENUM -->
<soapenv:Envelope xmlns:soapenv="http://schemas.xmlsoap.org/soap/envelope/" 
                  xmlns:tem="http://tempuri.org/" 
                  xmlns:wcf="http://schemas.datacontract.org/2004/07/WcfService1">
   <soapenv:Header/>
   <soapenv:Body>
      <tem:CrearEmpleado>
         <tem:empleado>
            <wcf:Nombre>María</wcf:Nombre>
            <wcf:Apellido>López</wcf:Apellido>
            <wcf:Correo>maria.lopez@test.com</wcf:Correo>
            <wcf:Cedula>1723456789</wcf:Cedula>
            <wcf:Cargo>Supervisora</wcf:Cargo>
            <wcf:IdCentroMedico>1</wcf:IdCentroMedico>
            <wcf:Rol>supervisor</wcf:Rol>  <!-- NO EXISTE -->
            <wcf:Activo>true</wcf:Activo>
         </tem:empleado>
      </tem:CrearEmpleado>
   </soapenv:Body>
</soapenv:Envelope>

<!-- RESPONSE ERROR -->
<s:Envelope xmlns:s="http://schemas.xmlsoap.org/soap/envelope/">
   <s:Body>
      <CrearEmpleadoResponse xmlns="http://tempuri.org/">
         <CrearEmpleadoResult xmlns:a="http://schemas.datacontract.org/2004/07/WcfService1">
            <a:Success>false</a:Success>
            <a:Message>Rol inválido. Valores permitidos: administrativo, enfermero, auxiliar, tecnico</a:Message>
            <a:ErrorCode>INVALID_ROLE</a:ErrorCode>
            <a:Data>0</a:Data>
         </CrearEmpleadoResult>
      </CrearEmpleadoResponse>
   </s:Body>
</s:Envelope>
```

### Error 5: Ciudad No Existe
```xml
<!-- REQUEST con CiudadId que no existe -->
<soapenv:Envelope xmlns:soapenv="http://schemas.xmlsoap.org/soap/envelope/" 
                  xmlns:tem="http://tempuri.org/" 
                  xmlns:wcf="http://schemas.datacontract.org/2004/07/WcfService1">
   <soapenv:Header/>
   <soapenv:Body>
      <tem:CrearCentroMedico>
         <tem:centroMedico>
            <wcf:Nombre>Hospital Test</wcf:Nombre>
            <wcf:Direccion>Calle Test 123</wcf:Direccion>
            <wcf:CiudadId>999</wcf:CiudadId>  <!-- No existe -->
            <wcf:Telefono>02-1234567</wcf:Telefono>
            <wcf:Email>test@hospital.com</wcf:Email>
         </tem:centroMedico>
      </tem:CrearCentroMedico>
   </soapenv:Body>
</soapenv:Envelope>

<!-- RESPONSE ERROR -->
<s:Envelope xmlns:s="http://schemas.xmlsoap.org/soap/envelope/">
   <s:Body>
      <CrearCentroMedicoResponse xmlns="http://tempuri.org/">
         <CrearCentroMedicoResult xmlns:a="http://schemas.datacontract.org/2004/07/WcfService1">
            <a:Success>false</a:Success>
            <a:Message>La ciudad especificada no existe</a:Message>
            <a:ErrorCode>FOREIGN_KEY_ERROR</a:ErrorCode>
            <a:Data>0</a:Data>
         </CrearCentroMedicoResult>
      </CrearCentroMedicoResponse>
   </s:Body>
</s:Envelope>
```

### Error 6: Eliminar Registro que No Existe
```xml
<!-- REQUEST eliminar con ID inexistente -->
<soapenv:Envelope xmlns:soapenv="http://schemas.xmlsoap.org/soap/envelope/" 
                  xmlns:tem="http://tempuri.org/">
   <soapenv:Header/>
   <soapenv:Body>
      <tem:EliminarCiudad>
         <tem:id>99999</tem:id>  <!-- No existe -->
      </tem:EliminarCiudad>
   </soapenv:Body>
</soapenv:Envelope>

<!-- RESPONSE ERROR -->
<s:Envelope xmlns:s="http://schemas.xmlsoap.org/soap/envelope/">
   <s:Body>
      <EliminarCiudadResponse xmlns="http://tempuri.org/">
         <EliminarCiudadResult xmlns:a="http://schemas.datacontract.org/2004/07/WcfService1">
            <a:Success>false</a:Success>
            <a:Message>Ciudad no encontrada</a:Message>
            <a:ErrorCode>NOT_FOUND</a:ErrorCode>
            <a:Data>false</a:Data>
         </EliminarCiudadResult>
      </EliminarCiudadResponse>
   </s:Body>
</s:Envelope>
```

---

## 🔍 ESCENARIOS DE VALIDACIÓN

### Validación 1: Campos Requeridos

#### Nombre de Ciudad Vacío
```xml
<!-- REQUEST -->
<tem:CrearCiudad>
   <tem:ciudad>
      <wcf:Id>0</wcf:Id>
      <wcf:Nombre></wcf:Nombre>  <!-- VACÍO -->
   </tem:ciudad>
</tem:CrearCiudad>

<!-- RESPONSE -->
<a:Success>false</a:Success>
<a:Message>El nombre de la ciudad es requerido</a:Message>
<a:ErrorCode>INVALID_DATA</a:ErrorCode>
```

#### Correo de Médico Vacío
```xml
<!-- REQUEST -->
<tem:CrearMedico>
   <tem:medico>
      <wcf:Nombre>Juan</wcf:Nombre>
      <wcf:Apellido>Pérez</wcf:Apellido>
      <wcf:Correo></wcf:Correo>  <!-- VACÍO -->
      <wcf:Cedula>1712345678</wcf:Cedula>
      <!-- ... -->
   </tem:medico>
</tem:CrearMedico>

<!-- RESPONSE -->
<a:Success>false</a:Success>
<a:Message>El correo es requerido</a:Message>
<a:ErrorCode>INVALID_DATA</a:ErrorCode>
```

---

### Validación 2: Actualizar Registros

#### Actualizar Centro Médico
```xml
<!-- REQUEST -->
<soapenv:Envelope xmlns:soapenv="http://schemas.xmlsoap.org/soap/envelope/" 
                  xmlns:tem="http://tempuri.org/" 
                  xmlns:wcf="http://schemas.datacontract.org/2004/07/WcfService1">
   <soapenv:Header/>
   <soapenv:Body>
      <tem:ActualizarCentroMedico>
         <tem:centroMedico>
            <wcf:Id>1</wcf:Id>
            <wcf:Nombre>Hospital Metropolitano - ACTUALIZADO</wcf:Nombre>
            <wcf:Direccion>Av. Mariana de Jesús Oe7-47 y Av. Occidental</wcf:Direccion>
            <wcf:CiudadId>1</wcf:CiudadId>
            <wcf:Telefono>02-399-8000</wcf:Telefono>
            <wcf:Email>contacto@hospitalmetropolitano.org</wcf:Email>
         </tem:centroMedico>
      </tem:ActualizarCentroMedico>
   </soapenv:Body>
</soapenv:Envelope>

<!-- RESPONSE EXITOSO -->
<s:Envelope xmlns:s="http://schemas.xmlsoap.org/soap/envelope/">
   <s:Body>
      <ActualizarCentroMedicoResponse xmlns="http://tempuri.org/">
         <ActualizarCentroMedicoResult xmlns:a="http://schemas.datacontract.org/2004/07/WcfService1">
            <a:Success>true</a:Success>
            <a:Message>Centro médico actualizado exitosamente</a:Message>
            <a:Data>true</a:Data>
         </ActualizarCentroMedicoResult>
      </ActualizarCentroMedicoResponse>
   </s:Body>
</s:Envelope>
```

#### Actualizar Médico - Cambiar de Centro
```xml
<!-- REQUEST -->
<soapenv:Envelope xmlns:soapenv="http://schemas.xmlsoap.org/soap/envelope/" 
                  xmlns:tem="http://tempuri.org/" 
                  xmlns:wcf="http://schemas.datacontract.org/2004/07/WcfService1">
   <soapenv:Header/>
   <soapenv:Body>
      <tem:ActualizarMedico>
         <tem:medico>
            <wcf:Id>1</wcf:Id>
            <wcf:Nombre>Carlos</wcf:Nombre>
            <wcf:Apellido>Pérez González</wcf:Apellido>
            <wcf:Correo>carlos.perez@hospitaldelsur.com</wcf:Correo>
            <wcf:Telefono>0998765432</wcf:Telefono>
            <wcf:Cedula>1712345678</wcf:Cedula>
            <wcf:IdEspecialidad>1</wcf:IdEspecialidad>
            <wcf:IdCentroMedico>2</wcf:IdCentroMedico>  <!-- Cambio de centro -->
            <wcf:Rol>jefe_servicio</wcf:Rol>  <!-- Cambio de rol -->
            <wcf:Activo>true</wcf:Activo>
         </tem:medico>
      </tem:ActualizarMedico>
   </soapenv:Body>
</soapenv:Envelope>

<!-- RESPONSE -->
<s:Envelope xmlns:s="http://schemas.xmlsoap.org/soap/envelope/">
   <s:Body>
      <ActualizarMedicoResponse xmlns="http://tempuri.org/">
         <ActualizarMedicoResult xmlns:a="http://schemas.datacontract.org/2004/07/WcfService1">
            <a:Success>true</a:Success>
            <a:Message>Médico actualizado exitosamente</a:Message>
            <a:Data>true</a:Data>
         </ActualizarMedicoResult>
      </ActualizarMedicoResponse>
   </s:Body>
</s:Envelope>
```

---

## 🔄 PRUEBAS DE INTEGRACIÓN

### Test Completo: Onboarding de Nuevo Hospital

#### Paso 1: Verificar Servicios Disponibles
```xml
<!-- GET WSDL -->
GET http://localhost:8080/AdminService?wsdl

<!-- Verificar que responde con WSDL XML -->
```

#### Paso 2: Crear Ciudad
```xml
<tem:CrearCiudad>
   <tem:ciudad>
      <wcf:Nombre>Loja</wcf:Nombre>
   </tem:ciudad>
</tem:CrearCiudad>

<!-- Guardar ID: ciudadId = 5 -->
```

#### Paso 3: Crear Centro Médico
```xml
<tem:CrearCentroMedico>
   <tem:centroMedico>
      <wcf:Nombre>Hospital General Isidro Ayora</wcf:Nombre>
      <wcf:Direccion>Av. Isidro Ayora s/n y Calle Juan José Peña</wcf:Direccion>
      <wcf:CiudadId>5</wcf:CiudadId>
      <wcf:Telefono>07-2570407</wcf:Telefono>
      <wcf:Email>info@hospitalisidroayora.gob.ec</wcf:Email>
   </tem:centroMedico>
</tem:CrearCentroMedico>

<!-- Guardar ID: centroMedicoId = 12 -->
```

#### Paso 4: Crear Especialidades
```xml
<!-- Especialidad 1 -->
<tem:CrearEspecialidad>
   <tem:especialidad>
      <wcf:Nombre>Medicina Interna</wcf:Nombre>
      <wcf:Descripcion>Especialidad médica dedicada a la atención integral del adulto</wcf:Descripcion>
   </tem:especialidad>
</tem:CrearEspecialidad>
<!-- ID: 12 -->

<!-- Especialidad 2 -->
<tem:CrearEspecialidad>
   <tem:especialidad>
      <wcf:Nombre>Ginecología</wcf:Nombre>
      <wcf:Descripcion>Especialidad que trata enfermedades del sistema reproductor femenino</wcf:Descripcion>
   </tem:especialidad>
</tem:CrearEspecialidad>
<!-- ID: 13 -->
```

#### Paso 5: Crear Personal Médico
```xml
<!-- Médico 1 -->
<tem:CrearMedico>
   <tem:medico>
      <wcf:Nombre>Roberto</wcf:Nombre>
      <wcf:Apellido>Alvarado Espinoza</wcf:Apellido>
      <wcf:Correo>roberto.alvarado@hospitalloja.gob.ec</wcf:Correo>
      <wcf:Telefono>0987654321</wcf:Telefono>
      <wcf:Cedula>1112345678</wcf:Cedula>
      <wcf:IdEspecialidad>12</wcf:IdEspecialidad>
      <wcf:IdCentroMedico>12</wcf:IdCentroMedico>
      <wcf:Rol>jefe_servicio</wcf:Rol>
      <wcf:Activo>true</wcf:Activo>
   </tem:medico>
</tem:CrearMedico>

<!-- Médico 2 -->
<tem:CrearMedico>
   <tem:medico>
      <wcf:Nombre>Sofía</wcf:Nombre>
      <wcf:Apellido>Jiménez Castro</wcf:Apellido>
      <wcf:Correo>sofia.jimenez@hospitalloja.gob.ec</wcf:Correo>
      <wcf:Telefono>0976543210</wcf:Telefono>
      <wcf:Cedula>1123456789</wcf:Cedula>
      <wcf:IdEspecialidad>13</wcf:IdEspecialidad>
      <wcf:IdCentroMedico>12</wcf:IdCentroMedico>
      <wcf:Rol>especialista</wcf:Rol>
      <wcf:Activo>true</wcf:Activo>
   </tem:medico>
</tem:CrearMedico>
```

#### Paso 6: Crear Personal Administrativo
```xml
<!-- Enfermera -->
<tem:CrearEmpleado>
   <tem:empleado>
      <wcf:Nombre>Laura</wcf:Nombre>
      <wcf:Apellido>Morocho Guzmán</wcf:Apellido>
      <wcf:Correo>laura.morocho@hospitalloja.gob.ec</wcf:Correo>
      <wcf:Telefono>0965432109</wcf:Telefono>
      <wcf:Cedula>1134567890</wcf:Cedula>
      <wcf:Cargo>Jefa de Enfermería</wcf:Cargo>
      <wcf:IdCentroMedico>12</wcf:IdCentroMedico>
      <wcf:Rol>enfermero</wcf:Rol>
      <wcf:Activo>true</wcf:Activo>
   </tem:empleado>
</tem:CrearEmpleado>

<!-- Administrativo -->
<tem:CrearEmpleado>
   <tem:empleado>
      <wcf:Nombre>Miguel</wcf:Nombre>
      <wcf:Apellido>Ramírez Vera</wcf:Apellido>
      <wcf:Correo>miguel.ramirez@hospitalloja.gob.ec</wcf:Correo>
      <wcf:Telefono>0954321098</wcf:Telefono>
      <wcf:Cedula>1145678901</wcf:Cedula>
      <wcf:Cargo>Coordinador Administrativo</wcf:Cargo>
      <wcf:IdCentroMedico>12</wcf:IdCentroMedico>
      <wcf:Rol>administrativo</wcf:Rol>
      <wcf:Activo>true</wcf:Activo>
   </tem:empleado>
</tem:CrearEmpleado>
```

#### Paso 7: Verificar Datos Completos
```xml
<!-- Listar todos los médicos del nuevo centro -->
<tem:ObtenerMedicos/>

<!-- Verificar en respuesta que existen los 2 médicos con IdCentroMedico = 12 -->

<!-- Listar todos los empleados -->
<tem:ObtenerEmpleados/>

<!-- Verificar en respuesta que existen los 2 empleados con IdCentroMedico = 12 -->
```

---

## 📊 Matriz de Casos de Prueba

| ID | Operación | Entidad | Escenario | Expected Result |
|----|-----------|---------|-----------|-----------------|
| TC001 | Crear | Ciudad | Nombre válido | Success = true, ID > 0 |
| TC002 | Crear | Ciudad | Nombre vacío | Success = false, ErrorCode = INVALID_DATA |
| TC003 | Obtener | Ciudad | Listar todas | Success = true, Data contiene lista |
| TC004 | Actualizar | Ciudad | ID válido | Success = true |
| TC005 | Actualizar | Ciudad | ID inexistente | Success = false, ErrorCode = NOT_FOUND |
| TC006 | Eliminar | Ciudad | ID válido | Success = true |
| TC007 | Eliminar | Ciudad | ID inexistente | Success = false, ErrorCode = NOT_FOUND |
| TC008 | Crear | Centro Médico | Datos válidos | Success = true, ID > 0 |
| TC009 | Crear | Centro Médico | Email inválido | Success = false, ErrorCode = INVALID_EMAIL |
| TC010 | Crear | Centro Médico | CiudadId inexistente | Success = false, ErrorCode = FOREIGN_KEY_ERROR |
| TC011 | Obtener | Centro Médico | Listar todos | Success = true, incluye NombreCiudad |
| TC012 | Actualizar | Centro Médico | Cambiar ciudad | Success = true |
| TC013 | Eliminar | Centro Médico | ID válido | Success = true |
| TC014 | Crear | Especialidad | Datos válidos | Success = true, ID > 0 |
| TC015 | Crear | Especialidad | Nombre vacío | Success = false, ErrorCode = INVALID_DATA |
| TC016 | Obtener | Especialidad | Listar todas | Success = true, Data contiene lista |
| TC017 | Crear | Médico | Datos válidos | Success = true, ID > 0 |
| TC018 | Crear | Médico | Cédula corta | Success = false, ErrorCode = INVALID_CEDULA |
| TC019 | Crear | Médico | Cédula duplicada | Success = false, ErrorCode = DUPLICATE_CEDULA |
| TC020 | Crear | Médico | Email duplicado | Success = false, ErrorCode = DUPLICATE_EMAIL |
| TC021 | Crear | Médico | Rol inválido | Success = false, ErrorCode = INVALID_ROLE |
| TC022 | Obtener | Médico | Listar todos | Success = true, incluye especialidad y centro |
| TC023 | Actualizar | Médico | Cambiar centro | Success = true |
| TC024 | Actualizar | Médico | Cambiar a especialidad inexistente | Success = false |
| TC025 | Eliminar | Médico | ID válido | Success = true |
| TC026 | Crear | Empleado | Datos válidos | Success = true, ID > 0 |
| TC027 | Crear | Empleado | Rol inválido | Success = false, ErrorCode = INVALID_ROLE |
| TC028 | Obtener | Empleado | Listar todos | Success = true, incluye nombre centro |
| TC029 | Actualizar | Empleado | Desactivar (Activo=false) | Success = true |
| TC030 | Eliminar | Empleado | ID válido | Success = true |

---

## 🎯 KPIs y Métricas de Prueba

### Métricas de Éxito
- ✅ **100% de operaciones CRUD** funcionando para todas las entidades
- ✅ **Todas las validaciones** retornan errores apropiados
- ✅ **Tiempo de respuesta** < 2 segundos por operación
- ✅ **Zero errores 500** (Internal Server Error)
- ✅ **Mensajes Kafka** enviados para todas las operaciones CREATE/UPDATE/DELETE

### Validaciones de Integridad
- ✅ Foreign keys válidas (Ciudad → Centro Médico → Médico)
- ✅ Unicidad de cédulas y correos
- ✅ Roles válidos según ENUM
- ✅ Formato de email válido
- ✅ Longitud de cédula = 10 dígitos

---

**Autor:** Sistema de Administración Hospitalaria  
**Versión:** 1.0.0  
**Última Actualización:** Diciembre 2025
