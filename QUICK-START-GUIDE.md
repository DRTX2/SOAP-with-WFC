# 🚀 Guía de Inicio Rápido - Sistema Hospitalario WCF

## ⚡ Inicio en 5 Minutos

### Prerequisitos
- ✅ Docker Desktop instalado y corriendo
- ✅ Visual Studio 2019/2022
- ✅ Git Bash (incluido en Git for Windows)

---

## 📝 Pasos Rápidos

### 1️⃣ Clonar y Acceder

```bash
# Clonar repositorio
git clone <repository-url>
cd WcfService1

# Verificar estructura
ls
# Deberías ver: docker-compose.yml, schema.sql, WcfService1/
```

### 2️⃣ Iniciar Todo con Un Script

```bash
# Crear script de inicio rápido
cat > quick-start.sh << 'EOF'
#!/bin/bash
set -e

echo "🚀 Sistema Hospitalario - Inicio Rápido"
echo "======================================"
echo ""

# Verificar Docker
if ! docker ps > /dev/null 2>&1; then
    echo "❌ Error: Docker no está corriendo"
    echo "   Inicia Docker Desktop y vuelve a ejecutar este script"
    exit 1
fi

# Levantar contenedores
echo "📦 Paso 1/3: Iniciando contenedores Docker..."
docker-compose up -d
echo "   ✅ Contenedores iniciados"
sleep 10

# Configurar replicación
echo ""
echo "🔄 Paso 2/3: Configurando replicación MariaDB..."
bash setup-replication.sh
echo "   ✅ Replicación configurada"

# Inicializar base de datos
echo ""
echo "💾 Paso 3/3: Inicializando base de datos..."
bash init-database.sh
echo "   ✅ Base de datos lista con 80 registros"

# Resumen final
echo ""
echo "================================================"
echo "✅ ¡Sistema listo para usar!"
echo "================================================"
echo ""
echo "📍 SIGUIENTE PASO:"
echo "   1. Abre Visual Studio 2022"
echo "   2. File → Open → Project/Solution"
echo "   3. Selecciona: WcfService1/WcfService1.sln"
echo "   4. Presiona F5"
echo ""
echo "🌐 URLs IMPORTANTES:"
echo "   • Servicio: http://localhost:8080/AdminService"
echo "   • WSDL: http://localhost:8080/AdminService?wsdl"
echo "   • MariaDB Master: localhost:3306"
echo "   • Kafka: localhost:9092"
echo ""
echo "🧪 PRUEBAS:"
echo "   • SOAPUI: Importar AdminService-soapui-project.xml"
echo "   • Kafka Monitor: bash monitor-kafka.sh"
echo ""
EOF

chmod +x quick-start.sh
./quick-start.sh
```

### 3️⃣ Abrir y Ejecutar en Visual Studio

```powershell
# 1. Abrir Visual Studio
# 2. File → Open → Project/Solution
# 3. Navegar a: WcfService1/WcfService1.sln
# 4. Presionar F5 (o click en botón Start)
```

### 4️⃣ Verificar que Funciona

```bash
# Abrir navegador en:
http://localhost:8080/AdminService?wsdl

# Deberías ver el WSDL XML del servicio
```

---

## ✅ Verificación del Sistema

### Verificar Docker Containers

```bash
docker ps

# Deberías ver 5 contenedores ACTIVOS:
# CONTAINER ID   IMAGE              STATUS         PORTS                    NAMES
# xxxxxxxxxxxx   mariadb:10.6       Up 2 minutes   0.0.0.0:3306->3306/tcp  mariadb-quito-master
# xxxxxxxxxxxx   mariadb:10.6       Up 2 minutes   0.0.0.0:3307->3306/tcp  mariadb-guayaquil-slave
# xxxxxxxxxxxx   mariadb:10.6       Up 2 minutes   0.0.0.0:3308->3306/tcp  mariadb-cuenca-slave
# xxxxxxxxxxxx   confluentinc/...   Up 2 minutes   0.0.0.0:9092->9092/tcp  kafka
# xxxxxxxxxxxx   confluentinc/...   Up 2 minutes   2181/tcp                zookeeper
```

### Verificar Replicación MariaDB

```bash
# Verificar estado de SLAVE 1 (Guayaquil)
docker exec mariadb-guayaquil-slave mysql -u root -prootpassword \
  -e "SHOW SLAVE STATUS\G" | grep Running

# Deberías ver:
# Slave_IO_Running: Yes
# Slave_SQL_Running: Yes

# Verificar estado de SLAVE 2 (Cuenca)
docker exec mariadb-cuenca-slave mysql -u root -prootpassword \
  -e "SHOW SLAVE STATUS\G" | grep Running

# Deberías ver:
# Slave_IO_Running: Yes
# Slave_SQL_Running: Yes
```

