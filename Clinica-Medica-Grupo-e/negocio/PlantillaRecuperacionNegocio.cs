using dominio;
using System;
using System.IO;
using System.Web;

namespace negocio
{
    internal class PlantillaRecuperacionNegocio
    {
        private const string UrlPlantilla = "~/Plantillas/RecuperarContrasena.html";
        private readonly Usuario usuario;
        private readonly string urlRecuperacion;
        private readonly int minutosValidez;
        private string plantillaCorreo;

        public PlantillaRecuperacionNegocio(Usuario usuario, string urlRecuperacion, int minutosValidez)
        {
            this.usuario = usuario;
            this.urlRecuperacion = urlRecuperacion;
            this.minutosValidez = minutosValidez;

            string ruta = (HttpContext.Current != null && HttpContext.Current.Server != null)
                ? HttpContext.Current.Server.MapPath(UrlPlantilla)
                : Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Plantillas", "RecuperarContrasena.html");

            this.plantillaCorreo = File.ReadAllText(ruta);
        }

        public string ObtenerAsunto()
        {
            return "Restablecer contraseña - Clínica Médica";
        }

        public string ProcesarPlantilla()
        {
            string nombreVisible = !string.IsNullOrWhiteSpace(usuario.Nombre)
                ? (usuario.Nombre + " " + (usuario.Apellido ?? string.Empty)).Trim()
                : usuario.NombreUsuario;

            plantillaCorreo = plantillaCorreo.Replace("{{NOMBRE}}", HttpUtility.HtmlEncode(nombreVisible ?? string.Empty));
            plantillaCorreo = plantillaCorreo.Replace("{{NOMBRE_USUARIO}}", HttpUtility.HtmlEncode(usuario.NombreUsuario ?? string.Empty));
            plantillaCorreo = plantillaCorreo.Replace("{{EMAIL}}", HttpUtility.HtmlEncode(usuario.Email ?? string.Empty));
            plantillaCorreo = plantillaCorreo.Replace("{{URL_RECUPERACION}}", HttpUtility.HtmlAttributeEncode(urlRecuperacion ?? string.Empty));
            plantillaCorreo = plantillaCorreo.Replace("{{MINUTOS_VALIDEZ}}", minutosValidez.ToString());

            return plantillaCorreo;
        }
    }
}

