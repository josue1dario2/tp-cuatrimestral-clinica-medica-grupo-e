using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using dominio; 
using negocio; 

namespace Clinica_Medica_Grupo_e 
{
    public partial class MedicoMaster : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Seguridad.RequiereMedico(Page))
                return;

            if (!IsPostBack && lblFechaActual != null)
            {
                CultureInfo cultura = new CultureInfo("es-AR");
                lblFechaActual.Text = DateTime.Today.ToString("dddd, d 'de' MMMM", cultura);
            }
        }

        public void MostrarMedico(string nombre, string especialidades)
        {
            if (lblNombreMedico != null)
                lblNombreMedico.Text = nombre;
            if (lblEspecialidadMedico != null)
                lblEspecialidadMedico.Text = especialidades;
        }

        // Cierre de Sesión
        protected void btnLogout_Click(object sender, EventArgs e)
        {
            Usuario usuario = Seguridad.UsuarioActual(Page);
            if (usuario != null)
            {
                try
                {
                    new UsuarioNegocio().ActualizarUltimaConexion(usuario.Id);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Trace.TraceWarning("Medico.Master: no se pudo actualizar última conexión. " + ex.Message);
                }
            }

            Session.Clear();
            Session.Abandon();
            Seguridad.RedirigirSeguro(Page, "~/Login.aspx");
        }
    }
}