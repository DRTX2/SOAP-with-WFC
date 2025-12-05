# ============================================
# DIAGRAMA DE ENTIDAD-RELACIÓN (ER)
# Sistema Hospitalario Distribuido
# ============================================

## Estructura de Tablas

### 1. ciudad
```
├─ id (PK, AUTO_INCREMENT)
├─ nombre (UNIQUE)
├─ created_at
└─ updated_at
```

### 2. centro_medico
```
├─ id (PK, AUTO_INCREMENT)
├─ nombre
├─ direccion
├─ ciudad_id (FK → ciudad.id)
├─ telefono
├─ email
├─ created_at
└─ updated_at
```

### 3. especialidad
```
├─ id (PK, AUTO_INCREMENT)
├─ nombre (UNIQUE)
├─ descripcion
├─ created_at
└─ updated_at
```

### 4. medico
```
├─ id (PK, AUTO_INCREMENT)
├─ nombre
├─ apellido
├─ correo (UNIQUE)
├─ telefono
├─ cedula (UNIQUE)
├─ id_especialidad (FK → especialidad.id)
├─ id_centro_medico (FK → centro_medico.id)
├─ rol (ENUM: medico_general, especialista, cirujano, jefe_servicio)
├─ activo
├─ created_at
└─ updated_at
```

### 5. empleado
```
├─ id (PK, AUTO_INCREMENT)
├─ nombre
├─ apellido
├─ correo (UNIQUE)
├─ telefono
├─ cedula (UNIQUE)
├─ cargo
├─ id_centro_medico (FK → centro_medico.id)
├─ rol (ENUM: administrativo, enfermero, tecnico, farmaceutico, laboratorista)
├─ activo
├─ created_at
└─ updated_at
```

### 6. usuario
```
├─ id (PK, AUTO_INCREMENT)
├─ email (UNIQUE)
├─ password
├─ rol (ENUM: admin, medico, empleado, paciente)
├─ id_medico (FK → medico.id, NULLABLE)
├─ id_empleado (FK → empleado.id, NULLABLE)
├─ ultimo_acceso
├─ activo
├─ created_at
└─ updated_at
```

### 7. paciente
```
├─ id (PK, AUTO_INCREMENT)
├─ nombre
├─ apellido
├─ cedula (UNIQUE)
├─ fecha_nacimiento
├─ genero (ENUM: M, F, Otro)
├─ telefono
├─ email
├─ direccion
├─ tipo_sangre
├─ alergias
├─ created_at
└─ updated_at
```

### 8. consulta_medica
```
├─ id (PK, AUTO_INCREMENT)
├─ fecha
├─ motivo
├─ diagnostico
├─ tratamiento
├─ observaciones
├─ estado (ENUM: programada, en_curso, completada, cancelada)
├─ id_medico (FK → medico.id)
├─ id_paciente (FK → paciente.id)
├─ created_at
└─ updated_at
```

## Relaciones

```
ciudad (1) ──────── (N) centro_medico
                            │
                            ├── (N) medico
                            │       │
                            │       └── (N) consulta_medica
                            │               │
                            └── (N) empleado    │
                                    │           │
                                    │           │
especialidad (1) ──────── (N) medico    │
                                    │           │
                                    │           │
usuario ────────────────── (1) medico    │
    │                                       │
    └──────────────────── (1) empleado     │
                                            │
paciente (1) ──────────────────────────── (N) consulta_medica
```

## Características Principales

### ✅ Motor y Codificación
- **Engine**: InnoDB
- **Charset**: utf8mb4
- **Collation**: utf8mb4_unicode_ci

### ✅ Claves Primarias
- Todas las tablas tienen `id` AUTO_INCREMENT como PK

### ✅ Claves Foráneas
- `centro_medico.ciudad_id` → `ciudad.id`
- `medico.id_especialidad` → `especialidad.id`
- `medico.id_centro_medico` → `centro_medico.id`
- `empleado.id_centro_medico` → `centro_medico.id`
- `usuario.id_medico` → `medico.id`
- `usuario.id_empleado` → `empleado.id`
- `consulta_medica.id_medico` → `medico.id`
- `consulta_medica.id_paciente` → `paciente.id`

### ✅ Restricciones
- **ON DELETE RESTRICT**: No permite eliminar registros referenciados
- **ON UPDATE CASCADE**: Actualiza automáticamente las referencias
- **ON DELETE SET NULL**: Para referencias opcionales en `usuario`

### ✅ Campos Únicos
- `ciudad.nombre`
- `especialidad.nombre`
- `medico.correo`
- `medico.cedula`
- `empleado.correo`
- `empleado.cedula`
- `usuario.email`
- `paciente.cedula`

### ✅ Timestamps
- `created_at`: Timestamp de creación (automático)
- `updated_at`: Timestamp de actualización (automático)

