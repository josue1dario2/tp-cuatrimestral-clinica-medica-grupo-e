using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using dominio;

namespace Clinica_Medica_Grupo_e
{
    public static class Seguridad
    {
        public static bool sesionActiva(object user)
        {
            Usuario usuario = user as Usuario;
            return usuario != null && usuario.Id != 0;
        }

        public static bool esAdmin(object user)
        {
            Usuario usuario = user as Usuario;
            return usuario != null && usuario.TipoUsuario == TipoUsuario.Admin;
        }

        public static void RedirigirSeguro(Page page, string url)
        {
            if (page == null)
                return;

            page.Response.Redirect(url, false);
            HttpContext contexto = page.Context ?? HttpContext.Current;
            if (contexto != null && contexto.ApplicationInstance != null)
                contexto.ApplicationInstance.CompleteRequest();
        }

        public static bool RequiereSesion(Page page)
        {
            if (page == null || page.Session == null || !sesionActiva(page.Session["Usuario"]))
            {
                if (page != null && page.Session != null)
                    page.Session["MensajeLogin"] = "Debés iniciar sesión para acceder al sistema.";

                RedirigirSeguro(page, "~/Login.aspx");
                return false;
            }

            return true;
        }

        public static bool RequiereAdmin(Page page)
        {
            if (!RequiereSesion(page))
                return false;

            Usuario usuario = page.Session["Usuario"] as Usuario;
            if (usuario.TipoUsuario != TipoUsuario.Admin)
            {
                RedirigirSeguro(page, ObtenerInicioPorRol(usuario.TipoUsuario));
                return false;
            }

            return true;
        }

        public static bool RequiereAdminORecep(Page page)
        {
            if (!RequiereSesion(page))
                return false;

            Usuario usuario = page.Session["Usuario"] as Usuario;
            if (usuario.TipoUsuario != TipoUsuario.Admin &&
                usuario.TipoUsuario != TipoUsuario.Recepcionista)
            {
                RedirigirSeguro(page, ObtenerInicioPorRol(usuario.TipoUsuario));
                return false;
            }

            return true;
        }

        public static bool RequiereMedico(Page page)
        {
            if (!RequiereSesion(page))
                return false;

            Usuario usuario = page.Session["Usuario"] as Usuario;
            if (usuario.TipoUsuario != TipoUsuario.Medico)
            {
                RedirigirSeguro(page, ObtenerInicioPorRol(usuario.TipoUsuario));
                return false;
            }

            return true;
        }

        private static string ObtenerInicioPorRol(TipoUsuario tipoUsuario)
        {
            switch (tipoUsuario)
            {
                case TipoUsuario.Admin:
                case TipoUsuario.Recepcionista:
                    return "~/InicioAdmin.aspx";
                case TipoUsuario.Medico:
                    return "~/InicioMedico.aspx";
                default:
                    return "~/Login.aspx";
            }
        }
    }
}

