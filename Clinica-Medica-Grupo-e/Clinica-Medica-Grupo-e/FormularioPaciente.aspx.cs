using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;
using dominio;
using negocio;

namespace Clinica_Medica_Grupo_e
{
    public partial class FormularioPaciente : Page
    {
        public bool ConfirmaEliminacion
        {
            get { return ViewState["FormularioPaciente_ConfirmaEliminacion"] != null && (bool)ViewState["FormularioPaciente_ConfirmaEliminacion"]; }
            set { ViewState["FormularioPaciente_ConfirmaEliminacion"] = value; }
        }

        private int IdPaciente
        {
            get { return ViewState["FormularioPaciente_Id"] == null ? 0 : (int)ViewState["FormularioPaciente_Id"]; }
            set { ViewState["FormularioPaciente_Id"] = value; }
        }

        public bool EsModificacion
        {
            get { return IdPaciente > 0; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Seguridad.RequiereAdminORecep(this))
                return;

            limpiarErrores();
            txtFechaNacimiento.Attributes["max"] = DateTime.Today.ToString("yyyy-MM-dd");

            if (!IsPostBack)
            {
                int idSesion;
                IdPaciente = WebHelper.ConsumirIdSesion(this, "FormularioPaciente_Id", out idSesion) ? idSesion : 0;
                ConfirmaEliminacion = false;

                CargarObrasSociales();

                if (EsModificacion)
                {
                    lblTitulo.Text = "Modificar Paciente";
                    PacienteNegocio negocio = new PacienteNegocio();

                    try
                    {
                        Paciente seleccionado = negocio.buscarPorId(IdPaciente);
                        if (seleccionado != null)
                        {
                            txtNombre.Text = seleccionado.Nombre;
                            txtApellido.Text = seleccionado.Apellido;
                            txtDni.Text = seleccionado.Dni;
                            txtFechaNacimiento.Text = seleccionado.FechaNacimiento.ToString("yyyy-MM-dd");
                            txtEmail.Text = seleccionado.Email ?? string.Empty;
                            txtTelefono.Text = seleccionado.Telefono ?? string.Empty;
                            txtDireccion.Text = seleccionado.Direccion ?? string.Empty;

                            PrecargarCobertura(seleccionado);
                        }
                        else
                        {
                            IdPaciente = 0;
                            Seguridad.RedirigirSeguro(this, "~/Pacientes.aspx");
                            return;
                        }
                    }
                    catch (Exception ex)
                    {
                        Seguridad.RedirigirAError(this, ex);
                        return;
                    }
                }
                else
                {
                    lblTitulo.Text = "Nuevo Paciente";
                    ActualizarVisibilidadCobertura(ObtenerIdObraSocialSeleccionada());
                }
            }
        }

