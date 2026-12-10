# Clínica Médica — Sistema de Gestión de Turnos (Grupo E)

Trabajo Práctico Cuatrimestral — **Programación III (UTN)**  
Aplicación web para la administración integral de una clínica médica: padrón de pacientes, profesionales, especialidades, turnos de trabajo, obras sociales y planes, gestión de turnos (alta, reprogramación, cancelación y atención clínica), usuarios/roles, estadísticas y notificaciones por correo electrónico.

---

## Stack Tecnológico y Arquitectura en 3 Capas

- **Backend / Plataforma:** C#, .NET Framework 4.8, ASP.NET Web Forms, ADO.NET (`System.Data.SqlClient`)
- **Base de Datos:** Microsoft SQL Server (Stored Procedures + consultas parametrizadas)
- **Frontend:** Web Forms (`.aspx` / Master Pages), Bootstrap 5, JavaScript, `UpdatePanel` / `GridView` / `Repeater`
- **Correo electrónico:** `System.Net.Mail` (`SmtpClient`) con plantillas HTML y configuración desacoplada por archivo de secretos (compatible con MailTrap / SMTP real)

```text
Clinica-Medica-Grupo-e/
├── dominio/                          # Entidades del modelo de dominio (Paciente, Medico, Turno, Atencion, Usuario, etc.)
├── negocio/                          # Reglas de negocio, ADO.NET y scripts SQL
│   ├── AccesoDatos.cs                # Conexión, comandos, parámetros seguros (valor ?? DBNull.Value)
│   ├── ValidacionNegocio.cs          # Guardas y validaciones defensivas reutilizables
│   ├── InicializadorBD.cs            # Inicialización automática de tablas, SPs, migración y seed al arrancar
│   ├── *Negocio.cs                   # Paciente, Medico, Turno, Atencion, Especialidad, Usuario, ObraSocial, Plan, TurnoTrabajo
│   ├── EmailService.cs / EmailNegocio.cs / EmailLogger.cs
│   └── script_db/
│       ├── CREAR_TABLAS.sql          # Creación de BD y tablas base
│       ├── MIGRACION_ESTRUCTURA.sql  # Migración idempotente de columnas, índices, ATENCIONES y SPs (embebido)
│       ├── STORED_PROCEDURES.sql     # Procedimientos almacenados centralizados
│       ├── DATOS_PRUEBA.sql          # Catálogo completo de prueba (50 especialidades, pacientes, turnos, obras sociales)
│       └── SEED_DATOS_PRUEBA.sql     # Seed idempotente de horarios, usuarios y ≥ 3 médicos por especialidad (embebido)
└── Clinica-Medica-Grupo-e/           # Capa de Presentación (ASP.NET Web Forms)
    ├── Seguridad.cs                  # Control centralizado de sesión, roles, médico actual y redirecciones seguras
    ├── WebHelper.cs                  # Helpers de QueryString (TryParse > 0), consumo de Session y mensajes flash
    ├── AdminRecep.Master             # Layout para Administrador y Recepcionista
    ├── Medico.Master                 # Layout para el Portal Médico
    ├── MasterInicio.Master           # Layout de Login
    ├── Plantillas/                   # Plantillas HTML de correos electrónicos
    └── Scripts/                      # Scripts JS por pantalla
```

---

## Roles del Sistema

| Rol (`TipoUsuario`) | Inicio | Alcance principal |
|---|---|---|
| **Administrador (`1`)** | `InicioAdmin.aspx` | Acceso completo: turnos, pacientes, médicos, especialidades, turnos de trabajo, usuarios/claves, obras sociales/planes, estadísticas y log de emails. |
| **Recepcionista (`2`)** | `InicioAdmin.aspx` | Operación diaria: gestión de turnos (alta, comprobante, reprogramación, cancelación), pacientes, médicos y log de emails. Sin acceso a pantallas administrativas. |
| **Médico (`3`)** | `InicioMedico.aspx` | Portal profesional: agenda diaria (`InicioMedico.aspx`), agenda semanal (`MisTurnos.aspx`), registro de atención clínica / cierre / no asistió (`AtencionTurno.aspx`) y reprogramación de sus propios turnos (`ReprogramarTurno.aspx`). |