### Verificar Base de Datos

```bash
# Conectar a master
docker exec -it mariadb-quito-master mysql -u hospital_admin -padmin123 hospital_db

# Ejecutar dentro de MySQL:
SHOW TABLES;
# Deberías ver 8 tablas

SELECT COUNT(*) FROM ciudad;
# +----------+
# | COUNT(*) |
# +----------+
# |       10 |
# +----------+

SELECT COUNT(*) FROM centro_medico;
# +----------+
# | COUNT(*) |
# +----------+
# |       10 |
# +----------+

exit;
```

### Verificar Kafka

```bash
# Listar topics
docker exec -it kafka kafka-topics.sh \
  --list --bootstrap-server localhost:9092

# Deberías ver al menos estos topics (se crean al enviar primer mensaje):
# centros-medicos-nuevos
# medicos-registrados
# consultas-creadas
# empleados-eventos
```

### Verificar Servicio WCF

```bash
# Opción 1: Con curl
curl http://localhost:8080/AdminService?wsdl

# Opción 2: Con navegador
# Abrir: http://localhost:8080/AdminService?wsdl
# Deberías ver XML del WSDL
```

---

## 🧪 Primera Prueba

### Prueba Rápida con curl

```bash
# Crear ciudad
curl -X POST http://localhost:8080/AdminService \
  -H "Content-Type: text/xml; charset=utf-8" \
  -H "SOAPAction: http://tempuri.org/IAdminService/CrearCiudad" \
  -d @- << 'EOF'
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
EOF
```

### Monitorear Kafka

```bash
# Terminal 1: Iniciar monitor
bash monitor-kafka.sh
# Seleccionar opción 1: centros-medicos-nuevos

# Terminal 2: Crear centro médico desde SOAPUI o cliente
# Verás el mensaje aparecer en tiempo real en Terminal 1
```

---

## 🐛 Troubleshooting Rápido

### Problema: Docker no inicia

```bash
# Verificar Docker Desktop está corriendo
docker --version

# Si no responde:
# Windows: Buscar "Docker Desktop" en menú inicio y ejecutar
# Esperar a que aparezca el icono en la bandeja del sistema
```

### Problema: Puerto ocupado

```bash
# Verificar qué está usando el puerto 8080
netstat -ano | findstr :8080

# Si está ocupado, matar el proceso:
# Windows: taskkill /PID <PID> /F

# O cambiar puerto en Web.config:
# <add baseAddress="http://localhost:8081/"/>
```

### Problema: Contenedores no inician

```bash
# Ver logs de error
docker-compose logs

# Reiniciar Docker Desktop
# Windows: Right-click en icono → Restart

# Eliminar todo y empezar de nuevo
docker-compose down -v
docker-compose up -d
bash setup-replication.sh
bash init-database.sh
```

### Problema: Replicación no funciona

```bash
# Verificar estado detallado
docker exec mariadb-guayaquil-slave mysql -u root -prootpassword \
  -e "SHOW SLAVE STATUS\G"

# Si Slave_IO_Running o Slave_SQL_Running = No:
bash setup-replication.sh
```

### Problema: Visual Studio no encuentra NuGet packages

```powershell
# En Package Manager Console de Visual Studio:
Update-Package -reinstall

# O manualmente:
# Tools → NuGet Package Manager → Manage NuGet Packages for Solution
# Tab "Updates" → Select All → Update
```

---

## 📊 Dashboard de Comandos Útiles

### Docker

```bash
# Ver logs en tiempo real
docker logs -f mariadb-quito-master

# Ver todos los logs
docker-compose logs

# Reiniciar un servicio
docker-compose restart kafka

# Reiniciar todo
docker-compose restart

# Detener todo
docker-compose down

# Detener y eliminar volúmenes (CUIDADO: borra datos)
docker-compose down -v

# Ver uso de recursos
docker stats
```

### MariaDB

```bash
# Conectar a master
docker exec -it mariadb-quito-master mysql -u hospital_admin -padmin123 hospital_db

# Conectar a slave
docker exec -it mariadb-guayaquil-slave mysql -u hospital_admin -padmin123 hospital_db

# Ejecutar query directo
docker exec mariadb-quito-master mysql -u hospital_admin -padmin123 hospital_db \
  -e "SELECT * FROM ciudad"

# Backup de base de datos
docker exec mariadb-quito-master mysqldump -u hospital_admin -padmin123 hospital_db \
  > backup_$(date +%Y%m%d).sql

# Restaurar backup
docker exec -i mariadb-quito-master mysql -u hospital_admin -padmin123 hospital_db \
  < backup_20251205.sql
```

