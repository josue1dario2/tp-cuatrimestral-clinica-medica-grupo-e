-- =============================================================================
-- SEED_DATOS_PRUEBA.sql
-- Base de Datos: CLINICA_DB (usa la base activa de la conexión; no lleva USE)
-- Descripción: Carga idempotente de horarios/turnos de trabajo, usuarios de
--              prueba para todos los roles (Admin, Recepcionista, Médico) y al
--              menos 3 médicos activos por cada especialidad activa en
--              distintas franjas horarias (08:00 a 22:00 hs).
--
-- Re-ejecutable sin errores de clave duplicada ni violación de Foreign Keys.
-- Uso manual:
--   sqlcmd -S .\SQLEXPRESS -d CLINICA_DB -E -i SEED_DATOS_PRUEBA.sql
--
-- CREDENCIALES DE PRUEBA DESTACADAS (NombreUsuario / Contraseña / Rol):
--   admin@clinica.com      / admin      -> Admin
--   admin2                 / admin123   -> Admin
--   recepcion@clinica.com  / recep      -> Recepcionista
--   recepcion2@clinica.com / recep      -> Recepcionista
--   recepcion3             / recep123   -> Recepcionista
--   house@clinica.com      / medico     -> Médico (Dr. Gregory House - Mañana)
--   favaloro               / medico123  -> Médico (Dr. René Favaloro - Tarde)
--   medico.manana          / medico123  -> Médico (Dr. Julián Romero - Mañana 08-14)
--   medico.tarde           / medico123  -> Médico (Dra. Sofía Méndez - Tarde 14-20)
--   medico.noche           / medico123  -> Médico (Dr. Lucas Pereyra - Noche 18-22)
--   dr.e<IdEsp>.<N>        / medico123  -> Médicos generados por especialidad
-- =============================================================================

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
SET NOCOUNT ON;
GO

-- -----------------------------------------------------------------------------
-- 1. TURNOS DE TRABAJO (4 franjas horarias cubriendo de 08:00 a 22:00 hs)
-- -----------------------------------------------------------------------------
IF NOT EXISTS (SELECT 1 FROM dbo.TURNOS_TRABAJO WHERE Nombre = 'Mañana')
    INSERT INTO dbo.TURNOS_TRABAJO (Nombre, HoraEntrada, HoraSalida, Activo)
    VALUES ('Mañana', 8, 14, 1);

IF NOT EXISTS (SELECT 1 FROM dbo.TURNOS_TRABAJO WHERE Nombre = 'Intermedio')
    INSERT INTO dbo.TURNOS_TRABAJO (Nombre, HoraEntrada, HoraSalida, Activo)
    VALUES ('Intermedio', 11, 17, 1);

IF NOT EXISTS (SELECT 1 FROM dbo.TURNOS_TRABAJO WHERE Nombre = 'Tarde')
    INSERT INTO dbo.TURNOS_TRABAJO (Nombre, HoraEntrada, HoraSalida, Activo)
    VALUES ('Tarde', 14, 20, 1);

IF NOT EXISTS (SELECT 1 FROM dbo.TURNOS_TRABAJO WHERE Nombre = 'Noche')
    INSERT INTO dbo.TURNOS_TRABAJO (Nombre, HoraEntrada, HoraSalida, Activo)
    VALUES ('Noche', 18, 22, 1);

-- Garantiza que las 4 franjas base estén activas si existían dadas de baja.
UPDATE dbo.TURNOS_TRABAJO
SET Activo = 1
WHERE Nombre IN ('Mañana', 'Intermedio', 'Tarde', 'Noche')
  AND Activo = 0;
GO

-- -----------------------------------------------------------------------------
-- 2. ESPECIALIDADES BASE (solo si la tabla no tiene ninguna especialidad activa)
-- -----------------------------------------------------------------------------
IF NOT EXISTS (SELECT 1 FROM dbo.ESPECIALIDADES WHERE Activo = 1)
BEGIN
    INSERT INTO dbo.ESPECIALIDADES (Descripcion, Activo) VALUES
    ('Clínica Médica', 1),
    ('Cardiología', 1),
    ('Pediatría', 1),
    ('Traumatología', 1),
    ('Dermatología', 1),
    ('Ginecología', 1),
    ('Oftalmología', 1),
    ('Neurología', 1),
    ('Odontología', 1),
    ('Endocrinología', 1);
END
GO

