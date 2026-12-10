using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using dominio;
using negocio;

namespace Clinica_Medica_Grupo_e
{
    public partial class FormularioModificarUsuario : System.Web.UI.Page
    {
        private bool TryObtenerParametros(out int id, out string modo)
        {
            id = 0;
            modo = (Request.QueryString["modo"] ?? string.Empty).Trim().ToLowerInvariant();

            if (!int.TryParse(Request.QueryString["id"], out id) || id <= 0)
                return false;

            return modo == "datos" || modo == "password";
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Seguridad.RequiereAdmin(this))
                return;

            int id;
            string modo;
            if (!TryObtenerParametros(out id, out modo))
            {
                Seguridad.RedirigirSeguro(this, "~/GestionUsuariosAdmin.aspx");
                return;
            }

            if (modo == "datos")
            {
                divContraseñas.Visible = false;
            }
            else if (modo == "password")
            {
                divMail.Visible = false;
                divNombreUsuario.Visible = false;
            }

            if (!IsPostBack)
            {
                UsuarioNegocio negocio = new UsuarioNegocio();
                Usuario usuario = negocio.StoredBuscarPorID(id);

                if (usuario == null)
                {
                    Seguridad.RedirigirSeguro(this, "~/GestionUsuariosAdmin.aspx");
                    return;
                }
                else
                {
                    txtNombreUsuario.Text = usuario.NombreUsuario;
                    txtEmail.Text = usuario.Email;
                }
            }
        }

        protected void btnAceptar_Click(object sender, EventArgs e)
        {
            int id;
            string modo;
            if (!TryObtenerParametros(out id, out modo))
            {
                Seguridad.RedirigirSeguro(this, "~/GestionUsuariosAdmin.aspx");
                return;
            }

            UsuarioNegocio negocio = new UsuarioNegocio();

            Usuario modificado = negocio.StoredBuscarPorID(id);

            if (modificado == null)
            {
                Seguridad.RedirigirSeguro(this, "~/GestionUsuariosAdmin.aspx");
                return;
            }

            if (!chkConfirmarCambios.Checked)
            {
                lblErrorValidacion.Text = "Debes confirmar que deseas guardar los cambios";
                lblErrorValidacion.Visible = true;
                return;
            }

            if (modo == "datos")
            {
                if (string.IsNullOrWhiteSpace(txtNombreUsuario.Text) ||
                    string.IsNullOrWhiteSpace(txtEmail.Text))
                {
                    lblErrorValidacion.Text = "El nombre de usuario y el correo electrónico son obligatorios.";
                    lblErrorValidacion.Visible = true;
                    return;
                }

                modificado.NombreUsuario = txtNombreUsuario.Text.Trim();
                modificado.Email = txtEmail.Text.Trim();
            }
            else if (modo == "password")
            {


                if (string.IsNullOrWhiteSpace(txtContraseña.Text) ||
                     string.IsNullOrWhiteSpace(txtConfirmarContraseña.Text))
                {
                    lblErrorValidacion.Text = "Debés completar ambos campos de contraseña.";
                    lblErrorValidacion.Visible = true;
                    return;
                }



                if (txtContraseña.Text != txtConfirmarContraseña.Text)
                {
                    lblErrorValidacion.Text = "Las contraseñas no coinciden.";
                    lblErrorValidacion.Visible = true;
                    return;
                }

                modificado.Pass = txtContraseña.Text;
            }

            try
            {
                negocio.ModificarUsuario(modificado);
            }
            catch (ArgumentException ex)
            {
                lblErrorValidacion.Text = ex.Message;
                lblErrorValidacion.Visible = true;
                return;
            }
            catch (Exception ex)
            {
                lblErrorValidacion.Text = "No se pudo modificar el usuario: " + ex.Message;
                lblErrorValidacion.Visible = true;
                return;
            }

            Seguridad.RedirigirSeguro(this, "~/GestionUsuariosAdmin.aspx");
        }
    }
}