using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.Security;
using dominio;
namespace negocio
{
    public class UsuarioNegocio
    {


        public List<Usuario> ListarUsuarios()
        {
            List<Usuario> Lista = new List<Usuario>();
            AccesoDatos datos = new AccesoDatos();

            try
            {

                datos.setearProcedimiento("StoredListarUsuarios");
                datos.ejecutarLectura();

                while (datos.Lector.Read())
                {
                    Usuario usuarios = new Usuario();

                    usuarios.Id = (int)datos.Lector["Id"];
                    usuarios.Email = (string)datos.Lector["Email"];

                    usuarios.TipoUsuario = (TipoUsuario)datos.Lector["TipoUsuario"];
                    usuarios.Activo = (bool)datos.Lector["Activo"];
                    usuarios.NombreUsuario = (string)datos.Lector["NombreUsuario"];

                    if (!(datos.Lector["UltimaConexion"] is DBNull))
                        usuarios.UltimaConexion = (DateTime)datos.Lector["UltimaConexion"];

                    if (!(datos.Lector["Nombre"] is DBNull))
                        usuarios.Nombre = (string)datos.Lector["Nombre"];

                    if (!(datos.Lector["Apellido"] is DBNull))
                        usuarios.Apellido = (string)datos.Lector["Apellido"];

                    Lista.Add(usuarios);
                }
            }
            finally { datos.cerrarConexion(); }

            return Lista;
        }

        public Usuario BuscarPorID(int id)
        {
            if (!ValidacionNegocio.EsIdValido(id))
                return null;

            List<Usuario> Lista = ListarUsuarios();
            return Lista.FirstOrDefault(m => m.Id == id);
        }

        public void RegistrarUsuario(Usuario nuevo, int? idMedico)
        {
            ValidacionNegocio.RequerirNoNulo(nuevo, "nuevo", "Los datos del usuario son obligatorios.");
            ValidacionNegocio.RequerirTexto(nuevo.NombreUsuario, "nuevo", "El nombre de usuario es obligatorio.");
            ValidacionNegocio.RequerirTexto(nuevo.Email, "nuevo", "El correo electrónico es obligatorio.");
            ValidacionNegocio.RequerirTexto(nuevo.Pass, "nuevo", "La contraseña es obligatoria.");

            if (!Enum.IsDefined(typeof(TipoUsuario), nuevo.TipoUsuario))
                throw new ArgumentException("El tipo de usuario indicado no es válido.", "nuevo");

            if (idMedico.HasValue)
                ValidacionNegocio.RequerirIdPositivo(idMedico.Value, "idMedico", "El identificador del médico asociado debe ser mayor a cero.");

            AccesoDatos datos = new AccesoDatos();
            try
            {
                datos.setearProcedimiento("StoredRegistrarUsuario");

                datos.setearParametro("@Nombreusuario", nuevo.NombreUsuario);
                datos.setearParametro("@Email", nuevo.Email);
                datos.setearParametro("@Pass", nuevo.Pass);
                datos.setearParametro("@TipoUsuario", (int)nuevo.TipoUsuario);

                if (idMedico == null)
                    datos.setearParametro("@IdMedico", DBNull.Value);
                else
                    datos.setearParametro("@IdMedico", idMedico);

                datos.ejecutarAccion();
            }
            finally { datos.cerrarConexion(); }
        }

        public void ModificarUsuario(Usuario modificado)
        {
            ValidacionNegocio.RequerirNoNulo(modificado, "modificado", "Los datos del usuario son obligatorios.");
            ValidacionNegocio.RequerirIdPositivo(modificado.Id, "modificado", "El identificador del usuario debe ser mayor a cero.");
            ValidacionNegocio.RequerirTexto(modificado.NombreUsuario, "modificado", "El nombre de usuario es obligatorio.");
            ValidacionNegocio.RequerirTexto(modificado.Email, "modificado", "El correo electrónico es obligatorio.");
            ValidacionNegocio.RequerirTexto(modificado.Pass, "modificado", "La contraseña es obligatoria.");

            AccesoDatos datos = new AccesoDatos();
            try
            {
                datos.setearProcedimiento("StoredModificarUsuario");
                datos.setearParametro("@pass", modificado.Pass);
                datos.setearParametro("@nombreUsuario", modificado.NombreUsuario);
                datos.setearParametro("@Email", modificado.Email);
                datos.setearParametro("@Id", modificado.Id);

                datos.ejecutarAccion();
            }
            finally { datos.cerrarConexion(); }
        }

        public void modificarEstado(int id)
        {
            ValidacionNegocio.RequerirIdPositivo(id, "id", "El identificador del usuario debe ser mayor a cero.");

            AccesoDatos datos = new AccesoDatos();
            try
            {
                datos.setearProcedimiento("StoredModificarEstadoUsuario");
                datos.setearParametro("@Id", id);
                datos.ejecutarAccion();
            }
            finally { datos.cerrarConexion(); }
        }