-- -----------------------------------------------------------------------------
-- 3. USUARIOS DE PRUEBA (Admin = 1, Recepcionista = 2, Médico = 3)
--    Verifica unicidad por Email y NombreUsuario antes de insertar.
-- -----------------------------------------------------------------------------
DECLARE @UsuariosSeed TABLE (
    NombreUsuario VARCHAR(50) NOT NULL,
    Email VARCHAR(50) NOT NULL,
    Pass VARCHAR(50) NOT NULL,
    TipoUsuario INT NOT NULL
);

INSERT INTO @UsuariosSeed (NombreUsuario, Email, Pass, TipoUsuario) VALUES
('admin@clinica.com',      'admin@clinica.com',      'admin',     1),
('admin2',                 'admin2@clinica.com',     'admin123',  1),
('recepcion@clinica.com',  'recepcion@clinica.com',  'recep',     2),
('recepcion2@clinica.com', 'recepcion2@clinica.com', 'recep',     2),
('recepcion3',             'recepcion3@clinica.com', 'recep123',  2),
('house@clinica.com',      'house@clinica.com',      'medico',    3),
('favaloro',               'favaloro@clinica.com',   'medico123', 3),
('medico.manana',          'medico.manana@clinica.com', 'medico123', 3),
('medico.tarde',           'medico.tarde@clinica.com',  'medico123', 3),
('medico.noche',           'medico.noche@clinica.com',  'medico123', 3);

INSERT INTO dbo.USUARIOS (Email, Pass, TipoUsuario, NombreUsuario, Activo)
SELECT S.Email, S.Pass, S.TipoUsuario, S.NombreUsuario, 1
FROM @UsuariosSeed S
WHERE NOT EXISTS (
    SELECT 1
    FROM dbo.USUARIOS U
    WHERE U.Email = S.Email OR U.NombreUsuario = S.NombreUsuario
);
GO

-- -----------------------------------------------------------------------------
-- 4. MÉDICOS DESTACADOS DE PRUEBA (vinculados a usuarios y horarios variados)
-- -----------------------------------------------------------------------------
DECLARE @IdManana     INT = (SELECT TOP 1 Id FROM dbo.TURNOS_TRABAJO WHERE Nombre = 'Mañana'     AND Activo = 1 ORDER BY Id);
DECLARE @IdIntermedio INT = (SELECT TOP 1 Id FROM dbo.TURNOS_TRABAJO WHERE Nombre = 'Intermedio' AND Activo = 1 ORDER BY Id);
DECLARE @IdTarde      INT = (SELECT TOP 1 Id FROM dbo.TURNOS_TRABAJO WHERE Nombre = 'Tarde'      AND Activo = 1 ORDER BY Id);
DECLARE @IdNoche      INT = (SELECT TOP 1 Id FROM dbo.TURNOS_TRABAJO WHERE Nombre = 'Noche'      AND Activo = 1 ORDER BY Id);
DECLARE @IdTurnoFallback INT = (SELECT TOP 1 Id FROM dbo.TURNOS_TRABAJO WHERE Activo = 1 ORDER BY HoraEntrada ASC, Id ASC);

SET @IdManana     = ISNULL(@IdManana,     @IdTurnoFallback);
SET @IdIntermedio = ISNULL(@IdIntermedio, @IdTurnoFallback);
SET @IdTarde      = ISNULL(@IdTarde,      @IdTurnoFallback);
SET @IdNoche      = ISNULL(@IdNoche,      @IdTurnoFallback);

-- Vincular usuario 'favaloro' al Dr. René Favaloro si aún no tiene usuario asignado.
DECLARE @IdUsuarioFavaloro INT = (SELECT TOP 1 Id FROM dbo.USUARIOS WHERE Email = 'favaloro@clinica.com');
IF @IdUsuarioFavaloro IS NOT NULL
   AND EXISTS (SELECT 1 FROM dbo.MEDICOS WHERE Matricula = 'MN-00001' AND IdUsuario IS NULL)
   AND NOT EXISTS (SELECT 1 FROM dbo.MEDICOS WHERE IdUsuario = @IdUsuarioFavaloro)
BEGIN
    UPDATE dbo.MEDICOS
    SET IdUsuario = @IdUsuarioFavaloro
    WHERE Matricula = 'MN-00001' AND IdUsuario IS NULL;
END

