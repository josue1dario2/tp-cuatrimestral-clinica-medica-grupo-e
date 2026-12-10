using dominio;
using System;
using System.Configuration;

namespace negocio
{
    public class EmailNegocio
    {
        private string dirEmail;
        private string asuntoEmail;

        public EmailNegocio()
        {
            string fallback = ConfigurationManager.AppSettings["EmailAdminFallback"];
            dirEmail = string.IsNullOrWhiteSpace(fallback) ? "admin@clinicamedica.com" : fallback.Trim();
        }

        public EmailNegocio(String asuntoEmail) : this()
        {
            this.asuntoEmail = ObtenerAsunto(asuntoEmail);
        }

        private string ObtenerAsunto(string motivo)
        {
            switch (motivo)
            {
                case "Confirmacion":
                    return "Nuevo turno en Clinica Médica";

                case "Cancelacion":
                    return "Cancelación de turno";

                case "Recordatorio":
                    return "Recordatorio de turno";

                case "Reprogramacion":
                    return "Reprogramación de turno";

                default:
                    throw new ArgumentException("Motivo no válido.");
            }
        }

        public string EnviarCorreoPaciente(Paciente paciente, MotivoNotificacionPaciente motivo)
        {
            string tipo = "Paciente - " + motivo;
            string referenciaPaciente = (paciente != null && (!string.IsNullOrWhiteSpace(paciente.Nombre) || !string.IsNullOrWhiteSpace(paciente.Apellido)))
                ? "Paciente: " + ((paciente.Nombre ?? "") + " " + (paciente.Apellido ?? "")).Trim()
                : "Paciente";

            if (paciente == null || string.IsNullOrWhiteSpace(paciente.Email))
            {
                EmailLogger.Info("EmailNegocio.Paciente", "Omitido (" + motivo + "): el paciente no tiene email cargado.");
                EmailLogger.RegistrarEnvio("OMITIDO", tipo, "-", "-", referenciaPaciente + " || El paciente no tiene correo electrónico cargado.");
                return string.Empty;   
            }

            string asunto = "-";
            try
            {
                EmailLogger.Info("EmailNegocio.Paciente",
                    string.Format("Iniciando envío ({0}) para paciente {1} {2} ({3}).",
                        motivo, paciente.Nombre, paciente.Apellido, paciente.Email));

                PlantillaUsuarioNegocio plantilla = new PlantillaUsuarioNegocio(motivo, paciente);
                asunto = plantilla.ObtenerAsunto();
                string cuerpo = plantilla.ProcesarPlantilla();

                EmailService email = new EmailService();
                email.armarCorreo(paciente.Email, asunto, cuerpo);
                email.enviarEmail();

                EmailLogger.RegistrarEnvio("ENVIADO", tipo, paciente.Email, asunto, referenciaPaciente);
                return paciente.Email;
            }
            catch (Exception ex)
            {
                EmailLogger.Error("EmailNegocio.Paciente",
                    string.Format("Error en EnviarCorreoPaciente ({0}) para {1}.", motivo, paciente.Email), ex);
                EmailLogger.RegistrarEnvio("ERROR", tipo, paciente.Email, asunto,
                    referenciaPaciente + " || " + EmailLogger.FormatearResumenError(ex));
                throw;
            }
        }