        public void ActualizarUltimaConexion(int id)
        {
            ValidacionNegocio.RequerirIdPositivo(id, "id", "El identificador del usuario debe ser mayor a cero.");

            AccesoDatos datos = new AccesoDatos();
            try
            {
                datos.setearProcedimiento("StoredActualizarUltimaConexion");
                datos.setearParametro("@Id", id);
                datos.ejecutarAccion();
            }
            finally { datos.cerrarConexion(); }
        }

        public List<Usuario> AplicarFiltros(string texto, int? rol, bool? activo)
        {
            List<Usuario> lista = new List<Usuario>();
            AccesoDatos datos = new AccesoDatos();
            try
            {
                datos.setearProcedimiento("FiltrarUsuarios");
                datos.setearParametro("@Texto", texto ?? "");
                datos.setearParametro("@Rol", rol == null ? (object)DBNull.Value : rol);
                datos.setearParametro("@Activo", activo == null ? (object)DBNull.Value : activo);

                datos.ejecutarLectura();

                while (datos.Lector.Read())
                {
                    Usuario usuarios = new Usuario();

                    usuarios.Id = (int)datos.Lector["Id"];
                    usuarios.Email = (string)datos.Lector["Email"];
                    usuarios.TipoUsuario = (TipoUsuario)datos.Lector["TipoUsuario"];
                    usuarios.Activo = (bool)datos.Lector["Activo"];
                    usuarios.NombreUsuario = (string)datos.Lector["NombreUsuario"];

                    if (!(datos.Lector["UltimaConexion"] is DBNull))
                        usuarios.UltimaConexion = (DateTime)datos.Lector["UltimaConexion"];

                    if (!(datos.Lector["Nombre"] is DBNull))
                        usuarios.Nombre = (string)datos.Lector["Nombre"];

                    if (!(datos.Lector["Apellido"] is DBNull))
                        usuarios.Apellido = (string)datos.Lector["Apellido"];

                    lista.Add(usuarios);
                }

                return lista;
            }
            finally { datos.cerrarConexion(); }
        }

        public Usuario StoredBuscarPorID(int id)
        {
            if (!ValidacionNegocio.EsIdValido(id))
                return null;

            Usuario buscado = null;
            AccesoDatos datos = new AccesoDatos();
            try
            {
                datos.setearProcedimiento("StoredBuscarPorID");
                datos.setearParametro("@IdABuscar", id);
                datos.ejecutarLectura();

                if (datos.Lector.Read())
                {
                    Usuario usuario = new Usuario();
                    usuario.Id = (int)datos.Lector["Id"];
                    usuario.NombreUsuario = (string)datos.Lector["Nombreusuario"];
                    usuario.Email = (string)datos.Lector["Email"];
                    usuario.TipoUsuario = (TipoUsuario)(int)datos.Lector["TipoUsuario"];
                    usuario.Activo = (bool)datos.Lector["Activo"];
                    usuario.Pass = (string)datos.Lector["Pass"];
                    usuario.Nombre = datos.Lector["Nombre"] == DBNull.Value
                        ? null : (string)datos.Lector["Nombre"];
                    usuario.Apellido = datos.Lector["Apellido"] == DBNull.Value
                        ? null : (string)datos.Lector["Apellido"];
                    usuario.UltimaConexion = datos.Lector["UltimaConexion"] == DBNull.Value
                        ? (DateTime?)null : (DateTime)datos.Lector["UltimaConexion"];

                    buscado = usuario;
                }
            }
            finally { datos.cerrarConexion(); }

            return buscado;
        }

        public Usuario BuscarUsuarioPorNombreUsuario(string nombreUsuario)
        {
            if (string.IsNullOrWhiteSpace(nombreUsuario))
                return null;

            AccesoDatos datos = new AccesoDatos();
            Usuario aBuscar = null;

            try
            {
                datos.setearProcedimiento("StoredBuscarUsuarioPorNombreUsuario");
                datos.setearParametro("@NombreUsuario", nombreUsuario);
                datos.ejecutarLectura();

                while (datos.Lector.Read())
                {
                    Usuario usuario = new Usuario();

                    usuario.Id = (int)datos.Lector["Id"];
                    usuario.NombreUsuario = (string)datos.Lector["NombreUsuario"];
                    usuario.Email = (string)datos.Lector["Email"];
                    usuario.Pass = (string)datos.Lector["Pass"];
                    usuario.TipoUsuario = (TipoUsuario)(int)datos.Lector["TipoUsuario"];
                    usuario.Activo = (bool)datos.Lector["Activo"];

                    if (datos.Lector["Nombre"] != DBNull.Value)
                        usuario.Nombre = (string)datos.Lector["Nombre"];

                    if (datos.Lector["Apellido"] != DBNull.Value)
                        usuario.Apellido = (string)datos.Lector["Apellido"];

                    if (datos.Lector["UltimaConexion"] != DBNull.Value)
                        usuario.UltimaConexion = (DateTime)datos.Lector["UltimaConexion"];

                    aBuscar = usuario;
                }

                return aBuscar;
            }
            finally { datos.cerrarConexion(); }
        }