DECLARE @IdEspClinica   INT = (SELECT TOP 1 Id FROM dbo.ESPECIALIDADES WHERE Activo = 1 AND Descripcion LIKE '%Cl%nica%' ORDER BY Id);
DECLARE @IdEspCardio    INT = (SELECT TOP 1 Id FROM dbo.ESPECIALIDADES WHERE Activo = 1 AND Descripcion LIKE '%Cardiolog%' ORDER BY Id);
DECLARE @IdEspPediatria INT = (SELECT TOP 1 Id FROM dbo.ESPECIALIDADES WHERE Activo = 1 AND Descripcion LIKE '%Pediatr%' ORDER BY Id);

-- Asegurar vínculo de House (Clínica Médica) y Favaloro (Cardiología) si arrancó desde BD vacía.
DECLARE @IdMedHouse    INT = (SELECT TOP 1 Id FROM dbo.MEDICOS WHERE Matricula = 'MN-10455');
DECLARE @IdMedFavaloro INT = (SELECT TOP 1 Id FROM dbo.MEDICOS WHERE Matricula = 'MN-00001');

IF @IdMedHouse IS NOT NULL AND @IdEspClinica IS NOT NULL
   AND NOT EXISTS (SELECT 1 FROM dbo.MEDICOS_ESPECIALIDADES WHERE IdMedico = @IdMedHouse AND IdEspecialidad = @IdEspClinica)
    INSERT INTO dbo.MEDICOS_ESPECIALIDADES (IdMedico, IdEspecialidad) VALUES (@IdMedHouse, @IdEspClinica);

IF @IdMedFavaloro IS NOT NULL AND @IdEspCardio IS NOT NULL
   AND NOT EXISTS (SELECT 1 FROM dbo.MEDICOS_ESPECIALIDADES WHERE IdMedico = @IdMedFavaloro AND IdEspecialidad = @IdEspCardio)
    INSERT INTO dbo.MEDICOS_ESPECIALIDADES (IdMedico, IdEspecialidad) VALUES (@IdMedFavaloro, @IdEspCardio);

-- 4.1 Dr. Julián Romero (Mañana 08-14 -> Clínica Médica)
DECLARE @IdUserManana INT = (SELECT TOP 1 Id FROM dbo.USUARIOS WHERE Email = 'medico.manana@clinica.com');
DECLARE @IdMedManana  INT = (SELECT TOP 1 Id FROM dbo.MEDICOS WHERE Matricula = 'MN-90001');
IF @IdMedManana IS NULL AND @IdManana IS NOT NULL
BEGIN
    IF @IdUserManana IS NOT NULL AND EXISTS (SELECT 1 FROM dbo.MEDICOS WHERE IdUsuario = @IdUserManana)
        SET @IdUserManana = NULL;

    INSERT INTO dbo.MEDICOS (Nombre, Apellido, Matricula, Email, Telefono, IdTurnoTrabajo, IdUsuario, Activo)
    VALUES ('Julián', 'Romero', 'MN-90001', 'medico.manana@clinica.com', '11-5500-9001', @IdManana, @IdUserManana, 1);
    SET @IdMedManana = SCOPE_IDENTITY();
END

IF @IdMedManana IS NOT NULL AND @IdEspClinica IS NOT NULL
   AND NOT EXISTS (SELECT 1 FROM dbo.MEDICOS_ESPECIALIDADES WHERE IdMedico = @IdMedManana AND IdEspecialidad = @IdEspClinica)
    INSERT INTO dbo.MEDICOS_ESPECIALIDADES (IdMedico, IdEspecialidad) VALUES (@IdMedManana, @IdEspClinica);

-- 4.2 Dra. Sofía Méndez (Tarde 14-20 -> Cardiología)
DECLARE @IdUserTarde INT = (SELECT TOP 1 Id FROM dbo.USUARIOS WHERE Email = 'medico.tarde@clinica.com');
DECLARE @IdMedTarde  INT = (SELECT TOP 1 Id FROM dbo.MEDICOS WHERE Matricula = 'MN-90002');
IF @IdMedTarde IS NULL AND @IdTarde IS NOT NULL
BEGIN
    IF @IdUserTarde IS NOT NULL AND EXISTS (SELECT 1 FROM dbo.MEDICOS WHERE IdUsuario = @IdUserTarde)
        SET @IdUserTarde = NULL;

    INSERT INTO dbo.MEDICOS (Nombre, Apellido, Matricula, Email, Telefono, IdTurnoTrabajo, IdUsuario, Activo)
    VALUES ('Sofía', 'Méndez', 'MN-90002', 'medico.tarde@clinica.com', '11-5500-9002', @IdTarde, @IdUserTarde, 1);
    SET @IdMedTarde = SCOPE_IDENTITY();