        public string EnviarCorreoAltaUsuario(Usuario usuario, string contrasenaInicial, string urlIngreso, Medico medicoAsociado = null)
        {
            string tipo = usuario != null ? "Alta Usuario (" + usuario.TipoUsuario + ")" : "Alta Usuario";
            string referenciaUsuario = (usuario != null && !string.IsNullOrWhiteSpace(usuario.NombreUsuario))
                ? "Usuario: " + usuario.NombreUsuario
                : "Usuario";

            if (usuario == null || string.IsNullOrWhiteSpace(usuario.Email))
            {
                EmailLogger.Info("EmailNegocio.AltaUsuario", "Omitido: el usuario no tiene email cargado.");
                EmailLogger.RegistrarEnvio("OMITIDO", tipo, "-", "-", referenciaUsuario + " || El usuario no tiene correo electrónico cargado.");
                return string.Empty;
            }

            string asunto = "-";
            try
            {
                EmailLogger.Info("EmailNegocio.AltaUsuario",
                    string.Format("Iniciando envío de bienvenida para usuario '{0}' ({1}) rol {2}.",
                        usuario.NombreUsuario, usuario.Email, usuario.TipoUsuario));

                PlantillaAltaUsuarioNegocio plantilla = new PlantillaAltaUsuarioNegocio(usuario, contrasenaInicial, urlIngreso, medicoAsociado);
                asunto = plantilla.ObtenerAsunto();
                string cuerpo = plantilla.ProcesarPlantilla();

                EmailService email = new EmailService();
                email.armarCorreo(usuario.Email, asunto, cuerpo);
                email.enviarEmail();

                EmailLogger.RegistrarEnvio("ENVIADO", tipo, usuario.Email, asunto, referenciaUsuario);
                return usuario.Email;
            }
            catch (Exception ex)
            {
                EmailLogger.Error("EmailNegocio.AltaUsuario",
                    string.Format("Error en EnviarCorreoAltaUsuario para '{0}' ({1}).", usuario.NombreUsuario, usuario.Email), ex);
                EmailLogger.RegistrarEnvio("ERROR", tipo, usuario.Email, asunto,
                    referenciaUsuario + " || " + EmailLogger.FormatearResumenError(ex));
                throw;
            }
        }

        public string EnviarCorreo(Turno turno, string asuntoEmail,
            DateTime? fechaAnterior = null, int? horaAnterior = null, string motivoDetalle = null)
        {
            string tipo = "Turno - " + asuntoEmail;
            if (turno == null)
            {
                EmailLogger.Error("EmailNegocio.Turno", "No se puede enviar correo (" + asuntoEmail + "): el objeto Turno es null.");
                EmailLogger.RegistrarEnvio("ERROR", tipo, "-", "-", "El objeto Turno es null.");
                throw new ArgumentNullException("turno");
            }

            string resultado = string.Empty;
            string destino = (turno.Paciente != null && !string.IsNullOrWhiteSpace(turno.Paciente.Email))
                ? turno.Paciente.Email
                : dirEmail;
            string nombrePac = (turno.Paciente != null && (!string.IsNullOrWhiteSpace(turno.Paciente.Nombre) || !string.IsNullOrWhiteSpace(turno.Paciente.Apellido)))
                ? " · " + ((turno.Paciente.Nombre ?? "") + " " + (turno.Paciente.Apellido ?? "")).Trim()
                : string.Empty;
            string referenciaTurno = "Turno #" + turno.NumeroTurno + nombrePac
                + " (" + turno.Fecha.ToString("dd/MM/yyyy") + " " + turno.HoraTexto + ")";
            string asunto = "-";

            try
            {
                asunto = string.IsNullOrWhiteSpace(this.asuntoEmail) ? ObtenerAsunto(asuntoEmail) : this.asuntoEmail;

                EmailLogger.Info("EmailNegocio.Turno",
                    string.Format("Iniciando envío ({0}) para turno #{1}, destino={2}.",
                        asuntoEmail, turno.NumeroTurno, destino));

                PlantillasNegocio plNegocio = new PlantillasNegocio(asuntoEmail, turno, fechaAnterior, horaAnterior, motivoDetalle);
                string cuerpo = plNegocio.ProcesarPlantilla();

                if (cuerpo != null)
                {
                    EmailService email = new EmailService();
                    email.armarCorreo(destino, asunto, cuerpo);
                    email.enviarEmail();
                    resultado = destino;

                    EmailLogger.RegistrarEnvio("ENVIADO", tipo, destino, asunto, referenciaTurno);
                }
            }
            catch (Exception ex)
            {
                EmailLogger.Error("EmailNegocio.Turno",
                    string.Format("Error en EnviarCorreo ({0}) para turno #{1}.", asuntoEmail, turno.NumeroTurno), ex);
                EmailLogger.RegistrarEnvio("ERROR", tipo, destino, asunto,
                    referenciaTurno + " || " + EmailLogger.FormatearResumenError(ex));
                throw;
            }

            return resultado;
        }

