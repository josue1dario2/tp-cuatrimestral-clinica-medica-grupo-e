-- =============================================================================
-- ASIGNAR_ESPECIALIDADES.sql
-- Base de Datos: CLINICA_DB
-- Descripción: Deja el catálogo de especialidades con al menos un profesional
--              activo y sanea las especialidades duplicadas o de prueba.
--
-- Para qué existe:
--   En la base quedaban 26 especialidades activas sin ningún profesional y
--   4 médicos activos apuntando a especialidades inactivas. Como el combo de
--   médicos de NuevoTurno.aspx filtra por especialidad, al elegir una
--   especialidad sin profesional el combo quedaba vacío y no se podía agendar.
--
--   El script es IDEMPOTENTE: se puede ejecutar todas las veces que haga falta.
--   Resuelve las especialidades por DESCRIPCIÓN (no por Id), así que funciona
--   sobre cualquier base, sin importar el orden en que se crearon los datos.
--
--   No lleva "USE [CLINICA_DB]": se aplica sobre la base de la cadena de
--   conexión (Web.config -> appSettings: cadenaConexion).
--
-- Uso:  sqlcmd -S .\SQLEXPRESS -d CLINICA_DB -E -i ASIGNAR_ESPECIALIDADES.sql
-- =============================================================================

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

-- =============================================================================
-- 1. SANEAR EL CATÁLOGO
-- =============================================================================

-- Hay especialidades de prueba que no corresponden a disciplines reales
-- ("123123", "TEST", "Prueba") y duplicados de Cardiología ("Cardiología 2",
-- "Cardiologia"). Se desactivan para que no aparezcan en los combos.
UPDATE ESPECIALIDADES
SET Activo = 0
WHERE Descripcion IN ('123123', 'TEST', 'Prueba', 'Cardiología 2', 'Cardiologia');

-- La especialidad "Cardiología" (con tilde) es la que usan los médicos y los
-- turnos, así que se reactiva.
UPDATE ESPECIALIDADES
SET Activo = 1
WHERE Descripcion = 'Cardiología';

-- Los profesionales vinculados a los duplicados inactivos se reasignan a
-- "Cardiología" para que vuelvan a aparecer en los combos.
UPDATE ME
SET ME.IdEspecialidad = (SELECT TOP 1 Id FROM ESPECIALIDADES WHERE Descripcion = 'Cardiología' AND Activo = 1)
FROM MEDICOS_ESPECIALIDADES ME
INNER JOIN ESPECIALIDADES E ON E.Id = ME.IdEspecialidad
WHERE E.Descripcion IN ('Cardiologia', 'Cardiología 2')
  AND EXISTS (SELECT 1 FROM ESPECIALIDADES WHERE Descripcion = 'Cardiología' AND Activo = 1);

-- Los turnos que apuntaban a un duplicado también se reasignan.
UPDATE T
SET T.IdEspecialidad = (SELECT TOP 1 Id FROM ESPECIALIDADES WHERE Descripcion = 'Cardiología' AND Activo = 1)
FROM TURNOS T
INNER JOIN ESPECIALIDADES E ON E.Id = T.IdEspecialidad
WHERE E.Descripcion IN ('Cardiologia', 'Cardiología 2')
  AND EXISTS (SELECT 1 FROM ESPECIALIDADES WHERE Descripcion = 'Cardiología' AND Activo = 1);
GO

-- =============================================================================
-- 2. ROSTER DE PROFESIONALES
-- =============================================================================
-- Un profesional por especialidad activa que hoy no tiene ninguno.
-- Las especialidades se referencian por DESCRIPCIÓN para no depender de los Id.
CREATE TABLE #Roster (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    DescripcionEspecialidad VARCHAR(50) NOT NULL,
    Nombre VARCHAR(50) NOT NULL,
    Apellido VARCHAR(50) NOT NULL,
    Matricula VARCHAR(20) NOT NULL,
    Email VARCHAR(50) NULL,
    IdTurnoTrabajo INT NOT NULL
);
GO