        protected void btnAceptar_Click(object sender, EventArgs e)
        {
            limpiarErrores();

            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                mostrarErrorCampo(txtNombre, lblErrorNombre, "El nombre del paciente es obligatorio.");
                txtNombre.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtApellido.Text))
            {
                mostrarErrorCampo(txtApellido, lblErrorApellido, "El apellido del paciente es obligatorio.");
                txtApellido.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtDni.Text))
            {
                mostrarErrorCampo(txtDni, lblErrorDni, "El DNI del paciente es obligatorio.");
                txtDni.Focus();
                return;
            }

            DateTime fechaNac;
            if (string.IsNullOrWhiteSpace(txtFechaNacimiento.Text) || !DateTime.TryParse(txtFechaNacimiento.Text, out fechaNac))
            {
                mostrarErrorCampo(txtFechaNacimiento, lblErrorFechaNacimiento, "La fecha de nacimiento es obligatoria y debe tener un formato válido.");
                txtFechaNacimiento.Focus();
                return;
            }

            if (fechaNac.Date > DateTime.Today)
            {
                mostrarErrorCampo(txtFechaNacimiento, lblErrorFechaNacimiento, "La fecha de nacimiento no puede ser una fecha futura.");
                txtFechaNacimiento.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtEmail.Text) || !txtEmail.Text.Contains("@") || !txtEmail.Text.Contains("."))
            {
                mostrarErrorCampo(txtEmail, lblErrorEmail, "El correo electrónico es obligatorio y debe tener un formato válido.");
                txtEmail.Focus();
                return;
            }

            int idObraSocial = ObtenerIdObraSocialSeleccionada();
            bool esParticular = EsObraSocialParticular(idObraSocial);
            int idPlan = 0;

            if (!esParticular)
            {
                if (!int.TryParse(ddlPlan.SelectedValue, out idPlan) || idPlan <= 0)
                {
                    mostrarErrorCampo(ddlPlan, lblErrorPlan, "Debe seleccionar un plan para la obra social elegida.");
                    ddlPlan.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtNumeroAfiliado.Text))
                {
                    mostrarErrorCampo(txtNumeroAfiliado, lblErrorNumeroAfiliado, "El número de afiliado es obligatorio cuando el paciente tiene obra social.");
                    txtNumeroAfiliado.Focus();
                    return;
                }
            }

            PacienteNegocio negocio = new PacienteNegocio();

            if (negocio.existeDni(txtDni.Text.Trim(), EsModificacion ? IdPaciente : 0))
            {
                mostrarErrorCampo(txtDni, lblErrorDni, "El DNI \"" + txtDni.Text.Trim() + "\" ya se encuentra registrado en el sistema. Ingrese un DNI diferente.");
                txtDni.Focus();
                return;
            }

            Paciente paciente = new Paciente();

            try
            {
                paciente.Nombre = txtNombre.Text.Trim();
                paciente.Apellido = txtApellido.Text.Trim();
                paciente.Dni = txtDni.Text.Trim();
                paciente.FechaNacimiento = fechaNac;
                paciente.Email = txtEmail.Text.Trim();
                paciente.Telefono = string.IsNullOrWhiteSpace(txtTelefono.Text) ? null : txtTelefono.Text.Trim();
                paciente.Direccion = string.IsNullOrWhiteSpace(txtDireccion.Text) ? null : txtDireccion.Text.Trim();

                if (esParticular)
                {
                    paciente.ObraSocial = null;
                    paciente.Plan = null;
                    paciente.NumeroAfiliado = null;
                }
                else
                {
                    paciente.ObraSocial = new ObraSocial
                    {
                        IdObraSocial = idObraSocial,
                        Nombre = ddlObraSocial.SelectedItem != null ? ddlObraSocial.SelectedItem.Text : string.Empty
                    };
                    paciente.Plan = new PlanObraSocial
                    {
                        IdPlan = idPlan,
                        IdObraSocial = idObraSocial,
                        NombrePlan = ddlPlan.SelectedItem != null ? ddlPlan.SelectedItem.Text : string.Empty
                    };
                    paciente.NumeroAfiliado = txtNumeroAfiliado.Text.Trim();
                }

                bool guardadoExitoso = false;
                if (EsModificacion)
                {
                    paciente.Id = IdPaciente;
                    negocio.modificar(paciente);
                    guardadoExitoso = true;
                }
                else
                {
                    negocio.agregar(paciente);
                    guardadoExitoso = true;
                }

                if (guardadoExitoso && !lblErrorValidacion.Visible)
                {
                    NotificarPaciente(paciente, EsModificacion
                        ? MotivoNotificacionPaciente.Modificacion
                        : MotivoNotificacionPaciente.Alta);
                }

                Session["Pacientes_MensajeExito"] = EsModificacion
                    ? "Los datos del paciente fueron actualizados correctamente."
                    : "El paciente fue registrado correctamente.";
                Session.Remove("FormularioPaciente_Id");
                Seguridad.RedirigirSeguro(this, "~/Pacientes.aspx");
            }
            catch (ArgumentException ex)
            {
                mostrarError(ex.Message);
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("duplicada") || ex.Message.Contains("UNIQUE") || ex.Message.Contains("DNI") || ex.Message.Contains("Dni"))
                {
                    mostrarError("El DNI \"" + txtDni.Text.Trim() + "\" ya se encuentra registrado en el sistema. Ingrese un DNI diferente.");
                    return;
                }

                Seguridad.RedirigirAError(this, ex);
            }
        }

        protected void ddlObraSocial_SelectedIndexChanged(object sender, EventArgs e)
        {
            ActualizarVisibilidadCobertura(ObtenerIdObraSocialSeleccionada());
        }

        private void CargarObrasSociales()
        {
            ObraSocialNegocio obraNegocio = new ObraSocialNegocio();
            List<ObraSocial> obras = obraNegocio.listar();

            ddlObraSocial.DataSource = obras;
            ddlObraSocial.DataTextField = "Nombre";
            ddlObraSocial.DataValueField = "IdObraSocial";
            ddlObraSocial.DataBind();

            bool tieneParticular = obras.Exists(o =>
                string.Equals(o.Sigla, "PARTICULAR", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(o.Nombre, "Particular", StringComparison.OrdinalIgnoreCase));

            if (!tieneParticular)
                ddlObraSocial.Items.Insert(0, new ListItem("Particular / Sin Obra Social", "0"));
        }

        private void PrecargarCobertura(Paciente paciente)
        {
            if (paciente == null || paciente.ObraSocial == null || paciente.ObraSocial.IdObraSocial <= 0)
            {
                SeleccionarParticular();
                ActualizarVisibilidadCobertura(0);
                return;
            }

            string idOsStr = paciente.ObraSocial.IdObraSocial.ToString();
            if (ddlObraSocial.Items.FindByValue(idOsStr) == null)
            {
                string nombreOs = !string.IsNullOrWhiteSpace(paciente.ObraSocial.Nombre)
                    ? paciente.ObraSocial.Nombre
                    : "Obra Social #" + idOsStr;
                ddlObraSocial.Items.Add(new ListItem(nombreOs, idOsStr));
            }

            ddlObraSocial.SelectedValue = idOsStr;

            int idPlan = paciente.Plan != null ? paciente.Plan.IdPlan : 0;
            ActualizarVisibilidadCobertura(paciente.ObraSocial.IdObraSocial, idPlan);

            if (!EsObraSocialParticular(paciente.ObraSocial.IdObraSocial))
                txtNumeroAfiliado.Text = paciente.NumeroAfiliado ?? string.Empty;
        }

        private void SeleccionarParticular()
        {
            if (ddlObraSocial.Items.Count > 0)
                ddlObraSocial.SelectedIndex = 0;
        }

        private int ObtenerIdObraSocialSeleccionada()
        {
            int idObraSocial;
            return int.TryParse(ddlObraSocial.SelectedValue, out idObraSocial) ? idObraSocial : 0;
        }

        private bool EsObraSocialParticular(int idObraSocial)
        {
            if (idObraSocial <= 0)
                return true;

            ObraSocialNegocio obraNegocio = new ObraSocialNegocio();
            ObraSocial os = obraNegocio.buscarPorId(idObraSocial);
            if (os == null)
                return true;

            return string.Equals(os.Sigla, "PARTICULAR", StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(os.Nombre, "Particular", StringComparison.OrdinalIgnoreCase);
        }

        private void ActualizarVisibilidadCobertura(int idObraSocial, int idPlanSeleccionado = 0)
        {
            if (EsObraSocialParticular(idObraSocial))
            {
                pnlPlanYAfiliado.Visible = false;
                ddlPlan.Items.Clear();
                txtNumeroAfiliado.Text = string.Empty;
                return;
            }

            ObraSocialNegocio obraNegocio = new ObraSocialNegocio();
            List<PlanObraSocial> planes = obraNegocio.listarPlanesPorObraSocial(idObraSocial);

            ddlPlan.DataSource = planes;
            ddlPlan.DataTextField = "NombrePlan";
            ddlPlan.DataValueField = "IdPlan";
            ddlPlan.DataBind();
            ddlPlan.Items.Insert(0, new ListItem("-- Seleccione un plan --", "0"));

            if (idPlanSeleccionado > 0)
            {
                string idPlanStr = idPlanSeleccionado.ToString();
                if (ddlPlan.Items.FindByValue(idPlanStr) != null)
                    ddlPlan.SelectedValue = idPlanStr;
            }

            pnlPlanYAfiliado.Visible = true;
        }

        private void mostrarError(string mensaje)
        {
            lblErrorValidacion.Text = "<i class='bi bi-exclamation-circle-fill'></i><span>" + mensaje + "</span>";
            lblErrorValidacion.Visible = true;
        }

        private void mostrarErrorCampo(WebControl control, Label lblError, string mensaje)
        {
            if (control != null && !control.CssClass.Contains("input-error"))
                control.CssClass = (control.CssClass + " input-error").Trim();

            if (lblError != null)
            {
                lblError.Text = mensaje;
                lblError.Visible = true;
            }
        }

        private void limpiarErrores()
        {
            lblErrorValidacion.Visible = false;

            txtNombre.CssClass = "form-control";
            txtApellido.CssClass = "form-control";
            txtDni.CssClass = "form-control";
            txtFechaNacimiento.CssClass = "form-control";
            txtEmail.CssClass = "form-control";
            ddlPlan.CssClass = "form-select";
            txtNumeroAfiliado.CssClass = "form-control";

            lblErrorNombre.Visible = false;
            lblErrorApellido.Visible = false;
            lblErrorDni.Visible = false;
            lblErrorFechaNacimiento.Visible = false;
            lblErrorEmail.Visible = false;
            lblErrorPlan.Visible = false;
            lblErrorNumeroAfiliado.Visible = false;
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
                if (chkConfirmarEliminar.Checked && EsModificacion)
                {
                    PacienteNegocio negocio = new PacienteNegocio();

                    Paciente eliminado = negocio.buscarPorId(IdPaciente);
                    negocio.eliminar(IdPaciente);
                    if (eliminado != null)
                        NotificarPaciente(eliminado, MotivoNotificacionPaciente.Baja);

                    Session["Pacientes_MensajeExito"] = "El paciente fue dado de baja correctamente.";
                    Session.Remove("FormularioPaciente_Id");
                    Seguridad.RedirigirSeguro(this, "~/Pacientes.aspx");
                }
            }
            catch (Exception ex)
            {
                Seguridad.RedirigirAError(this, ex);
            }
        }

        private void NotificarPaciente(Paciente paciente, MotivoNotificacionPaciente motivo)
        {
            try
            {
                EmailNegocio email = new EmailNegocio();
                email.EnviarCorreoPaciente(paciente, motivo);
            }
            catch (Exception ex)
            {
                EmailLogger.Error("FormularioPaciente", "No se pudo notificar al paciente (" + motivo + ").", ex);
            }
        }
    }
}