END

IF @IdMedTarde IS NOT NULL AND @IdEspCardio IS NOT NULL
   AND NOT EXISTS (SELECT 1 FROM dbo.MEDICOS_ESPECIALIDADES WHERE IdMedico = @IdMedTarde AND IdEspecialidad = @IdEspCardio)
    INSERT INTO dbo.MEDICOS_ESPECIALIDADES (IdMedico, IdEspecialidad) VALUES (@IdMedTarde, @IdEspCardio);

-- 4.3 Dr. Lucas Pereyra (Noche 18-22 -> Pediatría)
DECLARE @IdUserNoche INT = (SELECT TOP 1 Id FROM dbo.USUARIOS WHERE Email = 'medico.noche@clinica.com');
DECLARE @IdMedNoche  INT = (SELECT TOP 1 Id FROM dbo.MEDICOS WHERE Matricula = 'MN-90003');
IF @IdMedNoche IS NULL AND @IdNoche IS NOT NULL
BEGIN
    IF @IdUserNoche IS NOT NULL AND EXISTS (SELECT 1 FROM dbo.MEDICOS WHERE IdUsuario = @IdUserNoche)
        SET @IdUserNoche = NULL;

    INSERT INTO dbo.MEDICOS (Nombre, Apellido, Matricula, Email, Telefono, IdTurnoTrabajo, IdUsuario, Activo)
    VALUES ('Lucas', 'Pereyra', 'MN-90003', 'medico.noche@clinica.com', '11-5500-9003', @IdNoche, @IdUserNoche, 1);
    SET @IdMedNoche = SCOPE_IDENTITY();
END

IF @IdMedNoche IS NOT NULL AND @IdEspPediatria IS NOT NULL
   AND NOT EXISTS (SELECT 1 FROM dbo.MEDICOS_ESPECIALIDADES WHERE IdMedico = @IdMedNoche AND IdEspecialidad = @IdEspPediatria)
    INSERT INTO dbo.MEDICOS_ESPECIALIDADES (IdMedico, IdEspecialidad) VALUES (@IdMedNoche, @IdEspPediatria);
GO

-- -----------------------------------------------------------------------------
-- 5. COBERTURA GARANTIZADA: AL MENOS 3 MÉDICOS ACTIVOS POR ESPECIALIDAD ACTIVA
--    Distribuidos en franjas horarias distintas (Mañana, Tarde, Noche, Intermedio)
--    para cubrir de 08:00 a 22:00 hs en cada especialidad del catálogo.
-- -----------------------------------------------------------------------------
DECLARE @IdManana        INT = (SELECT TOP 1 Id FROM dbo.TURNOS_TRABAJO WHERE Nombre = 'Mañana'     AND Activo = 1 ORDER BY Id);
DECLARE @IdIntermedio    INT = (SELECT TOP 1 Id FROM dbo.TURNOS_TRABAJO WHERE Nombre = 'Intermedio' AND Activo = 1 ORDER BY Id);
DECLARE @IdTarde         INT = (SELECT TOP 1 Id FROM dbo.TURNOS_TRABAJO WHERE Nombre = 'Tarde'      AND Activo = 1 ORDER BY Id);
DECLARE @IdNoche         INT = (SELECT TOP 1 Id FROM dbo.TURNOS_TRABAJO WHERE Nombre = 'Noche'      AND Activo = 1 ORDER BY Id);
DECLARE @IdTurnoFallback INT = (SELECT TOP 1 Id FROM dbo.TURNOS_TRABAJO WHERE Activo = 1 ORDER BY HoraEntrada ASC, Id ASC);

SET @IdManana     = ISNULL(@IdManana,     @IdTurnoFallback);
SET @IdIntermedio = ISNULL(@IdIntermedio, @IdTurnoFallback);
SET @IdTarde      = ISNULL(@IdTarde,      @IdTurnoFallback);
SET @IdNoche      = ISNULL(@IdNoche,      @IdTurnoFallback);

