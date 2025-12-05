-- ============================================
-- SISTEMA HOSPITALARIO DISTRIBUIDO
-- Base de datos MySQL/MariaDB
-- ============================================

-- Configuración inicial
SET NAMES utf8mb4;
SET FOREIGN_KEY_CHECKS = 0;

-- ============================================
-- ELIMINAR TABLAS SI EXISTEN
-- ============================================
DROP TABLE IF EXISTS consulta_medica;
DROP TABLE IF EXISTS usuario;
DROP TABLE IF EXISTS empleado;
DROP TABLE IF EXISTS medico;
DROP TABLE IF EXISTS paciente;
DROP TABLE IF EXISTS especialidad;
DROP TABLE IF EXISTS centro_medico;
DROP TABLE IF EXISTS ciudad;

-- ============================================
-- TABLA: ciudad
-- ============================================
CREATE TABLE ciudad (
    id INT AUTO_INCREMENT PRIMARY KEY,
    nombre VARCHAR(100) NOT NULL UNIQUE,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================
-- TABLA: centro_medico
-- ============================================
CREATE TABLE centro_medico (
    id INT AUTO_INCREMENT PRIMARY KEY,
    nombre VARCHAR(200) NOT NULL,
    direccion VARCHAR(300) NOT NULL,
    ciudad_id INT NOT NULL,
    telefono VARCHAR(20),
    email VARCHAR(100),
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    FOREIGN KEY (ciudad_id) REFERENCES ciudad(id) ON DELETE RESTRICT ON UPDATE CASCADE,
    INDEX idx_ciudad (ciudad_id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================
-- TABLA: especialidad
-- ============================================
CREATE TABLE especialidad (
    id INT AUTO_INCREMENT PRIMARY KEY,
    nombre VARCHAR(100) NOT NULL UNIQUE,
    descripcion TEXT,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================
-- TABLA: medico
-- ============================================
CREATE TABLE medico (
    id INT AUTO_INCREMENT PRIMARY KEY,
    nombre VARCHAR(100) NOT NULL,
    apellido VARCHAR(100) NOT NULL,
    correo VARCHAR(150) NOT NULL UNIQUE,
    telefono VARCHAR(20),
    cedula VARCHAR(20) UNIQUE,
    id_especialidad INT NOT NULL,
    id_centro_medico INT NOT NULL,
    rol ENUM('medico_general', 'especialista', 'cirujano', 'jefe_servicio') DEFAULT 'medico_general',
    activo BOOLEAN DEFAULT TRUE,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    FOREIGN KEY (id_especialidad) REFERENCES especialidad(id) ON DELETE RESTRICT ON UPDATE CASCADE,
    FOREIGN KEY (id_centro_medico) REFERENCES centro_medico(id) ON DELETE RESTRICT ON UPDATE CASCADE,
    INDEX idx_especialidad (id_especialidad),
    INDEX idx_centro_medico (id_centro_medico),
    INDEX idx_correo (correo)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================
-- TABLA: empleado
-- ============================================
CREATE TABLE empleado (
    id INT AUTO_INCREMENT PRIMARY KEY,
    nombre VARCHAR(100) NOT NULL,
    apellido VARCHAR(100) NOT NULL,
    correo VARCHAR(150) NOT NULL UNIQUE,
    telefono VARCHAR(20),
    cedula VARCHAR(20) UNIQUE,
    cargo VARCHAR(100) NOT NULL,
    id_centro_medico INT NOT NULL,
    rol ENUM('administrativo', 'enfermero', 'tecnico', 'farmaceutico', 'laboratorista') DEFAULT 'administrativo',
    activo BOOLEAN DEFAULT TRUE,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    FOREIGN KEY (id_centro_medico) REFERENCES centro_medico(id) ON DELETE RESTRICT ON UPDATE CASCADE,
    INDEX idx_centro_medico (id_centro_medico),
    INDEX idx_correo (correo)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================
-- TABLA: usuario
-- ============================================
CREATE TABLE usuario (
    id INT AUTO_INCREMENT PRIMARY KEY,
    email VARCHAR(150) NOT NULL UNIQUE,
    password VARCHAR(255) NOT NULL,
    rol ENUM('admin', 'medico', 'empleado', 'paciente') NOT NULL,
    id_medico INT NULL,
    id_empleado INT NULL,
    ultimo_acceso TIMESTAMP NULL,
    activo BOOLEAN DEFAULT TRUE,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    FOREIGN KEY (id_medico) REFERENCES medico(id) ON DELETE SET NULL ON UPDATE CASCADE,
    FOREIGN KEY (id_empleado) REFERENCES empleado(id) ON DELETE SET NULL ON UPDATE CASCADE,
    INDEX idx_email (email),
    INDEX idx_rol (rol)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================
-- TABLA: paciente
-- ============================================
CREATE TABLE paciente (
    id INT AUTO_INCREMENT PRIMARY KEY,
    nombre VARCHAR(100) NOT NULL,
    apellido VARCHAR(100) NOT NULL,
    cedula VARCHAR(20) NOT NULL UNIQUE,
    fecha_nacimiento DATE NOT NULL,
    genero ENUM('M', 'F', 'Otro') NOT NULL,
    telefono VARCHAR(20),
    email VARCHAR(150),
    direccion VARCHAR(300),
    tipo_sangre VARCHAR(5),
    alergias TEXT,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    INDEX idx_cedula (cedula),
    INDEX idx_apellido (apellido)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================
-- TABLA: consulta_medica
-- ============================================
CREATE TABLE consulta_medica (
    id INT AUTO_INCREMENT PRIMARY KEY,
    fecha DATETIME NOT NULL,
    motivo TEXT NOT NULL,
    diagnostico TEXT,
    tratamiento TEXT,
    observaciones TEXT,
    estado ENUM('programada', 'en_curso', 'completada', 'cancelada') DEFAULT 'programada',
    id_medico INT NOT NULL,
    id_paciente INT NOT NULL,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    FOREIGN KEY (id_medico) REFERENCES medico(id) ON DELETE RESTRICT ON UPDATE CASCADE,
    FOREIGN KEY (id_paciente) REFERENCES paciente(id) ON DELETE RESTRICT ON UPDATE CASCADE,
    INDEX idx_fecha (fecha),
    INDEX idx_medico (id_medico),
    INDEX idx_paciente (id_paciente),
    INDEX idx_estado (estado)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================
-- INSERTS DE DATOS DE EJEMPLO
-- ============================================

-- ============================================
-- INSERT: ciudad (10 registros)
-- ============================================
INSERT INTO ciudad (nombre) VALUES
('Quito'),
('Guayaquil'),
('Cuenca'),
('Santo Domingo'),
('Machala'),
('Manta'),
('Portoviejo'),
('Loja'),
('Ambato'),
('Riobamba');

-- ============================================
-- INSERT: centro_medico (10 registros)
-- ============================================
INSERT INTO centro_medico (nombre, direccion, ciudad_id, telefono, email) VALUES
('Hospital Metropolitano', 'Av. Mariana de Jesús Oe7-47', 1, '02-399-8000', 'info@hospitalmetropolitano.org'),
('Hospital de los Valles', 'Av. Interoceánica Km 12.5', 1, '02-298-5000', 'contacto@hospitaldlosvalles.com'),
('Hospital Luis Vernaza', 'Av. Julián Coronel 904', 2, '04-256-0300', 'informacion@hlv.org.ec'),
('Clínica Kennedy', 'Av. San Jorge y Av. Novena', 2, '04-228-9666', 'info@clinicakennedy.com'),
('Hospital Vicente Corral Moscoso', 'Av. Los Arupos y Av. 12 de Abril', 3, '07-403-7300', 'hospital.cuenca@msp.gob.ec'),
('Hospital Regional de Santo Domingo', 'Av. Quito km 1.5', 4, '02-275-0342', 'hospital.santodomingo@msp.gob.ec'),
('Hospital Teófilo Dávila', 'Av. Buenavista y Bolívar', 5, '07-293-3145', 'hospital.machala@msp.gob.ec'),
('Hospital Dr. Rodríguez Zambrano', 'Av. 4 de Noviembre', 6, '05-262-2770', 'hospital.manta@msp.gob.ec'),
('Hospital Provincial General Docente de Riobamba', 'Chile 31-31 y Olmedo', 10, '03-296-1690', 'hospital.riobamba@msp.gob.ec'),
('Hospital General Isidro Ayora', 'Av. Isidro Ayora', 8, '07-257-0540', 'hospital.loja@msp.gob.ec');

-- ============================================
-- INSERT: especialidad (10 registros)
-- ============================================
INSERT INTO especialidad (nombre, descripcion) VALUES
('Cardiología', 'Especialidad médica que se encarga del estudio, diagnóstico y tratamiento de las enfermedades del corazón'),
('Pediatría', 'Especialidad médica que se ocupa de la salud y las enfermedades de los niños'),
('Traumatología', 'Especialidad médica que se dedica al estudio de las lesiones del aparato locomotor'),
('Neurología', 'Especialidad médica que trata los trastornos del sistema nervioso'),
('Ginecología', 'Especialidad médica que se ocupa de la salud del sistema reproductor femenino'),
('Dermatología', 'Especialidad médica que se ocupa del estudio y tratamiento de las enfermedades de la piel'),
('Oftalmología', 'Especialidad médica que estudia las enfermedades del ojo y su tratamiento'),
('Medicina General', 'Atención médica integral para pacientes de todas las edades'),
('Cirugía General', 'Especialidad quirúrgica que abarca operaciones del aparato digestivo'),
('Oncología', 'Especialidad médica que estudia y trata el cáncer');

-- ============================================
-- INSERT: medico (10 registros)
-- ============================================
INSERT INTO medico (nombre, apellido, correo, telefono, cedula, id_especialidad, id_centro_medico, rol) VALUES
('Carlos', 'Pérez González', 'carlos.perez@hospitalmetropolitano.org', '0998765432', '1712345678', 1, 1, 'especialista'),
('María', 'Rodríguez Silva', 'maria.rodriguez@hospitaldlosvalles.com', '0987654321', '1723456789', 2, 2, 'especialista'),
('José', 'Martínez López', 'jose.martinez@hlv.org.ec', '0976543210', '0912345678', 3, 3, 'cirujano'),
('Ana', 'García Moreno', 'ana.garcia@clinicakennedy.com', '0965432109', '0923456789', 4, 4, 'especialista'),
('Luis', 'Hernández Castro', 'luis.hernandez@msp.gob.ec', '0954321098', '0112345678', 5, 5, 'jefe_servicio'),
('Carmen', 'López Vargas', 'carmen.lopez@msp.gob.ec', '0943210987', '0723456789', 6, 6, 'especialista'),
('Roberto', 'Sánchez Ruiz', 'roberto.sanchez@msp.gob.ec', '0932109876', '0712345678', 7, 7, 'especialista'),
('Patricia', 'Torres Mendoza', 'patricia.torres@msp.gob.ec', '0921098765', '0623456789', 8, 8, 'medico_general'),
('Fernando', 'Ramírez Ortiz', 'fernando.ramirez@msp.gob.ec', '0910987654', '0312345678', 9, 9, 'cirujano'),
('Laura', 'Cruz Velasco', 'laura.cruz@msp.gob.ec', '0909876543', '1123456789', 10, 10, 'especialista');

-- ============================================
-- INSERT: empleado (10 registros)
-- ============================================
INSERT INTO empleado (nombre, apellido, correo, telefono, cedula, cargo, id_centro_medico, rol) VALUES
('Diana', 'Flores Reyes', 'diana.flores@hospitalmetropolitano.org', '0998765431', '1734567890', 'Jefa de Enfermería', 1, 'enfermero'),
('Miguel', 'Castillo Vega', 'miguel.castillo@hospitaldlosvalles.com', '0987654320', '1745678901', 'Administrador', 2, 'administrativo'),
('Sandra', 'Morales Díaz', 'sandra.morales@hlv.org.ec', '0976543219', '0934567890', 'Enfermera', 3, 'enfermero'),
('Pedro', 'Jiménez Bravo', 'pedro.jimenez@clinicakennedy.com', '0965432108', '0945678901', 'Técnico de Laboratorio', 4, 'laboratorista'),
('Rosa', 'Gutiérrez Ponce', 'rosa.gutierrez@msp.gob.ec', '0954321097', '0134567890', 'Farmacéutica', 5, 'farmaceutico'),
('Jorge', 'Navarro Luna', 'jorge.navarro@msp.gob.ec', '0943210986', '0745678901', 'Técnico en Radiología', 6, 'tecnico'),
('Mónica', 'Salazar Ramos', 'monica.salazar@msp.gob.ec', '0932109875', '0734567890', 'Enfermera', 7, 'enfermero'),
('Andrés', 'Paredes Suárez', 'andres.paredes@msp.gob.ec', '0921098764', '0645678901', 'Coordinador Administrativo', 8, 'administrativo'),
('Gloria', 'Mejía Córdova', 'gloria.mejia@msp.gob.ec', '0910987653', '0334567890', 'Técnica de Farmacia', 9, 'farmaceutico'),
('Daniel', 'Vásquez Ibarra', 'daniel.vasquez@msp.gob.ec', '0909876542', '1145678901', 'Laboratorista', 10, 'laboratorista');

-- ============================================
-- INSERT: usuario (10 registros)
-- ============================================
-- Nota: Las contraseñas están hasheadas con MD5 para ejemplo (en producción usar bcrypt o argon2)
INSERT INTO usuario (email, password, rol, id_medico, id_empleado) VALUES
('admin@hospital.com', MD5('admin123'), 'admin', NULL, NULL),
('carlos.perez@hospitalmetropolitano.org', MD5('medico123'), 'medico', 1, NULL),
('maria.rodriguez@hospitaldlosvalles.com', MD5('medico123'), 'medico', 2, NULL),
('jose.martinez@hlv.org.ec', MD5('medico123'), 'medico', 3, NULL),
('ana.garcia@clinicakennedy.com', MD5('medico123'), 'medico', 4, NULL),
('diana.flores@hospitalmetropolitano.org', MD5('empleado123'), 'empleado', NULL, 1),
('miguel.castillo@hospitaldlosvalles.com', MD5('empleado123'), 'empleado', NULL, 2),
('sandra.morales@hlv.org.ec', MD5('empleado123'), 'empleado', NULL, 3),
('pedro.jimenez@clinicakennedy.com', MD5('empleado123'), 'empleado', NULL, 4),
('paciente@email.com', MD5('paciente123'), 'paciente', NULL, NULL);

-- ============================================
-- INSERT: paciente (10 registros)
-- ============================================
INSERT INTO paciente (nombre, apellido, cedula, fecha_nacimiento, genero, telefono, email, direccion, tipo_sangre, alergias) VALUES
('Juan', 'Andrade Mera', '1756789012', '1985-03-15', 'M', '0987456123', 'juan.andrade@email.com', 'Av. 10 de Agosto N45-32', 'O+', 'Penicilina'),
('Sofía', 'Benítez Cruz', '1767890123', '1990-07-22', 'F', '0976345012', 'sofia.benitez@email.com', 'Calle Guayaquil 123', 'A+', 'Ninguna'),
('Diego', 'Cárdenas Rojas', '0956789012', '1978-11-08', 'M', '0965234901', 'diego.cardenas@email.com', 'Av. América N15-45', 'B+', 'Aspirina'),
('Valentina', 'Durán Soto', '0967890123', '1995-01-30', 'F', '0954123890', 'valentina.duran@email.com', 'Calle Bolívar 456', 'AB+', 'Ninguna'),
('Andrés', 'Espinoza Lara', '0156789012', '1982-05-17', 'M', '0943012789', 'andres.espinoza@email.com', 'Av. 9 de Octubre 789', 'O-', 'Látex'),
('Isabella', 'Franco Ríos', '0767890123', '1988-09-25', 'F', '0931901678', 'isabella.franco@email.com', 'Calle Olmedo 321', 'A-', 'Ninguna'),
('Mateo', 'Guerrero Palacios', '0756789012', '1992-12-12', 'M', '0920890567', 'mateo.guerrero@email.com', 'Av. 6 de Diciembre N40-20', 'B-', 'Mariscos'),
('Camila', 'Hidalgo Mora', '0667890123', '1987-04-03', 'F', '0919789456', 'camila.hidalgo@email.com', 'Calle Sucre 654', 'AB-', 'Ninguna'),
('Sebastián', 'Ibarra Muñoz', '0356789012', '1980-08-19', 'M', '0908678345', 'sebastian.ibarra@email.com', 'Av. Colón E10-15', 'O+', 'Yodo'),
('Daniela', 'Jaramillo Peña', '1167890123', '1993-06-28', 'F', '0997567234', 'daniela.jaramillo@email.com', 'Calle Quito 987', 'A+', 'Ninguna');

-- ============================================
-- INSERT: consulta_medica (10 registros)
-- ============================================
INSERT INTO consulta_medica (fecha, motivo, diagnostico, tratamiento, observaciones, estado, id_medico, id_paciente) VALUES
('2024-12-01 09:00:00', 'Dolor de pecho y dificultad para respirar', 'Angina de pecho estable', 'Nitroglicerina sublingual, Control con cardiólogo en 2 semanas', 'Paciente refiere episodios recurrentes', 'completada', 1, 1),
('2024-12-01 10:30:00', 'Control de niño sano', 'Desarrollo normal para la edad', 'Continuar con vacunación según esquema', 'Peso y talla dentro de percentiles normales', 'completada', 2, 2),
('2024-12-02 14:00:00', 'Fractura de muñeca por caída', 'Fractura de Colles', 'Inmovilización con yeso por 6 semanas, Analgésicos', 'Requiere control radiológico en 2 semanas', 'completada', 3, 3),
('2024-12-02 16:00:00', 'Cefalea intensa y mareos', 'Migraña con aura', 'Sumatriptán, Antiinflamatorios, Evitar triggers', 'Historia familiar de migraña', 'completada', 4, 4),
('2024-12-03 08:30:00', 'Control prenatal primer trimestre', 'Embarazo de 10 semanas, evolución normal', 'Ácido fólico, Hierro, Control mensual', 'Primera gestación', 'completada', 5, 5),
('2024-12-03 11:00:00', 'Lesión cutánea en brazo', 'Dermatitis de contacto', 'Corticoides tópicos, Evitar alérgeno', 'Posible alergia a níquel', 'completada', 6, 6),
('2024-12-04 09:30:00', 'Visión borrosa y dolor ocular', 'Glaucoma de ángulo abierto', 'Gotas oftálmicas hipotensoras, Control mensual', 'Presión intraocular elevada', 'completada', 7, 7),
('2024-12-04 15:00:00', 'Consulta por diabetes descompensada', 'Diabetes mellitus tipo 2 descompensada', 'Ajuste de dosis de metformina, Dieta estricta', 'Glicemia en 280 mg/dl', 'completada', 8, 8),
('2024-12-05 10:00:00', 'Dolor abdominal agudo', 'Apendicitis aguda', 'Apendicectomía laparoscópica urgente', 'Programar cirugía inmediata', 'programada', 9, 9),
('2024-12-05 14:00:00', 'Control post-tratamiento oncológico', 'Remisión completa de cáncer de mama', 'Continuar con seguimiento trimestral', 'Última quimioterapia hace 3 meses', 'programada', 10, 10);

-- ============================================
-- HABILITAR VERIFICACIÓN DE CLAVES FORÁNEAS
-- ============================================
SET FOREIGN_KEY_CHECKS = 1;

-- ============================================
-- CONSULTAS DE VERIFICACIÓN
-- ============================================

-- Ver todas las ciudades
SELECT * FROM ciudad;

-- Ver centros médicos con sus ciudades
SELECT cm.nombre, cm.direccion, c.nombre AS ciudad 
FROM centro_medico cm 
INNER JOIN ciudad c ON cm.ciudad_id = c.id;

-- Ver médicos con especialidad y centro médico
SELECT 
    CONCAT(m.nombre, ' ', m.apellido) AS medico,
    e.nombre AS especialidad,
    cm.nombre AS centro_medico,
    m.rol
FROM medico m
INNER JOIN especialidad e ON m.id_especialidad = e.id
INNER JOIN centro_medico cm ON m.id_centro_medico = cm.id;

-- Ver consultas médicas completas
SELECT 
    con.id,
    con.fecha,
    CONCAT(p.nombre, ' ', p.apellido) AS paciente,
    CONCAT(m.nombre, ' ', m.apellido) AS medico,
    con.motivo,
    con.diagnostico,
    con.estado
FROM consulta_medica con
INNER JOIN paciente p ON con.id_paciente = p.id
INNER JOIN medico m ON con.id_medico = m.id
ORDER BY con.fecha DESC;

-- Ver usuarios con sus roles
SELECT 
    u.email,
    u.rol,
    CASE 
        WHEN u.id_medico IS NOT NULL THEN CONCAT(m.nombre, ' ', m.apellido)
        WHEN u.id_empleado IS NOT NULL THEN CONCAT(e.nombre, ' ', e.apellido)
        ELSE 'N/A'
    END AS nombre_completo
FROM usuario u
LEFT JOIN medico m ON u.id_medico = m.id
LEFT JOIN empleado e ON u.id_empleado = e.id;

-- ============================================
-- FIN DEL SCRIPT
-- ============================================
