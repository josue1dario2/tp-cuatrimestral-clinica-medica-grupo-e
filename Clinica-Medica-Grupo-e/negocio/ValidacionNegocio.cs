using System;

namespace negocio
{
    public static class ValidacionNegocio
    {
        public static bool EsIdValido(int id)
        {
            return id > 0;
        }

        public static void RequerirNoNulo(object entidad, string nombreParametro, string mensaje)
        {
            if (entidad == null)
                throw new ArgumentNullException(nombreParametro, mensaje);
        }

        public static void RequerirIdPositivo(int id, string nombreParametro, string mensaje)
        {
            if (id <= 0)
                throw new ArgumentException(mensaje, nombreParametro);
        }

        public static void RequerirTexto(string valor, string nombreParametro, string mensaje)
        {
            if (string.IsNullOrWhiteSpace(valor))
                throw new ArgumentException(mensaje, nombreParametro);
        }

        public static void RequerirRangoEntero(int valor, int min, int max, string nombreParametro, string mensaje)
        {
            if (valor < min || valor > max)
                throw new ArgumentException(mensaje, nombreParametro);
        }
    }
}