### ✅ Índices
- Índices en todas las claves foráneas
- Índices en campos de búsqueda frecuente (correo, cedula, fecha, estado)

## Datos de Ejemplo

El script incluye **10 registros de ejemplo** para cada tabla con datos realistas:
- 10 ciudades ecuatorianas
- 10 centros médicos reales
- 10 especialidades médicas
- 10 médicos con diferentes roles
- 10 empleados con diferentes cargos
- 10 usuarios (admin, médicos, empleados, paciente)
- 10 pacientes con información completa
- 10 consultas médicas con diferentes estados

## Instrucciones de Uso

### 1. Inicializar Docker
```bash
docker-compose up -d
```

### 2. Configurar Replicación
```bash
bash setup-replication.sh
```

### 3. Ejecutar Schema
```bash
bash init-database.sh
```

O manualmente:
```bash
docker exec -i quito-db mysql -uroot -proot123 hospital_db < schema.sql
```

### 4. Verificar Datos
```bash
# Conectar al MASTER
docker exec -it quito-db mysql -uroot -proot123 hospital_db

# Ver todas las ciudades
SELECT * FROM ciudad;

# Ver médicos con su especialidad
SELECT 
    CONCAT(m.nombre, ' ', m.apellido) AS medico,
    e.nombre AS especialidad,
    cm.nombre AS centro_medico
FROM medico m
INNER JOIN especialidad e ON m.id_especialidad = e.id
INNER JOIN centro_medico cm ON m.id_centro_medico = cm.id;

# Ver consultas médicas
SELECT 
    con.fecha,
    CONCAT(p.nombre, ' ', p.apellido) AS paciente,
    CONCAT(m.nombre, ' ', m.apellido) AS medico,
    con.diagnostico,
    con.estado
FROM consulta_medica con
INNER JOIN paciente p ON con.id_paciente = p.id
INNER JOIN medico m ON con.id_medico = m.id;
```

### 5. Probar Replicación
```bash
# Insertar en MASTER (Quito)
docker exec -it quito-db mysql -uroot -proot123 hospital_db -e "
INSERT INTO ciudad (nombre) VALUES ('Esmeraldas');
"

# Verificar en SLAVE (Guayaquil)
docker exec -it guayaquil-db mysql -uroot -proot123 hospital_db -e "
SELECT * FROM ciudad WHERE nombre = 'Esmeraldas';
"

# Verificar en SLAVE (Cuenca)
docker exec -it cuenca-db mysql -uroot -proot123 hospital_db -e "
SELECT * FROM ciudad WHERE nombre = 'Esmeraldas';
"
```

## Credenciales

### Root
- **Usuario**: root
- **Password**: root123

### Aplicación
- **Usuario**: hospital_user
- **Password**: hospital_pass
- **Database**: hospital_db

### Usuarios del Sistema
- **Admin**: admin@hospital.com / admin123
- **Médico**: carlos.perez@hospitalmetropolitano.org / medico123
- **Empleado**: diana.flores@hospitalmetropolitano.org / empleado123
- **Paciente**: paciente@email.com / paciente123

## Consultas Útiles

### Ver estado de replicación
```sql
-- En SLAVES
SHOW SLAVE STATUS\G
```

### Ver tablas y registros
```sql
SHOW TABLES;
SELECT COUNT(*) FROM ciudad;
SELECT COUNT(*) FROM medico;
SELECT COUNT(*) FROM consulta_medica;
```

### Consultas complejas de ejemplo
```sql
-- Consultas por médico
SELECT 
    CONCAT(m.nombre, ' ', m.apellido) AS medico,
    COUNT(con.id) AS total_consultas,
    e.nombre AS especialidad
FROM medico m
LEFT JOIN consulta_medica con ON m.id = con.id_medico
INNER JOIN especialidad e ON m.id_especialidad = e.id
GROUP BY m.id;

-- Pacientes atendidos por centro médico
SELECT 
    cm.nombre AS centro_medico,
    c.nombre AS ciudad,
    COUNT(DISTINCT con.id_paciente) AS pacientes_unicos
FROM centro_medico cm
INNER JOIN ciudad c ON cm.ciudad_id = c.id
INNER JOIN medico m ON cm.id = m.id_centro_medico
INNER JOIN consulta_medica con ON m.id = con.id_medico
GROUP BY cm.id;

-- Consultas por especialidad
SELECT 
    e.nombre AS especialidad,
    COUNT(con.id) AS total_consultas,
    COUNT(DISTINCT con.id_paciente) AS pacientes_unicos
FROM especialidad e
INNER JOIN medico m ON e.id = m.id_especialidad
INNER JOIN consulta_medica con ON m.id = con.id_medico
GROUP BY e.id
ORDER BY total_consultas DESC;
```
