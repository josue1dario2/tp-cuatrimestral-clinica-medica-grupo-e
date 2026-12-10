using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.Net;
using System.Net.Http;
using System.Web.Script.Serialization;

namespace negocio
{
    /// <summary>
    /// Consulta y cachea los feriados nacionales de Argentina (vía API pública con respaldo offline)
    /// y valida que las fechas de atención de la clínica sean días hábiles de lunes a viernes.
    /// </summary>
    public static class FeriadoService
    {
        private class EntradaCache
        {
            public Dictionary<DateTime, string> Feriados { get; set; }
            public DateTime ExpiraUtc { get; set; }
        }

        private static readonly HttpClient ClienteHttp = CrearClienteHttp();
        private static readonly ConcurrentDictionary<int, EntradaCache> CachePorAnio =
            new ConcurrentDictionary<int, EntradaCache>();

        private static HttpClient CrearClienteHttp()
        {
            ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
            HttpClient client = new HttpClient();
            client.Timeout = TimeSpan.FromSeconds(4);
            client.DefaultRequestHeaders.UserAgent.ParseAdd("ClinicaMedicaGrupoE/1.0");
            return client;
        }

        public static bool EsFinDeSemana(DateTime fecha)
        {
            return fecha.DayOfWeek == DayOfWeek.Saturday || fecha.DayOfWeek == DayOfWeek.Sunday;
        }

        public static bool EsFeriado(DateTime fecha, out string nombreFeriado)
        {
            Dictionary<DateTime, string> feriados = ObtenerMapaAnio(fecha.Year);
            return feriados.TryGetValue(fecha.Date, out nombreFeriado);
        }

        public static bool EsDiaHabilClinica(DateTime fecha, out string motivoNoHabil)
        {
            if (fecha.DayOfWeek == DayOfWeek.Saturday)
            {
                motivoNoHabil = "Los turnos solo se otorgan de lunes a viernes (la fecha elegida es sábado).";
                return false;
            }

            if (fecha.DayOfWeek == DayOfWeek.Sunday)
            {
                motivoNoHabil = "Los turnos solo se otorgan de lunes a viernes (la fecha elegida es domingo).";
                return false;
            }

            string nombreFeriado;
            if (EsFeriado(fecha, out nombreFeriado))
            {
                motivoNoHabil = string.Format("No se otorgan turnos en días feriados ({0:dd/MM/yyyy} - {1}).",
                    fecha.Date, nombreFeriado);
                return false;
            }

            motivoNoHabil = null;
            return true;
        }

        public static DateTime ObtenerProximoDiaHabil(DateTime desde)
        {
            DateTime candidato = desde.Date;
            string motivo;
            for (int i = 0; i < 30; i++)
            {
                if (EsDiaHabilClinica(candidato, out motivo))
                    return candidato;
                candidato = candidato.AddDays(1);
            }
            return candidato;
        }

        private static Dictionary<DateTime, string> ObtenerMapaAnio(int anio)
        {
            EntradaCache actual;
            if (CachePorAnio.TryGetValue(anio, out actual) && actual != null && DateTime.UtcNow < actual.ExpiraUtc)
                return actual.Feriados;

            bool desdeApi = true;
            Dictionary<DateTime, string> feriados = ConsultarArgentinaDatosApi(anio);

            if (feriados == null || feriados.Count == 0)
                feriados = ConsultarNagerDateApi(anio);

            if (feriados == null || feriados.Count == 0)
            {
                desdeApi = false;
                feriados = ObtenerFeriadosFijosOffline(anio);
            }

            EntradaCache nueva = new EntradaCache
            {
                Feriados = feriados,
                ExpiraUtc = desdeApi ? DateTime.UtcNow.AddHours(12) : DateTime.UtcNow.AddMinutes(15)
            };

            CachePorAnio[anio] = nueva;
            return feriados;
        }

