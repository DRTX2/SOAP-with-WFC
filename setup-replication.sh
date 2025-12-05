# Script para configurar la replicación MariaDB
# Ejecutar después de levantar los contenedores

echo "=== Configurando Replicación Master-Slave ==="

# Esperar a que los contenedores estén listos
echo "Esperando a que las bases de datos estén listas..."
sleep 10

# 1. Crear usuario de replicación en el MASTER (Quito)
echo "Creando usuario de replicación en MASTER (Quito)..."
docker exec quito-db mysql -uroot -proot123 -e "
CREATE USER IF NOT EXISTS 'repl_user'@'%' IDENTIFIED BY 'repl_pass';
GRANT REPLICATION SLAVE ON *.* TO 'repl_user'@'%';
FLUSH PRIVILEGES;
FLUSH TABLES WITH READ LOCK;
"

# 2. Obtener posición del binlog del MASTER
echo "Obteniendo posición del binlog del MASTER..."
MASTER_STATUS=$(docker exec quito-db mysql -uroot -proot123 -e "SHOW MASTER STATUS\G")
echo "$MASTER_STATUS"

# Extraer valores del binlog
MASTER_LOG_FILE=$(echo "$MASTER_STATUS" | grep "File:" | awk '{print $2}')
MASTER_LOG_POS=$(echo "$MASTER_STATUS" | grep "Position:" | awk '{print $2}')

echo "Usando: File=$MASTER_LOG_FILE, Position=$MASTER_LOG_POS"

# 3. Configurar SLAVE Guayaquil
echo "Configurando SLAVE (Guayaquil)..."
docker exec guayaquil-db mysql -uroot -proot123 -e "
STOP SLAVE;
CHANGE MASTER TO
  MASTER_HOST='quito-db',
  MASTER_USER='repl_user',
  MASTER_PASSWORD='repl_pass',
  MASTER_LOG_FILE='$MASTER_LOG_FILE',
  MASTER_LOG_POS=$MASTER_LOG_POS;
START SLAVE;
"

# 4. Configurar SLAVE Cuenca
echo "Configurando SLAVE (Cuenca)..."
docker exec cuenca-db mysql -uroot -proot123 -e "
STOP SLAVE;
CHANGE MASTER TO
  MASTER_HOST='quito-db',
  MASTER_USER='repl_user',
  MASTER_PASSWORD='repl_pass',
  MASTER_LOG_FILE='$MASTER_LOG_FILE',
  MASTER_LOG_POS=$MASTER_LOG_POS;
START SLAVE;
"

# 5. Desbloquear tablas del MASTER
echo "Desbloqueando tablas del MASTER..."
docker exec quito-db mysql -uroot -proot123 -e "UNLOCK TABLES;"

# 6. Verificar estado de replicación
echo "=== Verificando estado de replicación ==="
echo "Estado SLAVE Guayaquil:"
docker exec guayaquil-db mysql -uroot -proot123 -e "SHOW SLAVE STATUS\G" | grep -E "Slave_IO_Running|Slave_SQL_Running"

echo "Estado SLAVE Cuenca:"
docker exec cuenca-db mysql -uroot -proot123 -e "SHOW SLAVE STATUS\G" | grep -E "Slave_IO_Running|Slave_SQL_Running"

echo "=== Configuración completada ==="
echo "Ambos SLAVES deben mostrar:"
echo "  Slave_IO_Running: Yes"
echo "  Slave_SQL_Running: Yes"
