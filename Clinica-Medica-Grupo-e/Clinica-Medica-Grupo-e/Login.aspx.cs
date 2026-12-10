using dominio;
using negocio;
using System;
using System.Web;
using System.Web.UI;

namespace Clinica_Medica_Grupo_e
{
    public partial class Login : System.Web.UI.Page
    {
        private const int MinutosValidezRecuperacion = 30;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string usuarioRecuperado = WebHelper.ConsumirMensajeFlash(this, "UsuarioRecuperado");
                if (!string.IsNullOrWhiteSpace(usuarioRecuperado))
                {
                    txtUsuario.Text = usuarioRecuperado;
                    txtContrasena.Focus();
                }

                string mensajeExito = WebHelper.ConsumirMensajeFlash(this, "MensajeLoginExito");
                if (!string.IsNullOrWhiteSpace(mensajeExito))
                {
                    pnlExito.Visible = true;
                    lblExito.Text = HttpUtility.HtmlEncode(mensajeExito);
                }

                string mensaje = WebHelper.ConsumirMensajeFlash(this, "MensajeLogin");
                if (!string.IsNullOrWhiteSpace(mensaje))
                {
                    pnlError.Visible = true;
                    lblError.Text = mensaje;
                }
            }
        }

        protected void lnkOlvideContrasena_Click(object sender, EventArgs e)
        {
            pnlError.Visible = false;
            pnlExito.Visible = false;

            string identificador = txtUsuario.Text.Trim();
            if (string.IsNullOrWhiteSpace(identificador))
            {
                Seguridad.RedirigirSeguro(this, "~/RecuperarContrasena.aspx");
                return;
            }

            try
            {
                UsuarioNegocio usuarioNegocio = new UsuarioNegocio();
                Usuario usuario = usuarioNegocio.BuscarActivoPorUsuarioOEmail(identificador);

                if (usuario == null || string.IsNullOrWhiteSpace(usuario.Email))
                {
                    EmailLogger.RegistrarEnvio("OMITIDO", "Recuperar Contraseña", identificador, "-",
                        "Usuario: " + identificador + " || No existe un usuario activo con ese dato.");
                    pnlError.Visible = true;
                    lblError.Text = "No encontramos un usuario activo con ese dato. Verificá tu usuario o correo electrónico.";
                    return;
                }

                string token = usuarioNegocio.GenerarTokenRecuperacion(usuario, MinutosValidezRecuperacion);
                string rutaRelativa = ResolveUrl("~/RecuperarContrasena.aspx") + "?token=" + HttpUtility.UrlEncode(token);
                string urlCompleta = new Uri(Request.Url, rutaRelativa).AbsoluteUri;

                new EmailNegocio().EnviarCorreoRecuperacion(usuario, urlCompleta, MinutosValidezRecuperacion);

                pnlExito.Visible = true;
                lblExito.Text = "Te enviamos un correo con el enlace para restablecer tu contraseña.";
            }
            catch (Exception ex)
            {
                EmailLogger.Error("Login.RecuperarContrasena", "No se pudo enviar el correo de recuperación.", ex);
                pnlError.Visible = true;
                lblError.Text = "No se pudo enviar el correo en este momento. Intentá nuevamente en unos instantes.";
            }
        }

        protected void btnIngresar_Click(object sender, EventArgs e)
        {
            pnlExito.Visible = false;
            pnlError.Visible = false;

            UsuarioNegocio negocio = new UsuarioNegocio();
            Usuario usuario;

            try
            {
                usuario = negocio.Login(txtUsuario.Text, txtContrasena.Text);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("Login: fallo al consultar el usuario. " + ex);

                pnlError.Visible = true;
                lblError.Text = "No se pudo verificar el usuario. Intentá de nuevo en unos instantes.";
                return;
            }

            if (usuario == null)
            {
                pnlError.Visible = true;
                lblError.Text = "Usuario o contraseña incorrectos.";
                return;
            }

            usuario.Pass = null;
            Session["Usuario"] = usuario;

            switch (usuario.TipoUsuario)
            {
                case TipoUsuario.Admin:
                case TipoUsuario.Recepcionista:
                    Response.Redirect("InicioAdmin.aspx");
                    break;

                case TipoUsuario.Medico:
                    Response.Redirect("InicioMedico.aspx");
                    break;
            }
        }
    }
}
