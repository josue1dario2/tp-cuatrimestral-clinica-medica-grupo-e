using dominio;
using System;
using System.Globalization;
using System.IO;
using System.Web;

namespace negocio
{
    internal class PlantillasNegocio
    {
        private string urlPlantilla = "~/Plantillas/NotificacionTurno.html";
        private string motivoPlantilla;
        private string plantillaCorreo;
        private Turno turnoPlantilla;
        private DateTime? fechaAnterior;
        private int? horaAnterior;
        private string motivoDetalle;

        private static readonly CultureInfo Cultura = new CultureInfo("es-AR");

        public PlantillasNegocio(string motivo, Turno turno,
            DateTime? fechaAnterior = null, int? horaAnterior = null, string motivoDetalle = null)
        {
            this.motivoPlantilla = motivo;
            this.turnoPlantilla = turno;
            this.fechaAnterior = fechaAnterior;
            this.horaAnterior = horaAnterior;
            this.motivoDetalle = motivoDetalle;
            this.plantillaCorreo = File.ReadAllText(HttpContext.Current.Server.MapPath(urlPlantilla));
        }

        private string QuitarBloque(string html, string nombre)
        {
            string inicio = "<!--INICIO_" + nombre + "-->";
            string fin = "<!--FIN_" + nombre + "-->";
            int i = html.IndexOf(inicio);
            int f = html.IndexOf(fin);
            if (i < 0 || f < 0) return html;
            return html.Remove(i, f + fin.Length - i);
        }

        private string ObtenerTextoMotivo()
        {
            if (!string.IsNullOrWhiteSpace(motivoDetalle))
                return motivoDetalle.Trim();
            if (!string.IsNullOrWhiteSpace(turnoPlantilla.Observaciones))
                return turnoPlantilla.Observaciones.Trim();
            return string.Empty;
        }

        private string FormatearFecha(DateTime fecha)
        {
            string texto = fecha.ToString("dddd d 'de' MMMM 'de' yyyy", Cultura);
            return char.ToUpper(texto[0]) + texto.Substring(1);
        }

        private string preProcesamiento()
        {
            bool mostrarAnterior = motivoPlantilla == "Reprogramacion"
                && fechaAnterior.HasValue && horaAnterior.HasValue;
            if (!mostrarAnterior)
                plantillaCorreo = QuitarBloque(plantillaCorreo, "ANTERIOR");

            if (string.IsNullOrWhiteSpace(ObtenerTextoMotivo()))
                plantillaCorreo = QuitarBloque(plantillaCorreo, "MOTIVO");

            if (motivoPlantilla == "Cancelacion")
                plantillaCorreo = QuitarBloque(plantillaCorreo, "AVISO");

            return plantillaCorreo;
        }

        private void reemplazarVariables()
        {
            string color;
            string etiqueta;
            string titulo;
            string mensaje;

            switch (motivoPlantilla)
            {
                case "Cancelacion":
                    color = "#C62828";
                    etiqueta = "TURNO CANCELADO";
                    titulo = "Su turno fue cancelado";
                    mensaje = "Le informamos que su turno médico fue cancelado y el horario quedó liberado.";
                    break;
                case "Reprogramacion":
                    color = "#B45309";
                    etiqueta = "TURNO REPROGRAMADO";
                    titulo = "Su turno fue reprogramado";
                    mensaje = "Le informamos que se actualizó la fecha y/o el horario de su turno médico.";
                    break;
                case "Recordatorio":
                    color = "#1D4ED8";
                    etiqueta = "RECORDATORIO DE TURNO";
                    titulo = "Recordatorio de su próximo turno";
                    mensaje = "Le recordamos que tiene un turno médico programado próximamente.";
                    break;
                default:
                    color = "#0E7C86";
                    etiqueta = "TURNO CONFIRMADO";
                    titulo = "Su turno está confirmado";
                    mensaje = "Su turno médico fue registrado correctamente. A continuación le compartimos el resumen.";
                    break;
            }

            plantillaCorreo = plantillaCorreo.Replace("{{COLOR}}", color);
            plantillaCorreo = plantillaCorreo.Replace("{{MOTIVO_CORREO}}", etiqueta);
            plantillaCorreo = plantillaCorreo.Replace("{{TITULO}}", titulo);
            plantillaCorreo = plantillaCorreo.Replace("{{MENSAJE}}", mensaje);
            plantillaCorreo = plantillaCorreo.Replace("{{NUMERO_TURNO}}", HttpUtility.HtmlEncode(turnoPlantilla.NumeroTurno.ToString()));
            plantillaCorreo = plantillaCorreo.Replace("{{PACIENTE_NOMBRE}}", HttpUtility.HtmlEncode(turnoPlantilla.Paciente.Nombre ?? string.Empty));
            plantillaCorreo = plantillaCorreo.Replace("{{PACIENTE_APELLIDO}}", HttpUtility.HtmlEncode(turnoPlantilla.Paciente.Apellido ?? string.Empty));
            plantillaCorreo = plantillaCorreo.Replace("{{PACIENTE_DNI}}", HttpUtility.HtmlEncode(turnoPlantilla.Paciente.Dni ?? string.Empty));
            plantillaCorreo = plantillaCorreo.Replace("{{MEDICO_NOMBRE}}", HttpUtility.HtmlEncode(turnoPlantilla.Medico.Nombre ?? string.Empty));
            plantillaCorreo = plantillaCorreo.Replace("{{MEDICO_APELLIDO}}", HttpUtility.HtmlEncode(turnoPlantilla.Medico.Apellido ?? string.Empty));
            plantillaCorreo = plantillaCorreo.Replace("{{MEDICO_ESPECIALIDAD}}", HttpUtility.HtmlEncode(turnoPlantilla.Especialidad.Descripcion ?? string.Empty));
            plantillaCorreo = plantillaCorreo.Replace("{{MEDICO_MATRICULA}}", HttpUtility.HtmlEncode(turnoPlantilla.Medico.Matricula ?? string.Empty));

            if (fechaAnterior.HasValue && horaAnterior.HasValue)
            {
                plantillaCorreo = plantillaCorreo.Replace("{{FECHA_ANTERIOR}}", FormatearFecha(fechaAnterior.Value));
                plantillaCorreo = plantillaCorreo.Replace("{{HORA_ANTERIOR}}", horaAnterior.Value.ToString("00") + ":00 hs");
            }

            plantillaCorreo = plantillaCorreo.Replace("{{FECHA}}", FormatearFecha(turnoPlantilla.Fecha));
            plantillaCorreo = plantillaCorreo.Replace("{{HORA}}", HttpUtility.HtmlEncode(turnoPlantilla.HoraTexto ?? string.Empty));
            plantillaCorreo = plantillaCorreo.Replace("{{MOTIVO}}", HttpUtility.HtmlEncode(ObtenerTextoMotivo()));
        }

        public string ProcesarPlantilla()
        {
            preProcesamiento();
            reemplazarVariables();
            return plantillaCorreo;
        }
    }
}
