using dominio;
using negocio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;

namespace Clinica_Medica_Grupo_e
{
    public partial class LogEmails : Page
    {
        private class FilaNotificacion
        {
            public string FechaTexto { get; set; }
            public string EstadoCodigo { get; set; }
            public string EstadoTexto { get; set; }
            public string BadgeCss { get; set; }
            public string Icono { get; set; }
            public string TipoTexto { get; set; }
            public string DestinatarioTexto { get; set; }
            public string ReferenciaTexto { get; set; }
            public string DetalleTexto { get; set; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Seguridad.RequiereAdmin(this))
                return;

            Usuario usuario = Seguridad.UsuarioActual(this);

            if (!IsPostBack)
            {
                txtEmailPrueba.Text = (usuario != null && !string.IsNullOrWhiteSpace(usuario.Email))
                    ? usuario.Email
                    : "admin@clinica.com";

                CargarHistorial();
            }
        }

        private void CargarHistorial()
        {
            List<RegistroEnvioEmail> todos = EmailLogger.ListarHistorial(200);

            lblTotal.Text = todos.Count.ToString();
            lblEnviados.Text = todos.Count(r => r.Estado == "ENVIADO").ToString();
            lblErrores.Text = todos.Count(r => r.Estado == "ERROR").ToString();
            lblOmitidos.Text = todos.Count(r => r.Estado == "OMITIDO").ToString();

            List<FilaNotificacion> filas = todos.Select(ArmarFilaNegocio).ToList();

            string estado = ddlFiltroEstado.SelectedValue;
            string busqueda = txtBuscarLog.Text.Trim();

            IEnumerable<FilaNotificacion> filtradas = filas;
            if (!string.IsNullOrEmpty(estado))
                filtradas = filtradas.Where(f => string.Equals(f.EstadoCodigo, estado, StringComparison.OrdinalIgnoreCase));

            if (!string.IsNullOrEmpty(busqueda))
            {
                filtradas = filtradas.Where(f =>
                    Contiene(f.DestinatarioTexto, busqueda) ||
                    Contiene(f.TipoTexto, busqueda) ||
                    Contiene(f.ReferenciaTexto, busqueda) ||
                    Contiene(f.DetalleTexto, busqueda));
            }

            List<FilaNotificacion> resultado = filtradas.ToList();
            rptHistorial.DataSource = resultado;
            rptHistorial.DataBind();
            pnlSinRegistros.Visible = resultado.Count == 0;
        }

        private static FilaNotificacion ArmarFilaNegocio(RegistroEnvioEmail r)
        {
            string referencia;
            string detalleCrudo;
            SepararReferenciaYDetalle(r.Tipo, r.Detalle, out referencia, out detalleCrudo);

            return new FilaNotificacion
            {
                FechaTexto = r.Fecha == DateTime.MinValue ? "-" : r.Fecha.ToString("dd/MM/yyyy HH:mm"),
                EstadoCodigo = r.Estado,
                EstadoTexto = FormatearEstado(r.Estado),
                BadgeCss = ObtenerBadgeCss(r.Estado),
                Icono = ObtenerIcono(r.Estado),
                TipoTexto = FormatearTipoNotificacion(r.Tipo),
                DestinatarioTexto = (string.IsNullOrWhiteSpace(r.Destinatario) || r.Destinatario == "-")
                    ? "Sin correo registrado"
                    : r.Destinatario,
                ReferenciaTexto = referencia,
                DetalleTexto = FormatearDetalleLegible(r.Estado, r.Tipo, detalleCrudo)
            };
        }

        private static void SepararReferenciaYDetalle(string tipo, string detalle, out string referencia, out string restoDetalle)
        {
            referencia = "-";
            restoDetalle = detalle ?? string.Empty;

            if (string.IsNullOrWhiteSpace(detalle) || detalle == "-")
            {
                if (Contiene(tipo, "Prueba"))
                    referencia = "Verificación manual";
                return;
            }

            int sep = detalle.IndexOf("||", StringComparison.Ordinal);
            if (sep >= 0)
            {
                string posibleRef = detalle.Substring(0, sep).Trim();
                if (!string.IsNullOrEmpty(posibleRef))
                    referencia = posibleRef;
                restoDetalle = detalle.Substring(sep + 2).Trim();
                return;
            }

            if (detalle.StartsWith("Turno #", StringComparison.OrdinalIgnoreCase) ||
                detalle.StartsWith("Paciente:", StringComparison.OrdinalIgnoreCase) ||
                detalle.StartsWith("Usuario:", StringComparison.OrdinalIgnoreCase))
            {
                referencia = detalle.Trim();
                restoDetalle = string.Empty;
                return;
            }

            if (Contiene(tipo, "Prueba"))
                referencia = "Verificación manual";
        }

        private static string FormatearEstado(string estado)
        {
            switch (estado)
            {
                case "ENVIADO": return "Enviado";
                case "ERROR": return "No enviado";
                case "OMITIDO": return "Sin correo";
                default: return "Registrado";
            }
        }

