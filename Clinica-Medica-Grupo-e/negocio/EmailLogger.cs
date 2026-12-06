using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Net.Mail;
using System.Text;
using System.Web;

namespace negocio
{
    public class RegistroEnvioEmail
    {
        public DateTime Fecha { get; set; }
        public string Estado { get; set; }
        public string Tipo { get; set; }
        public string Destinatario { get; set; }
        public string Asunto { get; set; }
        public string Detalle { get; set; }
    }

    public static class EmailLogger
    {
        private static readonly object LockObj = new object();

        public static string RutaLogOverride { get; set; }

        public static string ObtenerRutaLog()
        {
            if (!string.IsNullOrWhiteSpace(RutaLogOverride))
                return RutaLogOverride;

            if (HttpContext.Current != null && HttpContext.Current.Server != null)
                return HttpContext.Current.Server.MapPath("~/App_Data/email.log");

            return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "App_Data", "email.log");
        }

        public static string ObtenerRutaHistorial()
        {
            string rutaLog = ObtenerRutaLog();
            string directorio = Path.GetDirectoryName(rutaLog);
            return Path.Combine(directorio, "email-historial.log");
        }

        public static void Info(string etapa, string mensaje)
        {
            Escribir("INFO", etapa, mensaje);
        }

        public static void Error(string etapa, string mensaje, Exception ex = null)
        {
            Escribir("ERROR", etapa, FormatearErrorDetallado(mensaje, ex));
        }

        public static string FormatearResumenError(Exception ex)
        {
            if (ex == null) return "Error desconocido.";

            StringBuilder sb = new StringBuilder();
            Exception actual = ex;
            while (actual != null)
            {
                if (sb.Length > 0) sb.Append(" -> ");
                sb.Append(actual.GetType().Name).Append(": ").Append(actual.Message);
                SmtpException smtpEx = actual as SmtpException;
                if (smtpEx != null)
                    sb.Append(" [StatusCode=").Append(smtpEx.StatusCode).Append("]");
                actual = actual.InnerException;
            }
            return sb.ToString();
        }

        public static void RegistrarEnvio(string estado, string tipo, string destinatario, string asunto, string detalle)
        {
            try
            {
                string ruta = ObtenerRutaHistorial();
                AsegurarDirectorio(ruta);

                string linea = string.Join("\t", new[]
                {
                    DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture),
                    LimpiarCampo(estado),
                    LimpiarCampo(tipo),
                    LimpiarCampo(destinatario),
                    LimpiarCampo(asunto),
                    LimpiarCampo(detalle)
                });

                lock (LockObj)
                {
                    File.AppendAllText(ruta, linea + Environment.NewLine, Encoding.UTF8);
                }
            }
            catch
            {
                // Nunca interrumpir el flujo por fallos de disco al escribir historial.
            }
        }

        public static List<RegistroEnvioEmail> ListarHistorial(int maxRegistros = 200)
        {
            List<RegistroEnvioEmail> lista = new List<RegistroEnvioEmail>();

            try
            {
                string ruta = ObtenerRutaHistorial();
                if (!File.Exists(ruta))
                    return lista;

                string[] lineas;
                lock (LockObj)
                {
                    lineas = File.ReadAllLines(ruta, Encoding.UTF8);
                }

                for (int i = lineas.Length - 1; i >= 0 && lista.Count < maxRegistros; i--)
                {
                    if (string.IsNullOrWhiteSpace(lineas[i]))
                        continue;

                    string[] partes = lineas[i].Split('\t');
                    if (partes.Length < 6)
                        continue;

                    DateTime fecha;
                    if (!DateTime.TryParseExact(partes[0], "yyyy-MM-dd HH:mm:ss",
                        CultureInfo.InvariantCulture, DateTimeStyles.None, out fecha))
                    {
                        fecha = DateTime.MinValue;
                    }

                    lista.Add(new RegistroEnvioEmail
                    {
                        Fecha = fecha,
                        Estado = partes[1],
                        Tipo = partes[2],
                        Destinatario = partes[3],
                        Asunto = partes[4],
                        Detalle = partes[5]
                    });
                }
            }
            catch
            {
                // Devolver lo que se pudo leer.
            }

            return lista;
        }

        public static string LeerLogTecnico(int maxLineas = 80)
        {
            try
            {
                string ruta = ObtenerRutaLog();
                if (!File.Exists(ruta))
                    return string.Empty;

                string[] lineas;
                lock (LockObj)
                {
                    lineas = File.ReadAllLines(ruta, Encoding.UTF8);
                }

                int inicio = Math.Max(0, lineas.Length - maxLineas);
                StringBuilder sb = new StringBuilder();
                for (int i = inicio; i < lineas.Length; i++)
                    sb.AppendLine(lineas[i]);

                return sb.ToString();
            }
            catch
            {
                return string.Empty;
            }
        }

        public static void LimpiarHistorial()
        {
            try
            {
                lock (LockObj)
                {
                    string rutaHistorial = ObtenerRutaHistorial();
                    if (File.Exists(rutaHistorial))
                        File.Delete(rutaHistorial);

                    string rutaLog = ObtenerRutaLog();
                    if (File.Exists(rutaLog))
                        File.Delete(rutaLog);
                }
            }
            catch
            {
                // Ignorar errores al limpiar logs.
            }
        }

        public static string Enmascarar(string valor)
        {
            if (string.IsNullOrEmpty(valor)) return "(vacio)";
            if (valor.Length <= 6) return "***";
            return valor.Substring(0, 4) + "***" + valor.Substring(valor.Length - 2);
        }

        private static string LimpiarCampo(string texto)
        {
            if (string.IsNullOrEmpty(texto)) return "-";
            return texto.Replace("\t", " ").Replace("\r", " ").Replace("\n", " ").Trim();
        }

        private static string FormatearErrorDetallado(string mensaje, Exception ex)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append(mensaje);

            Exception actual = ex;
            int nivel = 0;
            while (actual != null)
            {
                sb.AppendLine();
                sb.AppendFormat("  [Excepcion nivel {0}] {1}: {2}", nivel, actual.GetType().FullName, actual.Message);
                SmtpException smtpEx = actual as SmtpException;
                if (smtpEx != null)
                    sb.AppendFormat(" (StatusCode={0})", smtpEx.StatusCode);

                actual = actual.InnerException;
                nivel++;
            }

            if (ex != null && !string.IsNullOrWhiteSpace(ex.StackTrace))
            {
                sb.AppendLine();
                sb.Append("  StackTrace: ").Append(ex.StackTrace.Replace(Environment.NewLine, " | "));
            }

            return sb.ToString();
        }

        private static void AsegurarDirectorio(string rutaArchivo)
        {
            string directorio = Path.GetDirectoryName(rutaArchivo);
            if (!string.IsNullOrEmpty(directorio) && !Directory.Exists(directorio))
                Directory.CreateDirectory(directorio);
        }

        private static void Escribir(string nivel, string etapa, string mensaje)
        {
            string linea = string.Format("[{0:yyyy-MM-dd HH:mm:ss}] [{1}] [{2}] {3}",
                DateTime.Now, nivel, etapa, mensaje);

            Debug.WriteLine(linea);

            try
            {
                string ruta = ObtenerRutaLog();
                AsegurarDirectorio(ruta);

                lock (LockObj)
                {
                    File.AppendAllText(ruta, linea + Environment.NewLine, Encoding.UTF8);
                }
            }
            catch
            {
                // Nunca romper el flujo principal si falla la escritura del log.
            }
        }
    }
}

