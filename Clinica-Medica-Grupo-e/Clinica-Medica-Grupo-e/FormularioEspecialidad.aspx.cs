using System;
using System.Collections.Generic;
using System.Web.UI;
using dominio;
using negocio;

namespace Clinica_Medica_Grupo_e
{
    public partial class FormularioEspecialidad : Page
    {
        public bool ConfirmaEliminacion
        {
            get { return ViewState["FormularioEspecialidad_ConfirmaEliminacion"] != null && (bool)ViewState["FormularioEspecialidad_ConfirmaEliminacion"]; }
            set { ViewState["FormularioEspecialidad_ConfirmaEliminacion"] = value; }
        }

        private int IdEspecialidadQueryString
        {
            get
            {
                int id;
                return int.TryParse(Request.QueryString["id"], out id) && id > 0 ? id : 0;
            }
        }

        public bool EsModificacion
        {
            get { return IdEspecialidadQueryString > 0; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Seguridad.RequiereAdmin(this))
                return;

            lblErrorValidacion.Visible = false;

            if (Request.QueryString["id"] != null && IdEspecialidadQueryString <= 0)
            {
                Seguridad.RedirigirSeguro(this, "~/EspecialidadesLista.aspx");
                return;
            }

            if (!IsPostBack)
            {
                ConfirmaEliminacion = false;

                if (EsModificacion)
                {
                    lblTitulo.Text = "Modificar Especialidad";
                    EspecialidadNegocio negocio = new EspecialidadNegocio();

                    try
                    {
                        Especialidad seleccionada = negocio.buscarPorId(IdEspecialidadQueryString);
                        if (seleccionada != null)
                        {
                            txtDescripcion.Text = seleccionada.Descripcion;
                        }
                        else
                        {
                            Seguridad.RedirigirSeguro(this, "~/EspecialidadesLista.aspx");
                            return;
                        }
                    }
                    catch (Exception ex)
                    {
                        Session.Add("error", ex.ToString());
                        Seguridad.RedirigirSeguro(this, "~/Error.aspx");
                        return;
                    }
                }
                else
                {
                    lblTitulo.Text = "Nueva Especialidad";
                }
            }
        }

        protected void btnAceptar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDescripcion.Text))
            {
                lblErrorValidacion.Text = "La descripción de la especialidad es obligatoria.";
                lblErrorValidacion.Visible = true;
                txtDescripcion.Focus();
                return;
            }

            if (Request.QueryString["id"] != null && IdEspecialidadQueryString <= 0)
            {
                Seguridad.RedirigirSeguro(this, "~/EspecialidadesLista.aspx");
                return;
            }

            string descripcion = txtDescripcion.Text.Trim();
            int id = IdEspecialidadQueryString;

            EspecialidadNegocio negocio = new EspecialidadNegocio();

            if (id > 0 && negocio.buscarPorId(id) == null)
            {
                Seguridad.RedirigirSeguro(this, "~/EspecialidadesLista.aspx");
                return;
            }

            if (negocio.existe(descripcion, id))
            {
                lblErrorValidacion.Text = string.Format("La especialidad \"{0}\" ya se encuentra registrada en el sistema. Ingrese una diferente.", descripcion);
                lblErrorValidacion.Visible = true;
                txtDescripcion.Focus();
                return;
            }

            Especialidad especialidad = new Especialidad();

            try
            {
                especialidad.Descripcion = descripcion;

                if (id > 0)
                {
                    especialidad.Id = id;
                    negocio.modificar(especialidad);
                }
                else
                {
                    negocio.agregar(especialidad);
                }

                Seguridad.RedirigirSeguro(this, "~/EspecialidadesLista.aspx");
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("Ya existe") || ex.Message.Contains("duplicada") || ex.Message.Contains("UNIQUE"))
                {
                    lblErrorValidacion.Text = string.Format("La especialidad \"{0}\" ya se encuentra registrada.", descripcion);
                    lblErrorValidacion.Visible = true;
                    txtDescripcion.Focus();
                    return;
                }

                Session.Add("error", ex.ToString());
                Seguridad.RedirigirSeguro(this, "~/Error.aspx");
            }
        }

        protected void btnEliminar_Click(object sender, EventArgs e)
        {
            ConfirmaEliminacion = true;
        }

        protected void chkConfirmarEliminar_CheckedChanged(object sender, EventArgs e)
        {
            btnConfirmarEliminar.Enabled = chkConfirmarEliminar.Checked;
        }

        protected void btnConfirmarEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (chkConfirmarEliminar.Checked)
                {
                    int id = IdEspecialidadQueryString;
                    EspecialidadNegocio negocio = new EspecialidadNegocio();

                    if (id <= 0 || negocio.buscarPorId(id) == null)
                    {
                        Seguridad.RedirigirSeguro(this, "~/EspecialidadesLista.aspx");
                        return;
                    }

                    negocio.eliminar(id);
                    Seguridad.RedirigirSeguro(this, "~/EspecialidadesLista.aspx");
                }
            }
            catch (Exception ex)
            {
                Session.Add("error", ex.ToString());
                Seguridad.RedirigirSeguro(this, "~/Error.aspx");
            }
        }
    }
}

