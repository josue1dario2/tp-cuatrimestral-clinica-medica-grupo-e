using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using dominio;
using negocio;

namespace Clinica_Medica_Grupo_e
{
    public partial class NuevoTurno : Page
    {
        private static readonly CultureInfo Cultura = new CultureInfo("es-AR");

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Seguridad.RequiereAdminORecep(this))
                return;

            if (!IsPostBack)
            {
                // El enlace "nuevo paciente" de esta página tiene que abrir FormularioPaciente como alta,
                // aunque haya quedado el Id de una edición que no se terminó.
                Session.Remove("FormularioPaciente_Id");

                try
                {
                    InicializarFormulario();
                }
                catch (Exception ex)
                {
                    MostrarError("Error al inicializar el formulario de turnos: " + ex.Message);
                }
            }
        }

        private void InicializarFormulario()
        {
            OcultarAlertas();
            CargarPacientes();
            CargarEspecialidades();
            CargarMedicos();

            DateTime fechaSugerida = FeriadoService.ObtenerProximoDiaHabil(DateTime.Today);
            txtFecha.Attributes["min"] = DateTime.Today.ToString("yyyy-MM-dd");
            txtFecha.Text = fechaSugerida.ToString("yyyy-MM-dd");

            CargarHorariosDisponibles();
            ActualizarResumen();
        }

        #region Carga de Combos

        private void CargarPacientes()
        {
            PacienteNegocio negocio = new PacienteNegocio();
            List<Paciente> lista = negocio.listar(true);

            ddlPaciente.Items.Clear();
            ddlPaciente.Items.Add(new ListItem("-- Seleccione un paciente --", "0"));

            foreach (var p in lista)
            {
                string texto = string.Format("{0}, {1} (DNI: {2})", p.Apellido, p.Nombre, p.Dni);
                ddlPaciente.Items.Add(new ListItem(texto, p.Id.ToString()));
            }

            int idPaciente;
            if (WebHelper.TryObtenerIdQueryString(this, "idPaciente", out idPaciente))
            {
                string idPacTexto = idPaciente.ToString();
                if (ddlPaciente.Items.FindByValue(idPacTexto) != null)
                    ddlPaciente.SelectedValue = idPacTexto;
            }
        }

        private void CargarEspecialidades()
        {
            EspecialidadNegocio negocio = new EspecialidadNegocio();
            List<Especialidad> lista = negocio.listar();

            ddlEspecialidad.Items.Clear();
            ddlEspecialidad.Items.Add(new ListItem("-- Todas las especialidades (Sin filtrar) --", "0"));

            foreach (var esp in lista)
            {
                ddlEspecialidad.Items.Add(new ListItem(esp.Descripcion, esp.Id.ToString()));
            }
        }

        private void CargarMedicos()
        {
            MedicoNegocio negocio = new MedicoNegocio();
            List<Medico> lista = negocio.listarConDetalle().Where(m => m.Activo).ToList();

            int idEspecialidad = 0;
            int.TryParse(ddlEspecialidad.SelectedValue, out idEspecialidad);

            if (idEspecialidad > 0)
            {
                lista = lista.Where(m => m.Especialidades != null && m.Especialidades.Any(e => e.Id == idEspecialidad)).ToList();
            }

            string previousSelectedMedico = ddlMedico.SelectedValue;

            ddlMedico.Items.Clear();
            string textoInicial = idEspecialidad > 0
                ? string.Format("-- Seleccione Médico ({0} disponible{1}) --", lista.Count, lista.Count != 1 ? "s" : "")
                : string.Format("-- Seleccione Médico (Todos los profesionales - {0}) --", lista.Count);

            ddlMedico.Items.Add(new ListItem(textoInicial, "0"));

            foreach (var m in lista)
            {
                string infoTurno = m.TurnoTrabajo != null
                    ? string.Format(" [Turno {0}: {1:00}:00 - {2:00}:00]", m.TurnoTrabajo.Nombre, m.TurnoTrabajo.HoraEntrada, m.TurnoTrabajo.HoraSalida)
                    : "";

                string especialidadesTexto = (m.Especialidades != null && m.Especialidades.Count > 0)
                    ? " (" + string.Join(", ", m.Especialidades.Select(e => e.Descripcion)) + ")"
                    : "";

                string texto = string.Format("Dr. {0}, {1}{2}{3}", m.Apellido, m.Nombre, especialidadesTexto, infoTurno);
                ddlMedico.Items.Add(new ListItem(texto, m.Id.ToString()));
            }

            if (!string.IsNullOrEmpty(previousSelectedMedico) && ddlMedico.Items.FindByValue(previousSelectedMedico) != null)
            {
                ddlMedico.SelectedValue = previousSelectedMedico;
            }
            else
            {
                ddlMedico.SelectedIndex = 0;
            }

            ActualizarInfoTurnoTrabajo();
        }

        private void CargarHorariosDisponibles()
        {
            ddlHora.Items.Clear();
            ddlHora.CssClass = "form-select";
            lblEstadoHorario.Visible = false;
            lblEstadoHorario.CssClass = "field-helper";

            int idMedico = 0;
            int.TryParse(ddlMedico.SelectedValue, out idMedico);

            DateTime fecha;
            if (!DateTime.TryParse(txtFecha.Text, out fecha))
            {
                ddlHora.Items.Add(new ListItem("-- Ingrese una fecha válida --", "0"));
                return;
            }

            if (fecha.Date < DateTime.Today)
            {
                ddlHora.Items.Add(new ListItem("-- Fecha pasada no disponible --", "0"));
                return;
            }

            string motivoNoHabil;
            if (!FeriadoService.EsDiaHabilClinica(fecha, out motivoNoHabil))
            {
                ddlHora.Items.Add(new ListItem("-- Sin atención (día no hábil) --", "0"));
                return;
            }

            if (idMedico <= 0)
            {
                ddlHora.Items.Add(new ListItem("-- Seleccione un médico primero --", "0"));
                return;
            }

            MedicoNegocio medNegocio = new MedicoNegocio();
            List<Medico> medicos = medNegocio.listarConDetalle();
            Medico medico = medicos.FirstOrDefault(m => m.Id == idMedico);

            int horaInicio = 8;
            int horaFin = 14;

            if (medico != null && medico.TurnoTrabajo != null)
            {
                horaInicio = medico.TurnoTrabajo.HoraEntrada;
                horaFin = medico.TurnoTrabajo.HoraSalida;
            }

            TurnoNegocio turnoNegocio = new TurnoNegocio();
            List<int> horasOcupadas = turnoNegocio.listarHorasOcupadas(idMedico, fecha);

            int disponibles = 0;
            ddlHora.Items.Add(new ListItem("-- Seleccione Horario --", "0"));

            for (int h = horaInicio; h < horaFin; h++)
            {
                string textoHora = string.Format("{0:00}:00 hs", h);
                bool ocupado = horasOcupadas.Contains(h);

                if (ocupado)
                {
                    ListItem itemOcupado = new ListItem(textoHora + " (Ocupado)", h.ToString());
                    itemOcupado.Attributes.Add("disabled", "disabled");
                    ddlHora.Items.Add(itemOcupado);
                }
                else
                {
                    ddlHora.Items.Add(new ListItem(textoHora + " - Disponible", h.ToString()));
                    disponibles++;
                }
            }

            if (disponibles > 0)
            {
                lblEstadoHorario.CssClass = "field-helper";
                lblEstadoHorario.Text = string.Format("{0} horario{1} disponible{1} para el día seleccionado.", disponibles, disponibles > 1 ? "s" : "");
                lblEstadoHorario.Visible = true;
            }
            else
            {
                ddlHora.CssClass = "form-select input-warning";
                lblEstadoHorario.CssClass = "field-warning";
                lblEstadoHorario.Text = "<span class='material-symbols-outlined' style='font-size:16px;'>warning</span><span>No hay horarios libres para este médico en la fecha elegida.</span>";
                lblEstadoHorario.Visible = true;
            }
        }

        private void ActualizarInfoTurnoTrabajo()
        {
            int idMedico = 0;
            int.TryParse(ddlMedico.SelectedValue, out idMedico);

            if (idMedico > 0)
            {
                MedicoNegocio medNegocio = new MedicoNegocio();
                Medico medico = medNegocio.listarConDetalle().FirstOrDefault(m => m.Id == idMedico);
                if (medico != null && medico.TurnoTrabajo != null)
                {
                    lblTurnoTrabajoInfo.Visible = true;
                    lblTurnoTrabajoInfo.Text = string.Format("Horario laboral: Turno {0} ({1:00}:00 a {2:00}:00 hs)",
                        medico.TurnoTrabajo.Nombre, medico.TurnoTrabajo.HoraEntrada, medico.TurnoTrabajo.HoraSalida);
                    return;
                }
            }

            lblTurnoTrabajoInfo.Visible = false;
        }

        private void ActualizarResumen()
        {
            int idPaciente = 0;
            int.TryParse(ddlPaciente.SelectedValue, out idPaciente);

            if (idPaciente > 0 && ddlPaciente.SelectedIndex > 0)
            {
                lblResumenPaciente.Text = ddlPaciente.SelectedItem.Text.Split('(')[0].Trim();

                Paciente paciente = new PacienteNegocio().buscarPorId(idPaciente);
                string coberturaTexto = paciente != null ? paciente.CoberturaTexto : "Particular";
                lblResumenCobertura.Text = coberturaTexto;

                string detalleCobertura = "Cobertura registrada: " + coberturaTexto;
                if (paciente != null && !string.IsNullOrWhiteSpace(paciente.NumeroAfiliado))
                    detalleCobertura += " — Afiliado N° " + paciente.NumeroAfiliado;

                lblCoberturaPacienteInfo.Text = detalleCobertura;
                pnlCoberturaPaciente.Visible = true;
            }
            else
            {
                lblResumenPaciente.Text = "No seleccionado";
                lblResumenCobertura.Text = "--";
                lblCoberturaPacienteInfo.Text = string.Empty;
                pnlCoberturaPaciente.Visible = false;
            }

            if (ddlMedico.SelectedIndex > 0)
                lblResumenMedico.Text = ddlMedico.SelectedItem.Text.Split('[')[0].Trim();
            else
                lblResumenMedico.Text = "No seleccionado";

            DateTime fecha;
            if (DateTime.TryParse(txtFecha.Text, out fecha))
            {
                string hora = (ddlHora.SelectedIndex > 0 && ddlHora.SelectedValue != "0")
                    ? ddlHora.SelectedItem.Text.Split('-')[0].Trim()
                    : "Horario a definir";

                lblResumenFechaHora.Text = string.Format("{0:dd/MM/yyyy} - {1}", fecha, hora);
            }
            else
            {
                lblResumenFechaHora.Text = "Fecha a definir";
            }
        }

        #endregion

        #region Eventos de Cambio (SelectedIndexChanged)

        protected void ddlPaciente_SelectedIndexChanged(object sender, EventArgs e)
        {
            OcultarAlertas();
            ActualizarResumen();
        }

        protected void ddlEspecialidad_SelectedIndexChanged(object sender, EventArgs e)
        {
            OcultarAlertas();
            CargarMedicos();
            CargarHorariosDisponibles();
            ActualizarResumen();
        }

        protected void ddlMedico_SelectedIndexChanged(object sender, EventArgs e)
        {
            OcultarAlertas();
            int idMedico = 0;
            int.TryParse(ddlMedico.SelectedValue, out idMedico);

            if (idMedico > 0 && ddlEspecialidad.SelectedValue == "0")
            {
                MedicoNegocio medNegocio = new MedicoNegocio();
                Medico medico = medNegocio.listarConDetalle().FirstOrDefault(m => m.Id == idMedico);
                if (medico != null && medico.Especialidades != null && medico.Especialidades.Count > 0)
                {
                    string idEspPrimaria = medico.Especialidades.First().Id.ToString();
                    if (ddlEspecialidad.Items.FindByValue(idEspPrimaria) != null)
                    {
                        ddlEspecialidad.SelectedValue = idEspPrimaria;
                    }
                }
            }

            ActualizarInfoTurnoTrabajo();
            CargarHorariosDisponibles();
            ActualizarResumen();
        }

        protected void txtFecha_TextChanged(object sender, EventArgs e)
        {
            OcultarAlertas();
            txtFecha.Attributes["min"] = DateTime.Today.ToString("yyyy-MM-dd");

            DateTime fecha;
            if (DateTime.TryParse(txtFecha.Text, out fecha))
            {
                string motivoNoHabil;
                if (fecha.Date < DateTime.Today)
                {
                    MostrarErrorCampo(txtFecha, lblErrorFecha, "La fecha del turno no puede ser anterior al día de hoy.");
                }
                else if (!FeriadoService.EsDiaHabilClinica(fecha, out motivoNoHabil))
                {
                    MostrarErrorCampo(txtFecha, lblErrorFecha, motivoNoHabil);
                }
            }

            CargarHorariosDisponibles();
            ActualizarResumen();
        }

        protected void ddlHora_SelectedIndexChanged(object sender, EventArgs e)
        {
            OcultarAlertas();
            ActualizarResumen();
        }

        #endregion

        #region Confirmación del Turno

        protected void btnConfirmarTurno_Click(object sender, EventArgs e)
        {
            OcultarAlertas();

            try
            {
                int idPaciente = 0;
                int.TryParse(ddlPaciente.SelectedValue, out idPaciente);
                if (idPaciente <= 0)
                {
                    MostrarErrorCampo(ddlPaciente, lblErrorPaciente, "Seleccione un paciente titular.");
                    ddlPaciente.Focus();
                    return;
                }

                int idMedico = 0;
                int.TryParse(ddlMedico.SelectedValue, out idMedico);
                if (idMedico <= 0)
                {
                    MostrarErrorCampo(ddlMedico, lblErrorMedico, "Seleccione el profesional médico.");
                    ddlMedico.Focus();
                    return;
                }

                int idEspecialidad = 0;
                int.TryParse(ddlEspecialidad.SelectedValue, out idEspecialidad);

                if (idEspecialidad <= 0)
                {
                    MedicoNegocio medNegocio = new MedicoNegocio();
                    Medico m = medNegocio.listarConDetalle().FirstOrDefault(x => x.Id == idMedico);
                    if (m != null && m.Especialidades != null && m.Especialidades.Count > 0)
                    {
                        idEspecialidad = m.Especialidades.First().Id;
                    }
                }

                if (idEspecialidad <= 0)
                {
                    MostrarError("Seleccione una especialidad médica.");
                    ddlEspecialidad.Focus();
                    return;
                }

                DateTime fecha;
                if (!DateTime.TryParse(txtFecha.Text, out fecha))
                {
                    MostrarErrorCampo(txtFecha, lblErrorFecha, "Ingrese una fecha válida para la cita.");
                    txtFecha.Focus();
                    return;
                }

                if (fecha.Date < DateTime.Today)
                {
                    MostrarErrorCampo(txtFecha, lblErrorFecha, "La fecha de la cita no puede ser anterior al día de hoy.");
                    txtFecha.Focus();
                    return;
                }

                string motivoDiaNoHabil;
                if (!FeriadoService.EsDiaHabilClinica(fecha, out motivoDiaNoHabil))
                {
                    MostrarErrorCampo(txtFecha, lblErrorFecha, motivoDiaNoHabil);
                    txtFecha.Focus();
                    return;
                }

                int hora = 0;
                int.TryParse(ddlHora.SelectedValue, out hora);
                if (hora <= 0)
                {
                    lblEstadoHorario.Visible = false;
                    MostrarErrorCampo(ddlHora, lblErrorHora, "Seleccione un horario disponible de atención.");
                    ddlHora.Focus();
                    return;
                }

                TurnoNegocio turnoNegocio = new TurnoNegocio();

                if (turnoNegocio.existeTurno(idMedico, fecha, hora))
                {
                    MostrarError(string.Format("El horario de las {0:00}:00 hs para el médico seleccionado ya ha sido reservado. Por favor seleccione otro horario.", hora));
                    CargarHorariosDisponibles();
                    return;
                }

                Paciente pacienteSeleccionado = new PacienteNegocio().buscarPorId(idPaciente);

                Turno nuevoTurno = new Turno();
                nuevoTurno.Fecha = fecha.Date;
                nuevoTurno.Hora = hora;
                nuevoTurno.Observaciones = txtObservaciones.Text.Trim();
                nuevoTurno.Estado = EstadoTurno.Nuevo;

                nuevoTurno.Paciente = pacienteSeleccionado ?? new Paciente { Id = idPaciente };
                nuevoTurno.Medico = new Medico { Id = idMedico };
                nuevoTurno.Especialidad = new Especialidad { Id = idEspecialidad };
                if (pacienteSeleccionado != null)
                {
                    nuevoTurno.ObraSocial = pacienteSeleccionado.ObraSocial;
                    nuevoTurno.Plan = pacienteSeleccionado.Plan;
                    nuevoTurno.NumeroAfiliado = pacienteSeleccionado.NumeroAfiliado;
                }

                int idTurnoGenerado = turnoNegocio.agregar(nuevoTurno);

                if (idTurnoGenerado > 0)
                {
                    Session.Remove("MensajeCorreo");
                    if (chkEnviarCorreo.Checked)
                    {
                        try
                        {
                            Turno turnoCompleto = turnoNegocio.buscarPorId(idTurnoGenerado);   // con paciente, médico, número, etc.
                            new EmailNegocio("Confirmacion").EnviarCorreo(turnoCompleto, "Confirmacion");
                            Session["CorreoEnviado"] = true;
                        }
                        catch (Exception ex)
                        {
                            // El turno ya está guardado: solo se avisa que el correo no salió
                            Session["CorreoEnviado"] = false;
                            Session["MensajeCorreo"] = "El turno se guardó, pero no se pudo enviar el correo: " + ex.Message;
                        }
                    }
                    else
                    {
                        Session["CorreoEnviado"] = false;
                    }

                    Response.Redirect(string.Format("~/TurnoConfirmado.aspx?id={0}", idTurnoGenerado), false);
                    Context.ApplicationInstance.CompleteRequest();
                }
                else
                {
                    MostrarError("No se pudo generar el turno. Por favor intente nuevamente.");
                }
            }
            catch (Exception ex)
            {
                MostrarError("Ocurrió un error al agendar el turno: " + ex.Message);
            }
        }

        #endregion

        #region Helpers de Mensajes

        private void MostrarError(string mensaje)
        {
            lblMensajeError.Text = "<span class='material-symbols-outlined'>error</span><span>" + mensaje + "</span>";
            lblMensajeError.Visible = true;
            lblMensajeExito.Visible = false;
        }

        private void MostrarErrorCampo(WebControl control, Label lblError, string mensaje)
        {
            if (control != null && !control.CssClass.Contains("input-error"))
                control.CssClass = (control.CssClass + " input-error").Trim();

            if (lblError != null)
            {
                lblError.Text = mensaje;
                lblError.Visible = true;
            }
        }

        private void OcultarAlertas()
        {
            lblMensajeError.Visible = false;
            lblMensajeExito.Visible = false;

            ddlPaciente.CssClass = "form-select";
            ddlMedico.CssClass = "form-select";
            txtFecha.CssClass = "form-control";
            ddlHora.CssClass = "form-select";

            lblErrorPaciente.Visible = false;
            lblErrorMedico.Visible = false;
            lblErrorFecha.Visible = false;
            lblErrorHora.Visible = false;
        }

        #endregion
    }
}
