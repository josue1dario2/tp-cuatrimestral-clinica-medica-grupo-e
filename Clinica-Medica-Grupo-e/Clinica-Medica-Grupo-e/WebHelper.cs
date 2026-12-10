using System.Web.UI;

namespace Clinica_Medica_Grupo_e
{
    public static class WebHelper
    {
        public static bool TieneParametroQueryString(Page page, string nombreParametro)
        {
            if (page == null || page.Request == null || string.IsNullOrWhiteSpace(nombreParametro))
                return false;

            return page.Request.QueryString[nombreParametro] != null;
        }

        public static bool TryObtenerIdQueryString(Page page, string nombreParametro, out int id)
        {
            id = 0;
            if (page == null || page.Request == null || string.IsNullOrWhiteSpace(nombreParametro))
                return false;

            int parsed;
            if (!int.TryParse(page.Request.QueryString[nombreParametro], out parsed) || parsed <= 0)
                return false;

            id = parsed;
            return true;
        }

        public static bool ConsumirIdSesion(Page page, string clave, out int id)
        {
            id = 0;
            if (page == null || page.Session == null || string.IsNullOrWhiteSpace(clave))
                return false;

            object valor = page.Session[clave];
            page.Session.Remove(clave);

            if (valor is int && (int)valor > 0)
            {
                id = (int)valor;
                return true;
            }

            return false;
        }

        public static void GuardarMensajeFlash(Page page, string clave, string mensaje)
        {
            if (page == null || page.Session == null || string.IsNullOrWhiteSpace(clave))
                return;

            page.Session[clave] = mensaje;
        }

        public static string ConsumirMensajeFlash(Page page, string clave)
        {
            if (page == null || page.Session == null || string.IsNullOrWhiteSpace(clave))
                return null;

            string mensaje = page.Session[clave] as string;
            page.Session.Remove(clave);
            return mensaje;
        }
    }
}
