#!/bin/bash

# ============================================
# Script para inicializar la base de datos
# en el contenedor Docker de MariaDB (MASTER)
# ============================================

echo "==================================="
echo "Inicializando Base de Datos"
echo "==================================="

# Esperar a que MariaDB esté listo
echo "Esperando que MariaDB esté disponible..."
sleep 10

# Ejecutar el script SQL en el contenedor MASTER (Quito)
echo "Ejecutando schema.sql en quito-db (MASTER)..."
docker exec -i quito-db mysql -uroot -proot123 hospital_db < schema.sql

if [ $? -eq 0 ]; then
    echo "✓ Base de datos inicializada correctamente en MASTER (Quito)"
    
    # Esperar un momento para que la replicación sincronice
    echo "Esperando sincronización de replicación..."
    sleep 5
    
    # Verificar que los datos se replicaron a Guayaquil
    echo ""
    echo "Verificando replicación en guayaquil-db..."
    docker exec guayaquil-db mysql -uroot -proot123 hospital_db -e "SELECT COUNT(*) as total_ciudades FROM ciudad;"
    
    # Verificar que los datos se replicaron a Cuenca
    echo ""
    echo "Verificando replicación en cuenca-db..."
    docker exec cuenca-db mysql -uroot -proot123 hospital_db -e "SELECT COUNT(*) as total_ciudades FROM ciudad;"
    
    echo ""
    echo "==================================="
    echo "✓ Proceso completado exitosamente"
    echo "==================================="
    echo ""
    echo "Puedes conectarte a las bases de datos:"
    echo "  MASTER (Quito):     localhost:3309"
    echo "  SLAVE (Guayaquil):  localhost:3307"
    echo "  SLAVE (Cuenca):     localhost:3308"
    echo ""
    echo "Usuario: hospital_user"
    echo "Password: hospital_pass"
    echo "Database: hospital_db"
    
else
    echo "✗ Error al inicializar la base de datos"
    exit 1
fi
