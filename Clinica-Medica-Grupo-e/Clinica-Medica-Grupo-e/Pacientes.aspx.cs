using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using dominio;
using negocio;

namespace Clinica_Medica_Grupo_e
{
    public partial class Pacientes : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Volver al listado termina cualquier edición que haya quedado abierta (por ejemplo, con Cancelar).
                Session.Remove("FormularioPaciente_Id");
                mostrarMensajesPendientes();
                cargarGrilla();
            }
        }

        private void mostrarMensajesPendientes()
        {
            string exito = Session["Pacientes_MensajeExito"] as string;
            if (!string.IsNullOrWhiteSpace(exito))
            {
                lblExito.Text = exito;
                pnlExito.Visible = true;
                Session.Remove("Pacientes_MensajeExito");
            }

            string error = Session["Pacientes_MensajeError"] as string;
            if (!string.IsNullOrWhiteSpace(error))
            {
                lblError.Text = error;
                pnlError.Visible = true;
                Session.Remove("Pacientes_MensajeError");
            }
        }

        private void cargarGrilla()
        {
            PacienteNegocio negocio = new PacienteNegocio();
            try
            {
                List<Paciente> lista = negocio.listar();
                Session["listaPacientes"] = lista;
                aplicarFiltros();
            }
            catch (Exception ex)
            {
                Session.Add("error", ex.ToString());
                Response.Redirect("Error.aspx", false);
            }
        }

        private void aplicarFiltros()
        {
            if (Session["listaPacientes"] != null)
            {
                List<Paciente> lista = (List<Paciente>)Session["listaPacientes"];

                string filtro = txtFiltro.Text.Trim();
                if (!string.IsNullOrEmpty(filtro))
                {
                    lista = lista.FindAll(p =>
                        (!string.IsNullOrEmpty(p.NombreCompleto) && p.NombreCompleto.ToUpper().Contains(filtro.ToUpper())) ||
                        (!string.IsNullOrEmpty(p.Dni) && p.Dni.ToUpper().Contains(filtro.ToUpper())) ||
                        (!string.IsNullOrEmpty(p.Email) && p.Email.ToUpper().Contains(filtro.ToUpper()))
                    );
                }

                dgvPacientes.DataSource = lista;
                dgvPacientes.DataBind();
            }
        }

        protected void dgvPacientes_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            dgvPacientes.PageIndex = e.NewPageIndex;
            aplicarFiltros();
        }

        protected void dgvPacientes_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                // Modificación: el formulario lee el Id de Session.
                Session["FormularioPaciente_Id"] = int.Parse(dgvPacientes.SelectedDataKey.Value.ToString());
                Response.Redirect("FormularioPaciente.aspx", false);
            }
            catch (Exception ex)
            {
                Session.Add("error", ex.ToString());
                Response.Redirect("Error.aspx", false);
            }
        }

        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            dgvPacientes.PageIndex = 0;
            aplicarFiltros();
        }

        protected void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtFiltro.Text = string.Empty;
            dgvPacientes.PageIndex = 0;
            aplicarFiltros();
        }

        protected void btnAgregar_Click(object sender, EventArgs e)
        {
            // Alta: se borra cualquier Id que haya quedado de una edición anterior.
            Session.Remove("FormularioPaciente_Id");
            Response.Redirect("FormularioPaciente.aspx", false);
        }
    }
}
