# Clínica Médica — Sistema de Gestión de Turnos

> Documentación completa en el [README principal del repositorio](../README.md).

## Inicio Rápido
1. Abrir `Clinica-Medica-Grupo-e.slnx` en **Visual Studio 2022** (.NET Framework 4.8).
2. Verificar la cadena de conexión `cadenaConexion` en `Clinica-Medica-Grupo-e/Web.config` y crear la base vacía `CLINICA_DB` en SQL Server (`CREATE DATABASE CLINICA_DB;`).
3. Presionar **F5**: `InicializadorBD.AsegurarEstructura()` crea las tablas, aplica `MIGRACION_ESTRUCTURA.sql`, instala los procedimientos almacenados y ejecuta el seed idempotente `SEED_DATOS_PRUEBA.sql` (4 franjas horarias de 08:00 a 22:00, usuarios de todos los roles y ≥ 3 médicos activos por especialidad).

## Credenciales de Prueba Rápidas
- **Admin:** `admin@clinica.com` / `admin` · `admin2` / `admin123`
- **Recepcionista:** `recepcion@clinica.com` / `recep` · `recepcion3` / `recep123`
- **Médico:** `house@clinica.com` / `medico` · `favaloro` / `medico123` · `medico.manana` / `medico123` · `medico.tarde` / `medico123` · `medico.noche` / `medico123`

## Scripts SQL (`negocio/script_db/`)
- `CREAR_TABLAS.sql` — Esquema base de tablas
- `MIGRACION_ESTRUCTURA.sql` — Migración idempotente de columnas, índices, `ATENCIONES` y SPs *(embebido en `InicializadorBD`)*
- `STORED_PROCEDURES.sql` — Procedimientos almacenados centralizados
- `DATOS_PRUEBA.sql` — Catálogo extendido de prueba (50 especialidades, pacientes, turnos, obras sociales)
- `SEED_DATOS_PRUEBA.sql` — Seed idempotente de franjas horarias, usuarios y ≥ 3 médicos por especialidad *(embebido en `InicializadorBD`)*