---

## Cómo Levantar el Proyecto e Inicializar la Base de Datos

### Opción 1: Inicialización Automática (Recomendada)
1. Abrir `Clinica-Medica-Grupo-e/Clinica-Medica-Grupo-e.slnx` en **Visual Studio 2022**.
2. Verificar la cadena de conexión en `Clinica-Medica-Grupo-e/Clinica-Medica-Grupo-e/Web.config`:
   ```xml
   <add key="cadenaConexion" value="server=.\SQLEXPRESS; database=CLINICA_DB; integrated security=true" />
   ```
   *(Ajustar `server=...` si tu instancia de SQL Server tiene otro nombre).*
3. Crear la base de datos vacía en SQL Server Management Studio (SSMS):
   ```sql
   CREATE DATABASE CLINICA_DB;
   ```
4. Presionar **F5** en Visual Studio.  
   Al iniciar (`Global.asax` → `InicializadorBD.AsegurarEstructura()`), la aplicación crea automáticamente las tablas faltantes, aplica `MIGRACION_ESTRUCTURA.sql`, instala los procedimientos almacenados y ejecuta `SEED_DATOS_PRUEBA.sql` de forma **idempotente** (sin duplicar registros en reinicios posteriores).

### Opción 2: Ejecución Manual por Scripts SQL
Si preferís cargar el catálogo completo de prueba (50 especialidades, pacientes, turnos históricos y obras sociales) desde SSMS o `sqlcmd`, ejecutar en orden sobre `CLINICA_DB`:
1. `negocio/script_db/CREAR_TABLAS.sql`
2. `negocio/script_db/MIGRACION_ESTRUCTURA.sql`
3. `negocio/script_db/STORED_PROCEDURES.sql`
4. `negocio/script_db/DATOS_PRUEBA.sql` *(opcional: agrega historial de pacientes, 50 especialidades y turnos)*
5. `negocio/script_db/SEED_DATOS_PRUEBA.sql` *(re-ejecutable: asegura 4 franjas horarias, usuarios de todos los roles y ≥ 3 médicos activos por especialidad)*

Ejemplo con `sqlcmd`:
```powershell
sqlcmd -S .\SQLEXPRESS -d CLINICA_DB -E -i "Clinica-Medica-Grupo-e\negocio\script_db\SEED_DATOS_PRUEBA.sql"
```

### Configuración Opcional de Correo (SMTP / MailTrap)
Para probar el envío real de notificaciones:
1. Copiar `Clinica-Medica-Grupo-e/Clinica-Medica-Grupo-e/AppSettingsSecrets.example.config` como `AppSettingsSecrets.config` (ignorado por Git).
2. Completar `SmtpHost`, `SmtpPort`, `SmtpEnableSsl`, `SmtpUser`, `SmtpPass` y `SmtpFrom` (por ejemplo con credenciales de MailTrap).
3. Si falla el servidor SMTP, las operaciones principales (altas, modificaciones, cancelaciones) **no se deshacen**: el error queda registrado en `LogEmails.aspx`.

---

## Datos Iniciales de Prueba (`SEED_DATOS_PRUEBA.sql`)

### Credenciales destacadas para testeo rápido
*(En el login se ingresa con **`NombreUsuario`** y **`Pass`**)*

| NombreUsuario | Email | Contraseña | Rol | Médico / Franja asociada |
|---|---|---|---|---|
| `admin@clinica.com` | `admin@clinica.com` | `admin` | Admin | — |
| `admin2` | `admin2@clinica.com` | `admin123` | Admin | — |
| `recepcion@clinica.com` | `recepcion@clinica.com` | `recep` | Recepcionista | — |
| `recepcion2@clinica.com` | `recepcion2@clinica.com` | `recep` | Recepcionista | — |
| `recepcion3` | `recepcion3@clinica.com` | `recep123` | Recepcionista | — |
| `house@clinica.com` | `house@clinica.com` | `medico` | Médico | Dr. Gregory House (`MN-10455`, Mañana 08–14) |
| `favaloro` | `favaloro@clinica.com` | `medico123` | Médico | Dr. René Favaloro (`MN-00001`, Tarde 14–20) |
| `medico.manana` | `medico.manana@clinica.com` | `medico123` | Médico | Dr. Julián Romero (`MN-90001`, Mañana 08–14, Clínica Médica) |
| `medico.tarde` | `medico.tarde@clinica.com` | `medico123` | Médico | Dra. Sofía Méndez (`MN-90002`, Tarde 14–20, Cardiología) |
| `medico.noche` | `medico.noche@clinica.com` | `medico123` | Médico | Dr. Lucas Pereyra (`MN-90003`, Noche 18–22, Pediatría) |
| `dr.e<IdEsp>.<N>` | `dr.e<IdEsp>.<N>@clinica.com` | `medico123` | Médico | Médicos generados para cubrir ≥ 3 por especialidad |