        private static string FormatearTipoNotificacion(string tipo)
        {
            if (string.IsNullOrWhiteSpace(tipo))
                return "Notificación";

            switch (tipo.Trim())
            {
                case "Turno - Confirmacion": return "Confirmación de turno";
                case "Turno - Reprogramacion": return "Reprogramación de turno";
                case "Turno - Cancelacion": return "Cancelación de turno";
                case "Turno - Recordatorio": return "Recordatorio de turno";
                case "Paciente - Alta": return "Alta de paciente";
                case "Paciente - Modificacion": return "Actualización de paciente";
                case "Paciente - Baja": return "Baja de paciente";
                case "Alta Usuario (Admin)": return "Alta de usuario (Administrador)";
                case "Alta Usuario (Recepcionista)": return "Alta de usuario (Recepción)";
                case "Alta Usuario (Medico)": return "Alta de usuario (Médico)";
                case "Alta Usuario": return "Alta de usuario";
                case "Recuperar Contraseña": return "Recuperación de contraseña";
                case "Prueba SMTP":
                case "Prueba": return "Correo de prueba";
                default: return tipo;
            }
        }

        private static string FormatearDetalleLegible(string estado, string tipo, string detalleCrudo)
        {
            if (estado == "ENVIADO")
            {
                if (Contiene(tipo, "Prueba"))
                    return "Correo de verificación enviado correctamente.";
                return "Notificación enviada al destinatario.";
            }

            if (estado == "OMITIDO")
            {
                return "No se envió el aviso porque la ficha no tiene un correo electrónico cargado.";
            }

            return HumanizarErrorParaAdministracion(detalleCrudo);
        }

        private static string HumanizarErrorParaAdministracion(string textoError)
        {
            if (string.IsNullOrWhiteSpace(textoError))
                return "No se pudo enviar el correo. Intente nuevamente más tarde.";

            if (Contiene(textoError, "Falta configurar") || Contiene(textoError, "ConfigurationErrors"))
                return "El servicio de correo de la clínica aún no tiene configuradas sus credenciales.";

            if (Contiene(textoError, "535") || Contiene(textoError, "Authentication") ||
                Contiene(textoError, "autenticaci") || Contiene(textoError, "credentials") ||
                Contiene(textoError, "5.7."))
                return "El servicio de correo rechazó el acceso. Revise la cuenta de envío configurada.";

            if (Contiene(textoError, "Too many") || Contiene(textoError, "limit") || Contiene(textoError, "quota"))
                return "Se alcanzó el límite temporal de envíos del servicio de correo. Intente en unos minutos.";

            if (Contiene(textoError, "timed out") || Contiene(textoError, "tiempo de espera") || Contiene(textoError, "timeout"))
                return "El servicio de correo demoró demasiado en responder. Intente nuevamente.";

            if (Contiene(textoError, "No se puede resolver") || Contiene(textoError, "Unable to connect") ||
                Contiene(textoError, "conexi") || Contiene(textoError, "network") || Contiene(textoError, "WebException"))
                return "No se pudo conectar con el servicio de correo. Verifique la conexión a internet.";

            if (Contiene(textoError, "FormatException") || Contiene(textoError, "formato") ||
                Contiene(textoError, "invalid address") || Contiene(textoError, "MailboxUnavailable"))
                return "La dirección de correo electrónico del destinatario no tiene un formato válido.";

            if (Contiene(textoError, "FileNotFound") || Contiene(textoError, "DirectoryNotFound") || Contiene(textoError, "Plantillas"))
                return "No se encontró la plantilla del mensaje para armar la notificación.";

            return "No se pudo entregar el correo por un inconveniente temporal en el servicio de envíos.";
        }

        private static bool Contiene(string texto, string busqueda)
        {
            return !string.IsNullOrEmpty(texto) &&
                   texto.IndexOf(busqueda, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private static string ObtenerBadgeCss(string estado)
        {
            switch (estado)
            {
                case "ENVIADO": return "email-log-badge-ok";
                case "ERROR": return "email-log-badge-err";
                default: return "email-log-badge-skip";
            }
        }

        private static string ObtenerIcono(string estado)
        {
            switch (estado)
            {
                case "ENVIADO": return "check_circle";
                case "ERROR": return "error";
                default: return "info";
            }
        }

        protected void btnEnviarPrueba_Click(object sender, EventArgs e)
        {
            string destino = txtEmailPrueba.Text.Trim();
            if (string.IsNullOrWhiteSpace(destino))
            {
                MostrarResultadoPrueba(false, "Ingresá una dirección de correo electrónico para enviar la prueba.");
                return;
            }

            try
            {
                new EmailNegocio().EnviarCorreoPrueba(destino);
                MostrarResultadoPrueba(true, "El correo de prueba se envió correctamente a " + destino + ".");
            }
            catch (Exception ex)
            {
                MostrarResultadoPrueba(false,
                    "No se pudo enviar el correo de prueba. " + HumanizarErrorParaAdministracion(EmailLogger.FormatearResumenError(ex)));
            }

            CargarHistorial();
        }

        private void MostrarResultadoPrueba(bool ok, string mensaje)
        {
            pnlResultadoPrueba.Visible = true;
            pnlResultadoPrueba.CssClass = ok
                ? "alert alert-success d-flex align-items-center gap-2 mb-4"
                : "alert alert-danger d-flex align-items-center gap-2 mb-4";
            litIconoPrueba.Text = ok ? "mark_email_read" : "error";
            lblResultadoPrueba.Text = HttpUtility.HtmlEncode(mensaje);
        }

        protected void Filtros_Changed(object sender, EventArgs e)
        {
            pnlResultadoPrueba.Visible = false;
            CargarHistorial();
        }

        protected void btnActualizar_Click(object sender, EventArgs e)
        {
            pnlResultadoPrueba.Visible = false;
            CargarHistorial();
        }

        protected void btnLimpiarLog_Click(object sender, EventArgs e)
        {
            EmailLogger.LimpiarHistorial();
            MostrarResultadoPrueba(true, "Se limpió el historial de notificaciones.");
            CargarHistorial();
        }
    }
}