        private static Dictionary<DateTime, string> ConsultarArgentinaDatosApi(int anio)
        {
            try
            {
                string url = "https://api.argentinadatos.com/v1/feriados/" + anio.ToString(CultureInfo.InvariantCulture);
                string json = DescargarJson(url);
                if (string.IsNullOrWhiteSpace(json))
                    return null;

                JavaScriptSerializer serializer = new JavaScriptSerializer();
                object[] items = serializer.Deserialize<object[]>(json);
                if (items == null || items.Length == 0)
                    return null;

                Dictionary<DateTime, string> resultado = new Dictionary<DateTime, string>();
                foreach (object item in items)
                {
                    IDictionary<string, object> obj = item as IDictionary<string, object>;
                    if (obj == null) continue;

                    string fechaStr = LeerCampo(obj, "fecha");
                    string nombre = LeerCampo(obj, "nombre");

                    DateTime fecha;
                    if (DateTime.TryParseExact(fechaStr, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out fecha))
                    {
                        resultado[fecha.Date] = string.IsNullOrWhiteSpace(nombre) ? "Feriado nacional" : nombre.Trim();
                    }
                }

                return resultado;
            }
            catch
            {
                return null;
            }
        }

        private static Dictionary<DateTime, string> ConsultarNagerDateApi(int anio)
        {
            try
            {
                string url = "https://date.nager.at/api/v3/PublicHolidays/" + anio.ToString(CultureInfo.InvariantCulture) + "/AR";
                string json = DescargarJson(url);
                if (string.IsNullOrWhiteSpace(json))
                    return null;

                JavaScriptSerializer serializer = new JavaScriptSerializer();
                object[] items = serializer.Deserialize<object[]>(json);
                if (items == null || items.Length == 0)
                    return null;

                Dictionary<DateTime, string> resultado = new Dictionary<DateTime, string>();
                foreach (object item in items)
                {
                    IDictionary<string, object> obj = item as IDictionary<string, object>;
                    if (obj == null) continue;

                    string fechaStr = LeerCampo(obj, "date");
                    string nombre = LeerCampo(obj, "localName");
                    if (string.IsNullOrWhiteSpace(nombre))
                        nombre = LeerCampo(obj, "name");

                    DateTime fecha;
                    if (DateTime.TryParseExact(fechaStr, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out fecha))
                    {
                        resultado[fecha.Date] = string.IsNullOrWhiteSpace(nombre) ? "Feriado nacional" : nombre.Trim();
                    }
                }

                return resultado;
            }
            catch
            {
                return null;
            }
        }

        private static string DescargarJson(string url)
        {
            HttpResponseMessage resp = ClienteHttp.GetAsync(url).ConfigureAwait(false).GetAwaiter().GetResult();
            if (!resp.IsSuccessStatusCode)
                return null;
            return resp.Content.ReadAsStringAsync().ConfigureAwait(false).GetAwaiter().GetResult();
        }

        private static string LeerCampo(IDictionary<string, object> dic, string clave)
        {
            object val;
            return (dic.TryGetValue(clave, out val) && val != null) ? val.ToString() : null;
        }

        private static Dictionary<DateTime, string> ObtenerFeriadosFijosOffline(int anio)
        {
            return new Dictionary<DateTime, string>
            {
                { new DateTime(anio, 1, 1), "Año Nuevo" },
                { new DateTime(anio, 3, 24), "Día Nacional de la Memoria por la Verdad y la Justicia" },
                { new DateTime(anio, 4, 2), "Día del Veterano y de los Caídos en la Guerra de Malvinas" },
                { new DateTime(anio, 5, 1), "Día del Trabajador" },
                { new DateTime(anio, 5, 25), "Día de la Revolución de Mayo" },
                { new DateTime(anio, 6, 20), "Paso a la Inmortalidad del Gral. Manuel Belgrano" },
                { new DateTime(anio, 7, 9), "Día de la Independencia" },
                { new DateTime(anio, 12, 8), "Inmaculada Concepción de María" },
                { new DateTime(anio, 12, 25), "Navidad" }
            };
        }
    }
}