### Kafka

```bash
# Listar topics
docker exec kafka kafka-topics.sh --list --bootstrap-server localhost:9092

# Crear topic
docker exec kafka kafka-topics.sh --create \
  --topic test-topic \
  --bootstrap-server localhost:9092 \
  --partitions 1 \
  --replication-factor 1

# Consumir mensajes (últimos)
docker exec kafka kafka-console-consumer.sh \
  --bootstrap-server localhost:9092 \
  --topic centros-medicos-nuevos \
  --from-beginning

# Producir mensaje de prueba
docker exec -it kafka kafka-console-producer.sh \
  --broker-list localhost:9092 \
  --topic test-topic
# Escribir mensaje y presionar Enter

# Ver información de topic
docker exec kafka kafka-topics.sh --describe \
  --topic centros-medicos-nuevos \
  --bootstrap-server localhost:9092
```

---

## 🎯 Próximos Pasos

### 1. Explorar el Servicio

```bash
# Abrir WSDL en navegador
http://localhost:8080/AdminService?wsdl

# Descargar SOAPUI
https://www.soapui.org/downloads/soapui/

# Importar proyecto de pruebas
# File → Import Project → AdminService-soapui-project.xml
```

### 2. Revisar Documentación

- `SOAP-EXAMPLES.md` - Ejemplos de requests/responses
- `SOAPUI-TESTING-GUIDE.md` - Guía completa de pruebas
- `KAFKA-PRODUCER-GUIDE.md` - Documentación de Kafka
- `DATABASE.md` - Diseño de base de datos

### 3. Modificar el Código

```bash
# Agregar nueva operación:
# 1. Editar IAdminService.cs (agregar método al contrato)
# 2. Editar AdminService.cs (implementar método)
# 3. Recompilar (F6 en Visual Studio)
# 4. Probar con SOAPUI
```

### 4. Monitorear el Sistema

```bash
# Terminal 1: Logs de Docker
docker-compose logs -f

# Terminal 2: Monitor de Kafka
bash monitor-kafka.sh

# Terminal 3: MySQL client
docker exec -it mariadb-quito-master mysql -u hospital_admin -padmin123 hospital_db

# Navegador: WSDL
http://localhost:8080/AdminService?wsdl
```

---

## 📈 Escenarios de Prueba

### Escenario 1: CRUD Completo de Ciudad

```bash
# 1. Listar ciudades iniciales
# 2. Crear nueva ciudad
# 3. Verificar que aparece en la lista
# 4. Actualizar nombre
# 5. Verificar cambio
# 6. Eliminar ciudad
# 7. Verificar que ya no aparece

# Ver SOAPUI-TESTING-GUIDE.md para requests XML
```

### Escenario 2: Verificar Replicación

```bash
# 1. Insertar registro en MASTER
docker exec mariadb-quito-master mysql -u hospital_admin -padmin123 hospital_db \
  -e "INSERT INTO ciudad (nombre) VALUES ('TestCity')"

# 2. Verificar en SLAVE 1
docker exec mariadb-guayaquil-slave mysql -u hospital_admin -padmin123 hospital_db \
  -e "SELECT * FROM ciudad WHERE nombre='TestCity'"

# 3. Verificar en SLAVE 2
docker exec mariadb-cuenca-slave mysql -u hospital_admin -padmin123 hospital_db \
  -e "SELECT * FROM ciudad WHERE nombre='TestCity'"

# Deberías ver el registro en los 3 nodos
```

### Escenario 3: Verificar Kafka

```bash
# Terminal 1: Consumidor Kafka
bash monitor-kafka.sh
# Seleccionar: 1 (centros-medicos-nuevos)

# Terminal 2 o SOAPUI: Crear centro médico
# El mensaje debe aparecer en Terminal 1 inmediatamente
```

---

## ⏰ Tiempos Estimados

| Actividad | Tiempo |
|-----------|--------|
| Instalación inicial | 5-10 min |
| Configuración Docker | 2-3 min |
| Primera ejecución | 1 min |
| Prueba básica SOAPUI | 5 min |
| Exploración completa | 30 min |

---

## 🆘 Ayuda Rápida

```bash
# Sistema no funciona
docker-compose down -v && docker-compose up -d && bash setup-replication.sh && bash init-database.sh

# Ver todos los logs
docker-compose logs

# Reiniciar Visual Studio
# Cerrar VS → Abrir VS → F5

# Verificar TODO está corriendo
docker ps  # 5 contenedores
http://localhost:8080/AdminService?wsdl  # WSDL aparece
```

---

**¡Listo! Tu sistema hospitalario está funcionando** 🎉

Para más información, consulta [README.md](README.md)
