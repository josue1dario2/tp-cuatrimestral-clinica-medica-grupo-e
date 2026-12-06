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
            if (paciente == null || string.IsNullOrWhiteSpace(paciente.Email))
            {
                EmailLogger.Info("EmailNegocio.Paciente", "Omitido (" + motivo + "): el paciente no tiene email cargado.");
                EmailLogger.RegistrarEnvio("OMITIDO", tipo, "-", "-", "El paciente no tiene correo electrónico cargado.");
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

                EmailLogger.RegistrarEnvio("ENVIADO", tipo, paciente.Email, asunto,
                    "Paciente: " + paciente.Nombre + " " + paciente.Apellido);
                return paciente.Email;
            }
            catch (Exception ex)
            {
                EmailLogger.Error("EmailNegocio.Paciente",
                    string.Format("Error en EnviarCorreoPaciente ({0}) para {1}.", motivo, paciente.Email), ex);
                EmailLogger.RegistrarEnvio("ERROR", tipo, paciente.Email, asunto,
                    EmailLogger.FormatearResumenError(ex));
                throw;
            }
        }

        public string EnviarCorreoAltaUsuario(Usuario usuario, string contrasenaInicial, string urlIngreso, Medico medicoAsociado = null)
        {
            string tipo = usuario != null ? "Alta Usuario (" + usuario.TipoUsuario + ")" : "Alta Usuario";
            if (usuario == null || string.IsNullOrWhiteSpace(usuario.Email))
            {
                EmailLogger.Info("EmailNegocio.AltaUsuario", "Omitido: el usuario no tiene email cargado.");
                EmailLogger.RegistrarEnvio("OMITIDO", tipo, "-", "-", "El usuario no tiene correo electrónico cargado.");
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

                EmailLogger.RegistrarEnvio("ENVIADO", tipo, usuario.Email, asunto,
                    "Usuario: " + usuario.NombreUsuario);
                return usuario.Email;
            }
            catch (Exception ex)
            {
                EmailLogger.Error("EmailNegocio.AltaUsuario",
                    string.Format("Error en EnviarCorreoAltaUsuario para '{0}' ({1}).", usuario.NombreUsuario, usuario.Email), ex);
                EmailLogger.RegistrarEnvio("ERROR", tipo, usuario.Email, asunto,
                    EmailLogger.FormatearResumenError(ex));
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

                    EmailLogger.RegistrarEnvio("ENVIADO", tipo, destino, asunto,
                        "Turno #" + turno.NumeroTurno + " (" + turno.Fecha.ToString("dd/MM/yyyy") + " " + turno.HoraTexto + ")");
                }
            }
            catch (Exception ex)
            {
                EmailLogger.Error("EmailNegocio.Turno",
                    string.Format("Error en EnviarCorreo ({0}) para turno #{1}.", asuntoEmail, turno.NumeroTurno), ex);
                EmailLogger.RegistrarEnvio("ERROR", tipo, destino, asunto,
                    EmailLogger.FormatearResumenError(ex));
                throw;
            }

            return resultado;
        }

        public void EnviarCorreoPrueba(string emailDestino)
        {
            string destino = string.IsNullOrWhiteSpace(emailDestino) ? dirEmail : emailDestino.Trim();
            string asunto = "Prueba de correo - Clínica Médica";
            string cuerpo = "<div style='font-family:Arial,sans-serif;padding:20px;'>"
                + "<h2 style='color:#0E7C86;'>Prueba de envío SMTP exitosa</h2>"
                + "<p>Este correo confirma que la configuración SMTP de <strong>Clínica Médica</strong> funciona correctamente.</p>"
                + "<p style='color:#64748b;font-size:12px;'>Fecha y hora del servidor: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") + "</p>"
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