        public Usuario Login(string NombreUsuario, string Pass)
        {
            if (string.IsNullOrWhiteSpace(NombreUsuario) || Pass == null)
                return null;

            string identificador = NombreUsuario.Trim();
            Usuario usuario = BuscarUsuarioPorNombreUsuario(identificador);
            if (usuario == null)
                usuario = BuscarActivoPorUsuarioOEmail(identificador);

            if (usuario == null)
                return null;

            if (!usuario.Activo)
                return null;

            if (usuario.Pass != Pass)
                return null;

            return usuario;
        }

        private const string PropositoTokenRecuperacion = "ClinicaMedica.RecuperarPass.v1";

        public Usuario BuscarActivoPorUsuarioOEmail(string identificador)
        {
            if (string.IsNullOrWhiteSpace(identificador))
                return null;

            string valor = identificador.Trim();
            List<Usuario> todos = ListarUsuarios();
            Usuario coincidencia = todos.FirstOrDefault(u =>
                u.Activo &&
                (string.Equals(u.NombreUsuario, valor, StringComparison.OrdinalIgnoreCase) ||
                 string.Equals(u.Email, valor, StringComparison.OrdinalIgnoreCase)));

            if (coincidencia == null)
                return null;

            Usuario completo = StoredBuscarPorID(coincidencia.Id);
            return (completo != null && completo.Activo) ? completo : null;
        }

        public string GenerarTokenRecuperacion(Usuario usuario, int minutosValidez = 30)
        {
            ValidacionNegocio.RequerirNoNulo(usuario, "usuario", "El usuario es obligatorio.");
            ValidacionNegocio.RequerirIdPositivo(usuario.Id, "usuario", "El identificador de usuario no es válido.");

            Usuario completo = string.IsNullOrEmpty(usuario.Pass) ? StoredBuscarPorID(usuario.Id) : usuario;
            if (completo == null || !completo.Activo)
                throw new InvalidOperationException("El usuario no existe o no se encuentra activo.");

            long expiraTicks = DateTime.UtcNow.AddMinutes(minutosValidez).Ticks;
            string huella = CalcularHuellaClave(completo.Id, completo.Pass);
            string payload = string.Format(CultureInfo.InvariantCulture, "{0}|{1}|{2}", completo.Id, expiraTicks, huella);

            byte[] protegido = MachineKey.Protect(Encoding.UTF8.GetBytes(payload), PropositoTokenRecuperacion);
            return HttpServerUtility.UrlTokenEncode(protegido);
        }

        public Usuario ValidarTokenRecuperacion(string token)
        {
            if (string.IsNullOrWhiteSpace(token))
                return null;

            try
            {
                byte[] protegido = HttpServerUtility.UrlTokenDecode(token.Trim());
                if (protegido == null || protegido.Length == 0)
                    return null;

                byte[] bytesPlano = MachineKey.Unprotect(protegido, PropositoTokenRecuperacion);
                string payload = Encoding.UTF8.GetString(bytesPlano);
                string[] partes = payload.Split('|');
                if (partes.Length != 3)
                    return null;

                int idUsuario;
                long expiraTicks;
                if (!int.TryParse(partes[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out idUsuario) ||
                    !long.TryParse(partes[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out expiraTicks))
                    return null;

                if (DateTime.UtcNow.Ticks > expiraTicks)
                    return null;

                Usuario actual = StoredBuscarPorID(idUsuario);
                if (actual == null || !actual.Activo)
                    return null;

                string huellaActual = CalcularHuellaClave(actual.Id, actual.Pass);
                if (!string.Equals(huellaActual, partes[2], StringComparison.Ordinal))
                    return null;

                return actual;
            }
            catch
            {
                return null;
            }
        }

        public Usuario RestablecerContrasenaConToken(string token, string nuevaContrasena)
        {
            ValidacionNegocio.RequerirTexto(nuevaContrasena, "nuevaContrasena", "La nueva contraseña es obligatoria.");
            if (nuevaContrasena.Trim().Length < 4)
                throw new ArgumentException("La contraseña debe tener al menos 4 caracteres.");

            Usuario usuario = ValidarTokenRecuperacion(token);
            if (usuario == null)
                return null;

            usuario.Pass = nuevaContrasena;
            ModificarUsuario(usuario);
            return usuario;
        }

        private static string CalcularHuellaClave(int idUsuario, string passActual)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] hash = sha.ComputeHash(Encoding.UTF8.GetBytes(idUsuario + ":" + (passActual ?? string.Empty)));
                return Convert.ToBase64String(hash);
            }
        }
    }
}
