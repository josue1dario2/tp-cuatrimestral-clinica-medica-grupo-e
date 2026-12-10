using System;
using System.Globalization;
using System.Web.UI;
using dominio;
using negocio;

namespace Clinica_Medica_Grupo_e
{
    public partial class CancelarTurno : Page
    {
        private static readonly CultureInfo Cultura = new CultureInfo("es-AR");

        private int IdTurnoAutorizado
        {
            get { return ViewState["CancelarTurno_IdTurno"] == null ? 0 : (int)ViewState["CancelarTurno_IdTurno"]; }
            set { ViewState["CancelarTurno_IdTurno"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Seguridad.RequiereAdminORecep(this))
                return;

            if (!IsPostBack)
            {
                IdTurnoAutorizado = 0;
                lblBreadcrumbNumero.Text = "";

                int idTurno;
                if (!int.TryParse(Request.QueryString["id"], out idTurno) || idTurno <= 0)
                {
                    MostrarNoDisponible("No se indicó qué turno cancelar. Volvé al listado y elegí uno.");
                    return;
                }

                try
                {
                    CargarTurno(idTurno);
                }
                catch (Exception ex)
                {
                    MostrarNoDisponible("No se pudo cargar el turno: " + ex.Message);
                }
            }
        }


        private void CargarTurno(int idTurno)
        {
            Turno turno = new TurnoNegocio().buscarPorId(idTurno);
            if (turno == null)
            {
                MostrarNoDisponible("El turno seleccionado ya no existe.");
                return;
            }

            lblBreadcrumbNumero.Text = "#" + turno.NumeroTurno;

            if (turno.Estado != EstadoTurno.Nuevo && turno.Estado != EstadoTurno.Reprogramado)
            {
                MostrarNoDisponible("El turno #" + turno.NumeroTurno + " está " + TextoEstado(turno.Estado).ToLower()
                    + " y ya no se puede cancelar.");
                return;
            }

            IdTurnoAutorizado = turno.Id;
            hfIdTurno.Value = turno.Id.ToString();

            lblCodigo.Text = "#" + turno.NumeroTurno;
            lblEstado.Text = TextoEstado(turno.Estado);
            lblEstado.CssClass = "badge-estado " + CssEstado(turno.Estado);

            lblPaciente.Text = turno.Paciente.NombreCompleto;
            lblPacienteDetalle.Text = "DNI " + Formato.Dni(turno.Paciente.Dni) + " • " + TextoCobertura(turno);

            lblMedico.Text = turno.Medico.NombreCompleto;
            lblMedicoDetalle.Text = turno.Especialidad.Descripcion;

            string fecha = turno.Fecha.ToString("dddd d 'de' MMMM 'de' yyyy", Cultura);
            lblFecha.Text = char.ToUpper(fecha[0]) + fecha.Substring(1) + " - " + turno.HoraTexto;
        }


        protected void btnConfirmarCancelacion_Click(object sender, EventArgs e)
        {
            pnlError.Visible = false;
            string motivo = txtMotivoCancelacion.Text.Trim();

            if (motivo.Length < 5)
            {
                MostrarError("Escribí el motivo de la cancelación (al menos 5 caracteres).");
                return;
            }
            if (motivo.Length > 300)
            {
                MostrarError("El motivo no puede superar los 300 caracteres (tiene " + motivo.Length + ").");
                return;
            }

            int idTurno = IdTurnoAutorizado;
            if (idTurno <= 0)
            {
                MostrarNoDisponible("No se encontró el turno a cancelar. Volvé al listado y elegilo de nuevo.");
                return;
            }

            int idFormulario;
            if (!int.TryParse(hfIdTurno.Value, out idFormulario) || idFormulario != idTurno)
            {
                MostrarNoDisponible("Los datos del turno fueron modificados de forma inválida. Volvé al listado y elegilo de nuevo.");
                return;
            }

            bool cancelado;
            try
            {
                cancelado = new TurnoNegocio().cancelar(idTurno, motivo);
            }
            catch (Exception ex)
            {
                MostrarError("No se pudo cancelar el turno: " + ex.Message);
                return;
            }

            if (!cancelado)
            {
                MostrarNoDisponible("El turno " + lblCodigo.Text + " ya no se puede cancelar: cambió de estado mientras tanto.");
                return;
            }

            string avisoCorreo = string.Empty;
            if (chkNotificarPaciente.Checked)
            {
                try
                {
                    enviarEmail(idTurno, motivo);
                }
                catch (Exception ex)
                {
                    avisoCorreo = " (No se pudo enviar el correo de aviso: " + ex.Message + ")";
                }
            }

            Session["MensajeTurnos"] = "Se canceló el turno " + lblCodigo.Text + " de " + lblPaciente.Text
                + ". El horario quedó libre en la agenda." + avisoCorreo;
            Seguridad.RedirigirSeguro(this, "~/Turnos.aspx");
        }



        private void MostrarError(string mensaje)
        {
            lblError.Text = mensaje;
            pnlError.Visible = true;
        }

        private void MostrarNoDisponible(string mensaje)
        {
            MostrarError(mensaje);
            pnlFormulario.Visible = false;
        }


        private static string TextoCobertura(Turno turno)
        {
            if (turno.ObraSocial == null)
                return "Particular";
            if (turno.Plan == null)
                return turno.ObraSocial.Nombre;
            return turno.ObraSocial.Nombre + " " + turno.Plan.NombrePlan;
        }

        private static string TextoEstado(EstadoTurno estado)
        {
            switch (estado)
            {
                case EstadoTurno.Reprogramado: return "Reprogramado";
                case EstadoTurno.Cancelado: return "Cancelado";
                case EstadoTurno.NoAsistio: return "No asistió";
                case EstadoTurno.Cerrado: return "Cerrado";
                default: return "Nuevo";
            }
        }

        private static string CssEstado(EstadoTurno estado)
        {
            switch (estado)
            {
                case EstadoTurno.Reprogramado: return "badge-estado-reprogramado";
                case EstadoTurno.Cancelado: return "badge-estado-cancelado";
                case EstadoTurno.NoAsistio: return "badge-estado-no-asistio";
                case EstadoTurno.Cerrado: return "badge-estado-cerrado";
                default: return "badge-estado-nuevo";
            }
        }

        private static string FormatearDni(string dni)
        {
            long numero;
            return long.TryParse(dni, out numero) ? numero.ToString("#,0", Cultura) : dni;
        }

        private void enviarEmail(int idTurno, string motivoCancelacion)
        {
            Turno turno = new TurnoNegocio().buscarPorId(idTurno);
            new EmailNegocio("Cancelacion").EnviarCorreo(turno, "Cancelacion", motivoDetalle: motivoCancelacion);
        }
    }
}
