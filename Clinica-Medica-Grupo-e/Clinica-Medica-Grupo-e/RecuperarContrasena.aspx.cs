using dominio;
using negocio;
using System;
using System.Web;
using System.Web.UI;

namespace Clinica_Medica_Grupo_e
{
    public partial class RecuperarContrasena : Page
    {
        private const int MinutosValidezEnlace = 30;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string token = (Request.QueryString["token"] ?? string.Empty).Trim();
                if (!string.IsNullOrEmpty(token))
                {
                    InicializarModoRestablecer(token);
                }
            }
        }

        private void InicializarModoRestablecer(string token)
        {
            pnlSolicitar.Visible = false;

            Usuario usuario = new UsuarioNegocio().ValidarTokenRecuperacion(token);
            if (usuario == null)
            {
                pnlRestablecer.Visible = false;
                pnlTokenInvalido.Visible = true;
                return;
            }

            hfToken.Value = token;
            lblUsuarioCuenta.Text = usuario.NombreUsuario;
            pnlRestablecer.Visible = true;
            pnlTokenInvalido.Visible = false;
        }

        protected void btnEnviarEnlace_Click(object sender, EventArgs e)
        {
            OcultarMensajes();

            string identificador = txtIdentificador.Text.Trim();
            if (string.IsNullOrWhiteSpace(identificador))
            {
                MostrarError("Ingresá tu correo electrónico o tu nombre de usuario.");
                return;
            }

            try
            {
                UsuarioNegocio usuarioNegocio = new UsuarioNegocio();
                Usuario usuario = usuarioNegocio.BuscarActivoPorUsuarioOEmail(identificador);

                if (usuario == null || string.IsNullOrWhiteSpace(usuario.Email))
                {
                    EmailLogger.Info("RecuperarContrasena", "Solicitud omitida: no existe un usuario activo para '" + identificador + "'.");
                    MostrarError("No encontramos una cuenta de usuario activa con ese correo o nombre de usuario. Verificá el dato ingresado (recordá que solo usuarios registrados en el sistema poseen cuenta de acceso).");
                    return;
                }

                string token = usuarioNegocio.GenerarTokenRecuperacion(usuario, MinutosValidezEnlace);
                string rutaRelativa = ResolveUrl("~/RecuperarContrasena.aspx") + "?token=" + HttpUtility.UrlEncode(token);
                string urlCompleta = new Uri(Request.Url, rutaRelativa).AbsoluteUri;

                new EmailNegocio().EnviarCorreoRecuperacion(usuario, urlCompleta, MinutosValidezEnlace);

                txtIdentificador.Text = string.Empty;
                MostrarExito("Te enviamos un correo con el enlace para restablecer tu contraseña.");
            }
            catch (Exception ex)
            {
                EmailLogger.Error("RecuperarContrasena", "Fallo al procesar solicitud de recuperación.", ex);
                MostrarError("No pudimos enviar el correo de recuperación en este momento. Intentá nuevamente en unos instantes.");
            }
        }

        protected void btnGuardarContrasena_Click(object sender, EventArgs e)
        {
            OcultarMensajes();

            string token = hfToken.Value;
            string nueva = txtNuevaContrasena.Text;
            string confirmar = txtConfirmarContrasena.Text;

            if (string.IsNullOrWhiteSpace(nueva) || string.IsNullOrWhiteSpace(confirmar))
            {
                MostrarError("Completá ambos campos de contraseña.");
                return;
            }

            if (nueva.Trim().Length < 4)
            {
                MostrarError("La nueva contraseña debe tener al menos 4 caracteres.");
                return;
            }

            if (nueva != confirmar)
            {
                MostrarError("Las contraseñas no coinciden.");
                return;
            }

            try
            {
                Usuario actualizado = new UsuarioNegocio().RestablecerContrasenaConToken(token, nueva);
                if (actualizado == null)
                {
                    pnlRestablecer.Visible = false;
                    pnlTokenInvalido.Visible = true;
                    return;
                }

                Session["UsuarioRecuperado"] = !string.IsNullOrWhiteSpace(actualizado.Email)
                    ? actualizado.Email
                    : actualizado.NombreUsuario;
                Session["MensajeLoginExito"] = "Tu contraseña se actualizó correctamente. Ingresá la contraseña que recién creaste.";
                Seguridad.RedirigirSeguro(this, "~/Login.aspx");
            }
            catch (ArgumentException ex)
            {
                MostrarError(ex.Message);
            }
            catch (Exception ex)
            {
                EmailLogger.Error("RecuperarContrasena", "Fallo al guardar nueva contraseña.", ex);
                MostrarError("No se pudo actualizar la contraseña. Intentá de nuevo en unos instantes.");
            }
        }

        private void OcultarMensajes()
        {
            pnlError.Visible = false;
            pnlExito.Visible = false;
        }

        private void MostrarError(string mensaje)
        {
            pnlExito.Visible = false;
            pnlError.Visible = true;
            lblError.Text = HttpUtility.HtmlEncode(mensaje);
        }

        private void MostrarExito(string mensaje)
        {
            pnlError.Visible = false;
            pnlExito.Visible = true;
            lblExito.Text = HttpUtility.HtmlEncode(mensaje);
        }
    }
}