INSERT INTO #Roster (DescripcionEspecialidad, Nombre, Apellido, Matricula, Email, IdTurnoTrabajo) VALUES
('Pediatría',                   'Laura',     'Benítez',   'MN-25310', 'laura.benitez@clinica.com',   1),
('Traumatología',              'Alejandro', 'Ponce',     'MN-20870', 'alejandro.ponce@clinica.com', 1),
('Traumatología y Ortopedia',  'Ricardo',   'Gutiérrez', 'MN-18722', 'ricardo.gutierrez@clinica.com', 2),
('Dermatología',               'Andrés',    'Molina',    'MN-17430', 'andres.molina@clinica.com',   2),
('Oftalmología',              'Patricia',  'Salinas',   'MN-23900', 'patricia.salinas@clinica.com', 1),
('Neurología',                 'Verónica',  'Castro',    'MN-24815', 'veronica.castro@clinica.com',  2),
('Ginecología y Obstetricia',  'Silvia',    'Navarro',   'MN-22188', 'silvia.navarro@clinica.com',   1),
('Otorrinolaringología',      'Gustavo',   'Peralta',   'MN-20560', 'gustavo.peralta@clinica.com',  2),
('Endocrinología',             'Fernando',  'Ríos',      'MN-19905', 'fernando.rios@clinica.com',    1),
('Gastroenterología',          'Hernán',    'Quiroga',   'MN-18010', 'hernan.quiroga@clinica.com',   2),
('Nefrología',                 'Mónica',    'Luna',      'MN-22745', 'monica.luna@clinica.com',      1),
('Neumonología',              'Andrea',    'Paz',       'MN-23480', 'andrea.paz@clinica.com',       2),
('Urología',                   'Sergio',    'Domínguez', 'MN-16690', 'sergio.dominguez@clinica.com', 1),
('Psiquiatría',                'Damián',    'Ferreyra',  'MN-19322', 'damian.ferreyra@clinica.com', 2),
('Psicología',                 'Claudia',   'Rojas',     'MN-26170', 'claudia.rojas@clinica.com',    1),
('Reumatología',               'Eduardo',   'Sosa',      'MN-15555', 'eduardo.sosa@clinica.com',     2),
('Infectología',               'Lucía',     'Herrera',   'MN-25930', 'lucia.herrera@clinica.com',    1),
('Hematología',                'Gabriela',  'Medina',    'MN-24260', 'gabriela.medina@clinica.com',  2),
('Oncología',                  'Pablo',     'Arce',      'MN-20115', 'pablo.arce@clinica.com',       1),
('Geriatría',                  'Martín',    'Cabrera',   'MN-19080', 'martin.cabrera@clinica.com',    2),
('Nutrición y Dietología',     'Carla',     'Sosa',      'MN-26015', 'carla.sosa@clinica.com',       1),
('Alergia e Inmunología',      'Ignacio',   'Aguirre',   'MN-17990', 'ignacio.aguirre@clinica.com',  2),
('Cirugía General',            'Marta',     'Sánchez',   'MN-21450', 'marta.sanchez@clinica.com',    1),
('Diagnóstico por Imágenes',   'Camila',    'Ferreyra',  'MN-26012', 'camila.ferreyra@clinica.com', 2),
('Cardiología Infantil',       'Diego',     'Salinas',   'MN-26018', 'diego.salinas@clinica.com',    1);
GO

-- =============================================================================
-- 3. DAR DE ALTA LOS PROFESIONALES QUE FALTAN Y VINCULARLOS
-- =============================================================================
-- Se recorren las especialidades activas que no tienen ningún médico activo y
-- se les asigna el profesional del roster que le corresponde. Si el profesional
-- ya existe (por matrícula) se reutiliza; si ya estaba vinculado, no se duplica.
DECLARE @IdEspecialidad INT, @Descripcion VARCHAR(50);
DECLARE @IdMedico INT, @IdMedicoNuevo INT;
DECLARE @Nombre VARCHAR(50), @Apellido VARCHAR(50), @Matricula VARCHAR(20), @Email VARCHAR(50), @IdTurno INT;

DECLARE cursorSinProfesional CURSOR LOCAL FAST_FORWARD FOR
    SELECT E.Id, E.Descripcion
    FROM ESPECIALIDADES E
    WHERE E.Activo = 1
      AND NOT EXISTS (
            SELECT 1
            FROM MEDICOS_ESPECIALIDADES ME
            INNER JOIN MEDICOS M ON M.Id = ME.IdMedico
            WHERE ME.IdEspecialidad = E.Id AND M.Activo = 1)
    ORDER BY E.Descripcion;

OPEN cursorSinProfesional;

FETCH NEXT FROM cursorSinProfesional INTO @IdEspecialidad, @Descripcion;

WHILE @@FETCH_STATUS = 0
BEGIN
    SET @Nombre = NULL;
    SET @IdMedico = NULL;

    SELECT @Nombre = R.Nombre, @Apellido = R.Apellido, @Matricula = R.Matricula,
           @Email = R.Email, @IdTurno = R.IdTurnoTrabajo
    FROM #Roster R
    WHERE R.DescripcionEspecialidad = @Descripcion;

    IF @Nombre IS NOT NULL
    BEGIN
        IF NOT EXISTS (SELECT 1 FROM MEDICOS WHERE Matricula = @Matricula)
        BEGIN
            INSERT INTO MEDICOS (Nombre, Apellido, Matricula, Email, Telefono, IdTurnoTrabajo, IdUsuario, Activo)
            VALUES (@Nombre, @Apellido, @Matricula, @Email, NULL, @IdTurno, NULL, 1);

            SET @IdMedico = SCOPE_IDENTITY();
        END
        ELSE
        BEGIN
            SELECT @IdMedico = Id FROM MEDICOS WHERE Matricula = @Matricula;
        END

        IF @IdMedico IS NOT NULL
           AND NOT EXISTS (SELECT 1 FROM MEDICOS_ESPECIALIDADES
                           WHERE IdMedico = @IdMedico AND IdEspecialidad = @IdEspecialidad)
            INSERT INTO MEDICOS_ESPECIALIDADES (IdMedico, IdEspecialidad) VALUES (@IdMedico, @IdEspecialidad);
    END

    FETCH NEXT FROM cursorSinProfesional INTO @IdEspecialidad, @Descripcion;
END

CLOSE cursorSinProfesional;
DEALLOCATE cursorSinProfesional;

DROP TABLE #Roster;
GO

PRINT 'ASIGNAR_ESPECIALIDADES.sql aplicado correctamente.'
GO