        public string EnviarCorreoRecuperacion(Usuario usuario, string urlRecuperacion, int minutosValidez = 30)
        {
            string tipo = "Recuperar Contraseña";
            string referenciaUsuario = (usuario != null && !string.IsNullOrWhiteSpace(usuario.NombreUsuario))
                ? "Usuario: " + usuario.NombreUsuario
                : "Usuario";

            if (usuario == null || string.IsNullOrWhiteSpace(usuario.Email))
            {
                EmailLogger.Info("EmailNegocio.Recuperacion", "Omitido: el usuario no tiene email cargado.");
                EmailLogger.RegistrarEnvio("OMITIDO", tipo, "-", "-", referenciaUsuario + " || El usuario no tiene correo electrónico cargado.");
                return string.Empty;
            }

            string asunto = "-";
            try
            {
                EmailLogger.Info("EmailNegocio.Recuperacion",
                    string.Format("Enviando enlace de recuperación a '{0}' ({1}).", usuario.NombreUsuario, usuario.Email));

                PlantillaRecuperacionNegocio plantilla = new PlantillaRecuperacionNegocio(usuario, urlRecuperacion, minutosValidez);
                asunto = plantilla.ObtenerAsunto();
                string cuerpo = plantilla.ProcesarPlantilla();

                EmailService email = new EmailService();
                email.armarCorreo(usuario.Email, asunto, cuerpo);
                email.enviarEmail();

                EmailLogger.RegistrarEnvio("ENVIADO", tipo, usuario.Email, asunto, referenciaUsuario);
                return usuario.Email;
            }
            catch (Exception ex)
            {
                EmailLogger.Error("EmailNegocio.Recuperacion",
                    string.Format("Error en EnviarCorreoRecuperacion para '{0}' ({1}).", usuario.NombreUsuario, usuario.Email), ex);
                EmailLogger.RegistrarEnvio("ERROR", tipo, usuario.Email, asunto,
                    referenciaUsuario + " || " + EmailLogger.FormatearResumenError(ex));
                throw;
            }
        }

        public void EnviarCorreoPrueba(string emailDestino)
        {
            string destino = string.IsNullOrWhiteSpace(emailDestino) ? dirEmail : emailDestino.Trim();
            string asunto = "Prueba de correo - Clínica Médica";
            string cuerpo = "<div style='font-family:Arial,sans-serif;padding:20px;'>"
                + "<h2 style='color:#0E7C86;'>Prueba de envío de correo exitosa</h2>"
                + "<p>Este mensaje confirma que el envío de notificaciones por correo de <strong>Clínica Médica</strong> funciona con normalidad.</p>"
                + "<p style='color:#64748b;font-size:12px;'>Fecha y hora: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm") + "</p>"
                + "</div>";

            try
            {
                EmailLogger.Info("EmailNegocio.Prueba", "Enviando correo de prueba a " + destino + ".");
                EmailService email = new EmailService();
                email.armarCorreo(destino, asunto, cuerpo);
                email.enviarEmail();
                EmailLogger.RegistrarEnvio("ENVIADO", "Prueba SMTP", destino, asunto, "Correo de diagnóstico enviado correctamente.");
            }
            catch (Exception ex)
            {
                EmailLogger.Error("EmailNegocio.Prueba", "Error al enviar correo de prueba a " + destino + ".", ex);
                EmailLogger.RegistrarEnvio("ERROR", "Prueba SMTP", destino, asunto, EmailLogger.FormatearResumenError(ex));
                throw;
            }
        }


    }
}
