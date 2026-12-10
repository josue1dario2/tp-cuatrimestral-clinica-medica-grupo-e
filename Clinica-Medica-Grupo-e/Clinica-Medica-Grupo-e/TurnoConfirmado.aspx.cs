using System;
using System.Globalization;
using System.Web.UI;
using dominio;
using negocio;

namespace Clinica_Medica_Grupo_e
{
    public partial class TurnoConfirmado : Page
    {
        private static readonly CultureInfo Cultura = new CultureInfo("es-AR");

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Seguridad.RequiereAdminORecep(this))
                return;

            if (!IsPostBack)
            {
                int idTurno;
                if (!int.TryParse(Request.QueryString["id"], out idTurno) || idTurno <= 0)
                {
                    Seguridad.RedirigirSeguro(this, "~/Turnos.aspx");
                    return;
                }

                CargarTurno(idTurno);
            }
        }

        private void CargarTurno(int idTurno)
        {
            try
            {
                TurnoNegocio negocio = new TurnoNegocio();
                Turno turno = negocio.buscarPorId(idTurno);

                if (turno == null)
                {
                    Seguridad.RedirigirSeguro(this, "~/Turnos.aspx");
                    return;
                }

                if (turno != null)
                {
                    hfIdTurno.Value = turno.Id.ToString();
                    lblTransaccion.Text = "TX-" + turno.NumeroTurno.ToString() + "-OK";
                    lblCodigoTurno.Text = "#" + turno.NumeroTurno.ToString();
                    lblEstado.Text = turno.Estado.ToString().ToUpper();

                    if (turno.Paciente != null)
                    {
                        lblPacienteNombre.Text = turno.Paciente.Apellido + ", " + turno.Paciente.Nombre;
                        lblPacienteDni.Text = turno.Paciente.Dni;
                        lblPacienteTelefono.Text = !string.IsNullOrEmpty(turno.Paciente.Telefono) ? turno.Paciente.Telefono : "No informado";

                        string mensajeErrorCorreo = Session["MensajeCorreo"] as string;
                        bool? correoEnviado = Session["CorreoEnviado"] as bool?;
                        Session.Remove("MensajeCorreo");
                        Session.Remove("CorreoEnviado");

                        pnlEmailEnviado.Visible = false;
                        pnlEmailError.Visible = false;
                        pnlSinEmail.Visible = false;

                        if (!string.IsNullOrWhiteSpace(mensajeErrorCorreo))
                        {
                            pnlEmailError.Visible = true;
                            lblEmailError.Text = mensajeErrorCorreo;
                        }
                        else if (string.IsNullOrWhiteSpace(turno.Paciente.Email))
                        {
                            pnlSinEmail.Visible = true;
                        }
                        else if (correoEnviado != false)
                        {
                            pnlEmailEnviado.Visible = true;
                            lblEmailConfirmacion.Text = turno.Paciente.Email;
                        }
                    }

                    if (turno.ObraSocial != null && !string.IsNullOrEmpty(turno.ObraSocial.Nombre))
                    {
                        string cob = turno.ObraSocial.Nombre;
                        if (turno.Plan != null && !string.IsNullOrEmpty(turno.Plan.NombrePlan) && turno.Plan.NombrePlan != turno.ObraSocial.Nombre)
                            cob += " - " + turno.Plan.NombrePlan;
                        lblCobertura.Text = cob;
                    }
                    else
                    {
                        lblCobertura.Text = "Particular";
                    }

                    lblNroAfiliado.Text = !string.IsNullOrEmpty(turno.NumeroAfiliado) ? turno.NumeroAfiliado : "No aplica / Particular";

                    if (turno.Medico != null)
                    {
                        lblMedicoNombre.Text = "Dr. " + turno.Medico.Apellido + ", " + turno.Medico.Nombre;
                        lblMatricula.Text = turno.Medico.Matricula;
                        if (turno.Medico.TurnoTrabajo != null)
                            lblConsultorio.Text = "Turno " + turno.Medico.TurnoTrabajo.Nombre;
                    }

                    if (turno.Especialidad != null)
                        lblEspecialidad.Text = turno.Especialidad.Descripcion;

                    lblFecha.Text = turno.Fecha.ToString("dddd dd 'de' MMMM, yyyy", Cultura);
                    lblHora.Text = turno.HoraTexto;
                    lblDuracion.Text = "60 min";
                    lblPrestacion.Text = "Consulta médica programada (" + (turno.Especialidad != null ? turno.Especialidad.Descripcion : "General") + ")";

                    lblMotivo.Text = !string.IsNullOrWhiteSpace(turno.Observaciones) ? turno.Observaciones : "Consulta médica general.";
                }
            }
            catch (Exception ex)
            {
                Session["error"] = ex.ToString();
                Seguridad.RedirigirSeguro(this, "~/Error.aspx");
            }
        }

        protected void btnEnviarWhatsApp_Click(object sender, EventArgs e)
        {
        }

        protected void btnDescargarPdf_Click(object sender, EventArgs e)
        {
        }

        protected void btnGuardarEmail_Click(object sender, EventArgs e)
        {
        }
    }
}
