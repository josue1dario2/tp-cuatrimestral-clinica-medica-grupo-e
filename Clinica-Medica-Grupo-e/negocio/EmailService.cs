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

        public EmailService()
        {
            string host = ObtenerConfigRequerida("SmtpHost");
            string usuario = ObtenerConfigRequerida("SmtpUser");
            string password = ObtenerConfigRequerida("SmtpPass");
            remitente = ObtenerConfigRequerida("SmtpFrom");

            int puerto;
            if (!int.TryParse(ConfigurationManager.AppSettings["SmtpPort"], out puerto))
                throw new ConfigurationErrorsException("La clave 'SmtpPort' en Web.config debe ser un número entero válido.");

            bool enableSsl;
            if (!bool.TryParse(ConfigurationManager.AppSettings["SmtpEnableSsl"], out enableSsl))
                enableSsl = true;

            server = new SmtpClient();
            server.Credentials = new NetworkCredential(usuario, password);
            server.EnableSsl = enableSsl;
            server.Port = puerto;
            server.Host = host;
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
            email = new MailMessage();
            email.From = new MailAddress(remitente);
            email.To.Add(emailDestino);
            email.Subject = asunto;
            email.IsBodyHtml = true;
            email.Body = cuerpo;
        }

        public void enviarEmail()
        {
            server.Send(email);
        }
    }
}
