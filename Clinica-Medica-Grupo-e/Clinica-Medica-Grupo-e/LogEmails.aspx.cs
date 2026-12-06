using dominio;
using negocio;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.UI;

namespace Clinica_Medica_Grupo_e
{
    public partial class LogEmails : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Usuario"] == null)
            {
                Session["MensajeLogin"] = "Debés iniciar sesión para acceder al sistema.";
                Response.Redirect("~/Login.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            Usuario usuario = (Usuario)Session["Usuario"];
            if (usuario.TipoUsuario != TipoUsuario.Admin && usuario.TipoUsuario != TipoUsuario.Recepcionista)
            {
                Response.Redirect("~/Login.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            if (!IsPostBack)
            {
                if (!string.IsNullOrWhiteSpace(usuario.Email))
                    txtEmailPrueba.Text = usuario.Email;
                else
                    txtEmailPrueba.Text = "prueba@clinicamedica.com";

                CargarConfiguracionSmtp();
                CargarHistorial();
            }
        }

        private void CargarConfiguracionSmtp()
        {
            string host = ConfigurationManager.AppSettings["SmtpHost"];
            string port = ConfigurationManager.AppSettings["SmtpPort"];
            string ssl = ConfigurationManager.AppSettings["SmtpEnableSsl"];
            string user = ConfigurationManager.AppSettings["SmtpUser"];
            string pass = ConfigurationManager.AppSettings["SmtpPass"];
            string from = ConfigurationManager.AppSettings["SmtpFrom"];

            lblSmtpHost.Text = string.IsNullOrWhiteSpace(host) ? "(no configurado)" : host;
            lblSmtpPort.Text = string.IsNullOrWhiteSpace(port) ? "(no configurado)" : port;
            lblSmtpSsl.Text = string.IsNullOrWhiteSpace(ssl) ? "true" : ssl;
            lblSmtpFrom.Text = string.IsNullOrWhiteSpace(from) ? "(no configurado)" : from;
            lblSmtpUser.Text = string.IsNullOrWhiteSpace(user)
                ? "(vacío - revisar AppSettingsSecrets.config)"
                : EmailLogger.Enmascarar(user) + (string.IsNullOrWhiteSpace(pass) ? " (falta password)" : " (pass OK)");
        }

        private void CargarHistorial()
        {
            List<RegistroEnvioEmail> todos = EmailLogger.ListarHistorial(200);

            lblTotal.Text = todos.Count.ToString();
            lblEnviados.Text = todos.Count(r => r.Estado == "ENVIADO").ToString();
            lblErrores.Text = todos.Count(r => r.Estado == "ERROR").ToString();
            lblOmitidos.Text = todos.Count(r => r.Estado == "OMITIDO").ToString();

            string estado = ddlFiltroEstado.SelectedValue;
            string busqueda = txtBuscarLog.Text.Trim();

            IEnumerable<RegistroEnvioEmail> filtrados = todos;
            if (!string.IsNullOrEmpty(estado))
                filtrados = filtrados.Where(r => string.Equals(r.Estado, estado, StringComparison.OrdinalIgnoreCase));

            if (!string.IsNullOrEmpty(busqueda))
            {
                filtrados = filtrados.Where(r =>
                    Contiene(r.Destinatario, busqueda) ||
                    Contiene(r.Tipo, busqueda) ||
                    Contiene(r.Asunto, busqueda) ||
                    Contiene(r.Detalle, busqueda));
            }

            var filas = filtrados.Select(r => new
            {
                FechaTexto = r.Fecha == DateTime.MinValue ? "-" : r.Fecha.ToString("dd/MM/yyyy HH:mm:ss"),
                r.Estado,
                BadgeCss = ObtenerBadgeCss(r.Estado),
                Icono = ObtenerIcono(r.Estado),
                r.Tipo,
                r.Destinatario,
                r.Asunto,
                r.Detalle
            }).ToList();

            rptHistorial.DataSource = filas;
            rptHistorial.DataBind();
            pnlSinRegistros.Visible = filas.Count == 0;

            string logCrudo = EmailLogger.LeerLogTecnico(80);
            litLogTecnico.Text = string.IsNullOrWhiteSpace(logCrudo)
                ? "Todavía no se generó ningún registro en App_Data/email.log."
                : HttpUtility.HtmlEncode(logCrudo);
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
                MostrarResultadoPrueba(false, "Ingresá un correo electrónico de destino para enviar la prueba.");
                return;
            }

            try
            {
                new EmailNegocio().EnviarCorreoPrueba(destino);
                MostrarResultadoPrueba(true, "Correo de prueba enviado correctamente a " + destino + ". Revisá tu bandeja de Mailtrap.");
            }
            catch (Exception ex)
            {
                MostrarResultadoPrueba(false, "No se pudo enviar el correo de prueba: " + EmailLogger.FormatearResumenError(ex));
            }

            CargarConfiguracionSmtp();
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
            CargarConfiguracionSmtp();
            CargarHistorial();
        }

        protected void btnLimpiarLog_Click(object sender, EventArgs e)
        {
            EmailLogger.LimpiarHistorial();
            MostrarResultadoPrueba(true, "Se limpió el historial de logs de emails.");
            CargarHistorial();
        }
    }
}