### Franjas horarias cubiertas (`TURNOS_TRABAJO`)
- **Mañana:** 08:00 a 14:00 hs
- **Intermedio:** 11:00 a 17:00 hs
- **Tarde:** 14:00 a 20:00 hs
- **Noche:** 18:00 a 22:00 hs

Cada especialidad activa cuenta automáticamente con **al menos 3 médicos activos** distribuidos en franjas distintas para cubrir todo el día.

---

## Mejoras Técnicas y de Seguridad Implementadas

1. **Control de acceso y roles centralizado (`Seguridad.cs`):**
   - Validación temprana al inicio de `Page_Load` (`RequiereSesion`, `RequiereAdmin`, `RequiereAdminORecep`, `RequiereMedico`) antes de consultar la base de datos o ejecutar lógica de la Master Page.
   - Redirecciones seguras con `Response.Redirect(url, false)` + `CompleteRequest()` (`RedirigirSeguro` / `RedirigirAError`), evitando `ThreadAbortException` y bucles de redirección entre roles.
   - `ReprogramarTurno.aspx` alterna dinámicamente a `Medico.Master` en `Page_PreInit` para el rol `Medico`, verificando pertenencia del turno (`turno.Medico.Id == medicoLogueado.Id`) tanto al cargar como al guardar.
   - Cierre de sesión completo (`ActualizarUltimaConexion` + `Session.Clear()` + `Session.Abandon()`) y visualización del mensaje flash `MensajeLogin` en `Login.aspx`.

2. **Saneamiento de `QueryString` y gestión segura de `Session`/`ViewState` (`WebHelper.cs`):**
   - Eliminación total de `int.Parse(Request.QueryString[...])`: todos los parámetros numéricos se validan con `WebHelper.TryObtenerIdQueryString` (`int.TryParse` + `> 0`) y validación de existencia en BD (más whitelist de `modo` en `FormularioModificarUsuario.aspx`).
   - Blindaje de `CancelarTurno.aspx` persistiendo el `IdTurnoAutorizado` en `ViewState` (firmado por MAC del servidor) y cruzándolo contra `hfIdTurno` para rechazar manipulaciones del DOM.
   - Estado intra-página (`FormularioPaciente`, `FormularioMedico`, `FormularioEspecialidad`, `AtencionTurno`, `ReprogramarTurno`) migrado a `ViewState` con consumo inmediato de claves transitorias (`WebHelper.ConsumirIdSesion`), evitando residuos al salir por el menú y colisiones entre múltiples pestañas.

3. **Capa de negocio defensiva y manejo limpio de excepciones (`ValidacionNegocio.cs` y `AccesoDatos.cs`):**
   - Guardas consistentes en todos los `*Negocio.cs`: IDs `<= 0` devuelven `null` / lista vacía en lecturas sin abrir conexión, y lanzan `ArgumentNullException` / `ArgumentException` claras en escrituras.
   - Protección centralizada contra `null` de C# en `AccesoDatos.setearParametro` (`valor ?? DBNull.Value`) y corrección de lectura `DBNull` en `MedicoNegocio.ListarMedicoSinUsuario`.
   - Eliminación de todos los `throw ex;` y bloques `catch` vacíos en `negocio/`, preservando el *stack trace* original con `throw;` y garantizando el cierre de conexiones en `finally`.
   - Notificaciones por correo desacopladas con `try/catch` propio, registro en `EmailLogger` y liberación de recursos `MailMessage`/`SmtpClient` con `Dispose()` en `finally`.
