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
            if (string.IsNullOrWhiteSpace(paciente.Email))
                return string.Empty;   // Sin correo, no hay a quién avisar

            PlantillaUsuarioNegocio plantilla = new PlantillaUsuarioNegocio(motivo, paciente);
            string cuerpo = plantilla.ProcesarPlantilla();

            EmailService email = new EmailService();
            email.armarCorreo(paciente.Email, plantilla.ObtenerAsunto(), cuerpo);
            email.enviarEmail();
            return paciente.Email;
        }

        public string EnviarCorreoAltaUsuario(Usuario usuario, string contrasenaInicial, string urlIngreso, Medico medicoAsociado = null)
        {
            if (usuario == null || string.IsNullOrWhiteSpace(usuario.Email))
                return string.Empty;

            PlantillaAltaUsuarioNegocio plantilla = new PlantillaAltaUsuarioNegocio(usuario, contrasenaInicial, urlIngreso, medicoAsociado);
            string cuerpo = plantilla.ProcesarPlantilla();

            EmailService email = new EmailService();
            email.armarCorreo(usuario.Email, plantilla.ObtenerAsunto(), cuerpo);
            email.enviarEmail();
            return usuario.Email;
        }

        public string EnviarCorreo(Turno turno, string asuntoEmail,
            DateTime? fechaAnterior = null, int? horaAnterior = null, string motivoDetalle = null)
        {
            string resultado = string.Empty;
            EmailService email = new EmailService();
            PlantillasNegocio plNegocio = new PlantillasNegocio(asuntoEmail, turno, fechaAnterior, horaAnterior, motivoDetalle);
            string cuerpo = plNegocio.ProcesarPlantilla();
            string asunto = string.IsNullOrWhiteSpace(this.asuntoEmail) ? ObtenerAsunto(asuntoEmail) : this.asuntoEmail;
            string destino = string.IsNullOrWhiteSpace(turno.Paciente.Email) ? dirEmail : turno.Paciente.Email;

            if (cuerpo != null)
            {
                email.armarCorreo(destino, asunto, cuerpo);
                email.enviarEmail();
                resultado = destino;
            }

            return resultado;
        }


    }
}
