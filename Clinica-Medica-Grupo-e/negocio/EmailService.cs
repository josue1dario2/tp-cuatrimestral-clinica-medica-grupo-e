using System;
using System.Configuration;
using System.Net;
using System.Net.Mail;

namespace negocio
{
    public class EmailService
    {
        private MailMessage email;
        private SmtpClient server;
        private string remitente;
        private string host;
        private int puerto;

        public EmailService()
        {
            try
            {
                ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;

                host = ObtenerConfigRequerida("SmtpHost");
                string usuario = ObtenerConfigRequerida("SmtpUser");
                string password = ObtenerConfigRequerida("SmtpPass");
                remitente = ObtenerConfigRequerida("SmtpFrom");

                if (!int.TryParse(ConfigurationManager.AppSettings["SmtpPort"], out puerto))
                    throw new ConfigurationErrorsException("La clave 'SmtpPort' en Web.config debe ser un número entero válido.");

                bool enableSsl;
                if (!bool.TryParse(ConfigurationManager.AppSettings["SmtpEnableSsl"], out enableSsl))
                    enableSsl = true;

                server = new SmtpClient();
                server.Host = host;
                server.Port = puerto;
                server.EnableSsl = enableSsl;
                server.DeliveryMethod = SmtpDeliveryMethod.Network;
                server.UseDefaultCredentials = false;
                server.Credentials = new NetworkCredential(usuario, password);
                server.Timeout = 15000;

                EmailLogger.Info("EmailService.Init",
                    string.Format("SMTP configurado: Host={0}, Port={1}, SSL={2}, User={3}, From={4}",
                        host, puerto, enableSsl, EmailLogger.Enmascarar(usuario), remitente));
            }
            catch (Exception ex)
            {
                EmailLogger.Error("EmailService.Init", "Error al inicializar configuración SMTP.", ex);
                throw;
            }
        }

        private static string ObtenerConfigRequerida(string clave)
        {
            string valor = ConfigurationManager.AppSettings[clave];
            if (string.IsNullOrWhiteSpace(valor))
            {
                throw new ConfigurationErrorsException(
                    "Falta configurar '" + clave + "' en Web.config o AppSettingsSecrets.config.");
            }
            return valor.Trim();
        }

        public void armarCorreo(string emailDestino, string asunto, string cuerpo)
        {
            try
            {
                email = new MailMessage();
                email.From = new MailAddress(remitente);
                email.To.Add(emailDestino);
                email.Subject = asunto;
                email.IsBodyHtml = true;
                email.Body = cuerpo;

                EmailLogger.Info("EmailService.Armar",
                    string.Format("Correo armado: Para={0}, Asunto='{1}', LongitudHTML={2}",
                        emailDestino, asunto, cuerpo != null ? cuerpo.Length : 0));
            }
            catch (Exception ex)
            {
                EmailLogger.Error("EmailService.Armar",
                    string.Format("Error al armar correo para '{0}' con asunto '{1}'.", emailDestino, asunto), ex);
                throw;
            }
        }

        public void enviarEmail()
        {
            string destino = (email != null && email.To.Count > 0) ? email.To[0].Address : "(sin destino)";
            string asunto = email != null ? email.Subject : "(sin asunto)";

            try
            {
                EmailLogger.Info("EmailService.Enviar",
                    string.Format("Enviando correo vía {0}:{1} a {2}...", host, puerto, destino));
                server.Send(email);
                EmailLogger.Info("EmailService.Enviar",
                    string.Format("OK - Correo enviado exitosamente a {0} ('{1}').", destino, asunto));
            }
            catch (Exception ex)
            {
                EmailLogger.Error("EmailService.Enviar",
                    string.Format("FALLO al enviar correo a {0} ('{1}') vía {2}:{3}.", destino, asunto, host, puerto), ex);
                throw;
            }
            finally
            {
                if (email != null)
                    email.Dispose();
                if (server != null)
                    server.Dispose();
            }
        }
    }
}