IF @IdTurnoFallback IS NOT NULL
BEGIN
    DECLARE @Nombres TABLE (Idx INT PRIMARY KEY, Nombre VARCHAR(50) NOT NULL);
    INSERT INTO @Nombres (Idx, Nombre) VALUES
    ( 0, 'Camila'),    ( 1, 'Nicolás'),  ( 2, 'Valentina'), ( 3, 'Federico'),
    ( 4, 'Florencia'), ( 5, 'Matías'),   ( 6, 'Agustina'),  ( 7, 'Sebastián'),
    ( 8, 'Martina'),   ( 9, 'Ezequiel'), (10, 'Micaela'),   (11, 'Ramiro'),
    (12, 'Belén'),     (13, 'Gonzalo'),  (14, 'Daniela'),   (15, 'Mariano'),
    (16, 'Romina'),    (17, 'Leandro'),  (18, 'Paula'),     (19, 'Cristian');

    DECLARE @Apellidos TABLE (Idx INT PRIMARY KEY, Apellido VARCHAR(50) NOT NULL);
    INSERT INTO @Apellidos (Idx, Apellido) VALUES
    ( 0, 'Alonso'),    ( 1, 'Bianchi'),   ( 2, 'Correa'),     ( 3, 'Delgado'),
    ( 4, 'Escobar'),   ( 5, 'Figueroa'),  ( 6, 'Gómez'),      ( 7, 'Ibarra'),
    ( 8, 'Juárez'),    ( 9, 'Ledesma'),   (10, 'Maldonado'),  (11, 'Núñez'),
    (12, 'Ocampo'),    (13, 'Peralta'),   (14, 'Quinteros'),  (15, 'Ramírez'),
    (16, 'Soria'),     (17, 'Toledo'),    (18, 'Varela'),     (19, 'Zavala'),
    (20, 'Cabral'),    (21, 'Morales'),   (22, 'Vázquez');

    DECLARE @Franjas TABLE (Orden INT PRIMARY KEY, IdTurnoTrabajo INT NOT NULL);
    INSERT INTO @Franjas (Orden, IdTurnoTrabajo) VALUES
    (1, @IdManana),
    (2, @IdTarde),
    (3, @IdNoche),
    (4, @IdIntermedio);

    DECLARE @IdEsp INT;
    DECLARE @EspTag VARCHAR(10);
    DECLARE @CantidadActivos INT;
    DECLARE @Slot INT;
    DECLARE @IdTurnoElegido INT;
    DECLARE @Matricula VARCHAR(20);
    DECLARE @NombreUsuario VARCHAR(50);
    DECLARE @Email VARCHAR(50);
    DECLARE @Telefono VARCHAR(30);
    DECLARE @Nombre VARCHAR(50);
    DECLARE @Apellido VARCHAR(50);
    DECLARE @IdUsuario INT;
    DECLARE @IdMedico INT;

    DECLARE curEspecialidades CURSOR LOCAL FAST_FORWARD FOR
        SELECT E.Id
        FROM dbo.ESPECIALIDADES E
        WHERE E.Activo = 1
          AND (
              SELECT COUNT(DISTINCT M.Id)
              FROM dbo.MEDICOS_ESPECIALIDADES ME
              INNER JOIN dbo.MEDICOS M ON M.Id = ME.IdMedico
              WHERE ME.IdEspecialidad = E.Id AND M.Activo = 1
          ) < 3
        ORDER BY E.Id ASC;

    OPEN curEspecialidades;
    FETCH NEXT FROM curEspecialidades INTO @IdEsp;

    WHILE @@FETCH_STATUS = 0
    BEGIN
        SELECT @CantidadActivos = COUNT(DISTINCT M.Id)
        FROM dbo.MEDICOS_ESPECIALIDADES ME
        INNER JOIN dbo.MEDICOS M ON M.Id = ME.IdMedico
        WHERE ME.IdEspecialidad = @IdEsp AND M.Activo = 1;

        SET @Slot = 1;

        WHILE @CantidadActivos < 3 AND @Slot <= 6
        BEGIN
            SET @EspTag        = CASE WHEN @IdEsp < 1000 THEN RIGHT('000' + CAST(@IdEsp AS VARCHAR(10)), 3) ELSE CAST(@IdEsp AS VARCHAR(10)) END;
            SET @Matricula     = 'MN-E' + @EspTag + '-' + CAST(@Slot AS VARCHAR(2));
            SET @NombreUsuario = 'dr.e' + @EspTag + '.' + CAST(@Slot AS VARCHAR(2));
            SET @Email         = @NombreUsuario + '@clinica.com';
            SET @Telefono      = '11-56' + RIGHT('00' + CAST((@IdEsp % 100) AS VARCHAR(4)), 2) + '-' + RIGHT('0000' + CAST((@IdEsp * 10 + @Slot) AS VARCHAR(6)), 4);

            SELECT @Nombre = Nombre
            FROM @Nombres
            WHERE Idx = ((@IdEsp * 3 + @Slot) % 20);

            SELECT @Apellido = Apellido
            FROM @Apellidos
            WHERE Idx = ((@IdEsp * 5 + @Slot * 7) % 23);

            -- Elegir primero una franja horaria aún no cubierta para esta especialidad.
            SET @IdTurnoElegido = NULL;
            SELECT TOP 1 @IdTurnoElegido = F.IdTurnoTrabajo
            FROM @Franjas F
            WHERE NOT EXISTS (
                SELECT 1
                FROM dbo.MEDICOS_ESPECIALIDADES ME
                INNER JOIN dbo.MEDICOS M ON M.Id = ME.IdMedico
                WHERE ME.IdEspecialidad = @IdEsp
                  AND M.Activo = 1
                  AND M.IdTurnoTrabajo = F.IdTurnoTrabajo
            )
            ORDER BY F.Orden ASC;

            IF @IdTurnoElegido IS NULL
            BEGIN
                SELECT TOP 1 @IdTurnoElegido = F.IdTurnoTrabajo
                FROM @Franjas F
                WHERE F.Orden = ((@Slot - 1) % 4) + 1;
            END

            -- 1) Crear usuario del médico si no existe
            SET @IdUsuario = NULL;
            SELECT TOP 1 @IdUsuario = Id
            FROM dbo.USUARIOS
            WHERE Email = @Email OR NombreUsuario = @NombreUsuario;

            IF @IdUsuario IS NULL
            BEGIN
                INSERT INTO dbo.USUARIOS (Email, Pass, TipoUsuario, NombreUsuario, Activo)
                VALUES (@Email, 'medico123', 3, @NombreUsuario, 1);
                SET @IdUsuario = SCOPE_IDENTITY();
            END

            -- 2) Crear médico si la matrícula no existe
            SET @IdMedico = NULL;
            SELECT TOP 1 @IdMedico = Id
            FROM dbo.MEDICOS
            WHERE Matricula = @Matricula;

            IF @IdMedico IS NULL
            BEGIN
                IF @IdUsuario IS NOT NULL AND EXISTS (SELECT 1 FROM dbo.MEDICOS WHERE IdUsuario = @IdUsuario)
                    SET @IdUsuario = NULL;

                INSERT INTO dbo.MEDICOS (Nombre, Apellido, Matricula, Email, Telefono, IdTurnoTrabajo, IdUsuario, Activo)
                VALUES (@Nombre, @Apellido, @Matricula, @Email, @Telefono, @IdTurnoElegido, @IdUsuario, 1);
                SET @IdMedico = SCOPE_IDENTITY();
            END
            ELSE
            BEGIN
                -- Si el médico existía pero estaba inactivo, se mantiene la idempotencia sin duplicar.
                UPDATE dbo.MEDICOS SET Activo = 1 WHERE Id = @IdMedico AND Activo = 0;
            END

            -- 3) Vincular médico con la especialidad si aún no existe el vínculo
            IF @IdMedico IS NOT NULL
               AND NOT EXISTS (
                   SELECT 1
                   FROM dbo.MEDICOS_ESPECIALIDADES
                   WHERE IdMedico = @IdMedico AND IdEspecialidad = @IdEsp
               )
            BEGIN
                INSERT INTO dbo.MEDICOS_ESPECIALIDADES (IdMedico, IdEspecialidad)
                VALUES (@IdMedico, @IdEsp);
            END

            SELECT @CantidadActivos = COUNT(DISTINCT M.Id)
            FROM dbo.MEDICOS_ESPECIALIDADES ME
            INNER JOIN dbo.MEDICOS M ON M.Id = ME.IdMedico
            WHERE ME.IdEspecialidad = @IdEsp AND M.Activo = 1;

            SET @Slot = @Slot + 1;
        END

        FETCH NEXT FROM curEspecialidades INTO @IdEsp;
    END

    CLOSE curEspecialidades;
    DEALLOCATE curEspecialidades;
END
GO
