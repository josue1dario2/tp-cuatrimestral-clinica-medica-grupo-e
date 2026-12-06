using dominio;
using System;
using System.IO;
using System.Web;

namespace negocio
{
    internal class PlantillaAltaUsuarioNegocio
    {
        private const string UrlPlantilla = "~/Plantillas/AltaUsuario.html";
        private readonly Usuario usuario;
        private readonly string contrasenaInicial;
        private readonly string urlIngreso;
        private readonly Medico medico;
        private string plantillaCorreo;

        public PlantillaAltaUsuarioNegocio(Usuario usuario, string contrasenaInicial, string urlIngreso, Medico medico = null)
        {
            this.usuario = usuario;
            this.contrasenaInicial = contrasenaInicial;
            this.urlIngreso = urlIngreso;
            this.medico = medico;
            this.plantillaCorreo = File.ReadAllText(HttpContext.Current.Server.MapPath(UrlPlantilla));
        }

        public string ObtenerAsunto()
        {
            return "Bienvenido/a a Clínica Médica - Cuenta de " + ObtenerNombreRol();
        }

        private string ObtenerNombreRol()
        {
            switch (usuario.TipoUsuario)
            {
                case TipoUsuario.Admin: return "Administrador";
                case TipoUsuario.Recepcionista: return "Recepcionista";
                case TipoUsuario.Medico: return "Médico";
                default: return "Usuario";
            }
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

        private void PreProcesamiento()
        {
            if (usuario.TipoUsuario != TipoUsuario.Medico || medico == null)
                plantillaCorreo = QuitarBloque(plantillaCorreo, "MEDICO");

            if (string.IsNullOrWhiteSpace(contrasenaInicial))
                plantillaCorreo = QuitarBloque(plantillaCorreo, "CONTRASENA");
        }

        private void ReemplazarVariables()
        {
            string color;
            string descripcionRol;
            switch (usuario.TipoUsuario)
            {
                case TipoUsuario.Admin:
                    color = "#4338CA";
                    descripcionRol = "gestionar turnos, pacientes, médicos, especialidades y usuarios del sistema";
                    break;
                case TipoUsuario.Recepcionista:
                    color = "#0E7C86";
                    descripcionRol = "gestionar turnos, pacientes y la agenda diaria de la clínica";
                    break;
                case TipoUsuario.Medico:
                    color = "#2E7D32";
                    descripcionRol = "ver su agenda y atender sus turnos";
                    break;
                default:
                    color = "#0E7C86";
                    descripcionRol = "operar en el sistema de la clínica";
                    break;
            }

            string nombre = !string.IsNullOrWhiteSpace(usuario.Nombre)
                ? usuario.Nombre.Trim()
                : (medico != null ? (medico.Nombre ?? string.Empty).Trim() : string.Empty);

            string apellido = !string.IsNullOrWhiteSpace(usuario.Apellido)
                ? usuario.Apellido.Trim()
                : string.Empty;

            plantillaCorreo = plantillaCorreo.Replace("{{COLOR}}", color);
            plantillaCorreo = plantillaCorreo.Replace("{{ROL}}", HttpUtility.HtmlEncode(ObtenerNombreRol()));
            plantillaCorreo = plantillaCorreo.Replace("{{DESCRIPCION_ROL}}", HttpUtility.HtmlEncode(descripcionRol));
            plantillaCorreo = plantillaCorreo.Replace("{{NOMBRE}}", HttpUtility.HtmlEncode(nombre));
            plantillaCorreo = plantillaCorreo.Replace("{{APELLIDO}}", HttpUtility.HtmlEncode(apellido));
            plantillaCorreo = plantillaCorreo.Replace("{{NOMBRE_USUARIO}}", HttpUtility.HtmlEncode(usuario.NombreUsuario ?? string.Empty));
            plantillaCorreo = plantillaCorreo.Replace("{{EMAIL}}", HttpUtility.HtmlEncode(usuario.Email ?? string.Empty));
            plantillaCorreo = plantillaCorreo.Replace("{{URL_INGRESO}}", HttpUtility.HtmlAttributeEncode(urlIngreso ?? string.Empty));

            if (!string.IsNullOrWhiteSpace(contrasenaInicial))
            {
                plantillaCorreo = plantillaCorreo.Replace("{{CONTRASENA}}", HttpUtility.HtmlEncode(contrasenaInicial));
            }

            if (usuario.TipoUsuario == TipoUsuario.Medico && medico != null)
            {
                string turnoTrabajo = medico.TurnoTrabajo != null ? medico.TurnoTrabajo.ToString() : "Sin asignar";
                plantillaCorreo = plantillaCorreo.Replace("{{MATRICULA}}", HttpUtility.HtmlEncode(medico.Matricula ?? "Sin informar"));
                plantillaCorreo = plantillaCorreo.Replace("{{ESPECIALIDADES}}", HttpUtility.HtmlEncode(medico.EspecialidadesTexto));
                plantillaCorreo = plantillaCorreo.Replace("{{TURNO_TRABAJO}}", HttpUtility.HtmlEncode(turnoTrabajo));
            }
        }

        public string ProcesarPlantilla()
        {
            PreProcesamiento();
            ReemplazarVariables();
            return plantillaCorreo;
        }
    }
}

