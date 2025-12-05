#!/bin/bash

# ============================================
# Script para monitorear topics de Kafka
# del sistema hospitalario
# ============================================

echo "==================================="
echo "Monitor de Topics Kafka"
echo "Sistema Hospitalario Distribuido"
echo "==================================="
echo ""

# Colores para output
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
BLUE='\033[0;34m'
NC='\033[0m' # No Color

# Verificar que Kafka esté corriendo
if ! docker ps | grep -q kafka; then
    echo "❌ Error: Kafka no está corriendo"
    echo "Ejecuta: docker-compose up -d"
    exit 1
fi

echo "✓ Kafka está corriendo"
echo ""

# Función para mostrar menú
mostrar_menu() {
    echo "Selecciona el topic a monitorear:"
    echo ""
    echo -e "${GREEN}1)${NC} centros-medicos-nuevos"
    echo -e "${GREEN}2)${NC} medicos-registrados"
    echo -e "${GREEN}3)${NC} consultas-creadas"
    echo -e "${GREEN}4)${NC} empleados-eventos"
    echo -e "${GREEN}5)${NC} especialidades-eventos"
    echo -e "${GREEN}6)${NC} ciudades-eventos"
    echo -e "${YELLOW}7)${NC} Listar todos los topics"
    echo -e "${YELLOW}8)${NC} Crear topics si no existen"
    echo -e "${BLUE}9)${NC} Monitorear todos los topics (multiplex)"
    echo -e "${BLUE}0)${NC} Salir"
    echo ""
    read -p "Opción: " opcion
}

# Función para crear topics
crear_topics() {
    echo ""
    echo "Creando topics..."
    
    topics=(
        "centros-medicos-nuevos"
        "medicos-registrados"
        "consultas-creadas"
        "empleados-eventos"
        "especialidades-eventos"
        "ciudades-eventos"
        "hospital-ciudad-events"
        "hospital-centromedico-events"
        "hospital-especialidad-events"
        "hospital-medico-events"
        "hospital-empleado-events"
    )
    
    for topic in "${topics[@]}"; do
        echo "  Creando topic: $topic"
        docker exec kafka kafka-topics --create \
            --bootstrap-server localhost:9092 \
            --topic "$topic" \
            --partitions 3 \
            --replication-factor 1 \
            --if-not-exists 2>/dev/null
    done
    
    echo ""
    echo "✓ Topics creados/verificados"
    echo ""
}

# Función para listar topics
listar_topics() {
    echo ""
    echo "Topics disponibles en Kafka:"
    echo ""
    docker exec kafka kafka-topics --list --bootstrap-server localhost:9092
    echo ""
}

# Función para consumir un topic
consumir_topic() {
    local topic=$1
    echo ""
    echo -e "${GREEN}==================================="
    echo "Monitoreando: $topic"
    echo "===================================${NC}"
    echo ""
    echo "Presiona Ctrl+C para detener"
    echo ""
    
    docker exec -it kafka kafka-console-consumer \
        --bootstrap-server localhost:9092 \
        --topic "$topic" \
        --from-beginning \
        --property print.timestamp=true \
        --property print.key=true \
        --property print.value=true \
        --property key.separator=" => " \
        2>/dev/null
}

# Función para monitorear todos los topics
monitorear_todos() {
    echo ""
    echo -e "${BLUE}==================================="
    echo "Monitoreando todos los topics"
    echo "===================================${NC}"
    echo ""
    echo "Presiona Ctrl+C para detener"
    echo ""
    
    # Usar kafkacat si está disponible, sino usar kafka-console-consumer
    if command -v kafkacat &> /dev/null; then
        kafkacat -b localhost:9092 -t "centros-medicos-nuevos,medicos-registrados,consultas-creadas,empleados-eventos,especialidades-eventos,ciudades-eventos" -C -o beginning
    else
        # Ejecutar múltiples consumidores en paralelo
        docker exec kafka kafka-console-consumer \
            --bootstrap-server localhost:9092 \
            --whitelist "centros-medicos-nuevos|medicos-registrados|consultas-creadas|empleados-eventos|especialidades-eventos|ciudades-eventos" \
            --from-beginning \
            --property print.timestamp=true \
            --property print.key=true \
            2>/dev/null
    fi
}

# Loop principal
while true; do
    mostrar_menu
    
    case $opcion in
        1)
            consumir_topic "centros-medicos-nuevos"
            ;;
        2)
            consumir_topic "medicos-registrados"
            ;;
        3)
            consumir_topic "consultas-creadas"
            ;;
        4)
            consumir_topic "empleados-eventos"
            ;;
        5)
            consumir_topic "especialidades-eventos"
            ;;
        6)
            consumir_topic "ciudades-eventos"
            ;;
        7)
            listar_topics
            read -p "Presiona Enter para continuar..."
            ;;
        8)
            crear_topics
            read -p "Presiona Enter para continuar..."
            ;;
        9)
            monitorear_todos
            ;;
        0)
            echo ""
            echo "Saliendo..."
            exit 0
            ;;
        *)
            echo ""
            echo "❌ Opción inválida"
            sleep 2
            ;;
    esac
    
    echo ""
done
