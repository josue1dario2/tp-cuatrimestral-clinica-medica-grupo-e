using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using dominio;

namespace negocio
{
    public class EspecialidadNegocio
    {
        public List<Especialidad> listar(string id = "")
        {
            List<Especialidad> lista = new List<Especialidad>();
            AccesoDatos datos = new AccesoDatos();

            try
            {
                datos.setearProcedimiento("storedListarEspecialidades");
                datos.ejecutarLectura();

                while (datos.Lector.Read())
                {
                    Especialidad especialidad = new Especialidad();
                    especialidad.Id = (int)datos.Lector["Id"];
                    especialidad.Descripcion = (string)datos.Lector["Descripcion"];
                    especialidad.Activo = (bool)datos.Lector["Activo"];

                    if (string.IsNullOrEmpty(id) || especialidad.Id.ToString() == id)
                    {
                        lista.Add(especialidad);
                    }
                }

                return lista;
            }
            finally
            {
                datos.cerrarConexion();
            }
        }

        public Especialidad buscarPorId(int id)
        {
            if (!ValidacionNegocio.EsIdValido(id))
                return null;

            List<Especialidad> lista = listar(id.ToString());
            return lista.Count > 0 ? lista[0] : null;
        }

        public bool existe(string descripcion, int id = 0)
        {
            if (string.IsNullOrWhiteSpace(descripcion))
                return false;

            AccesoDatos datos = new AccesoDatos();
            try
            {
                string consulta = "SELECT COUNT(1) FROM ESPECIALIDADES WHERE LTRIM(RTRIM(LOWER(Descripcion))) = LTRIM(RTRIM(LOWER(@Descripcion)))";
                if (id > 0)
                {
                    consulta += " AND Id <> @Id";
                    datos.setearParametro("@Id", id);
                }

                datos.setearConsulta(consulta);
                datos.setearParametro("@Descripcion", descripcion.Trim());
                datos.ejecutarLectura();

                if (datos.Lector.Read())
                {
                    return Convert.ToInt32(datos.Lector[0]) > 0;
                }
                return false;
            }
            finally
            {
                datos.cerrarConexion();
            }
        }

        public void agregar(Especialidad nuevo)
        {
            ValidacionNegocio.RequerirNoNulo(nuevo, "nuevo", "Los datos de la especialidad son obligatorios.");
            ValidacionNegocio.RequerirTexto(nuevo.Descripcion, "nuevo", "La descripción de la especialidad es obligatoria.");

            if (existe(nuevo.Descripcion))
            {
                throw new Exception("Ya existe una especialidad registrada con la descripción '" + nuevo.Descripcion.Trim() + "'.");
            }

            AccesoDatos datos = new AccesoDatos();

            try
            {
                datos.setearProcedimiento("storedAltaEspecialidad");
                datos.setearParametro("@Descripcion", nuevo.Descripcion.Trim());
                datos.ejecutarAccion();
            }
            finally
            {
                datos.cerrarConexion();
            }
        }

        public void modificar(Especialidad mod)
        {
            ValidacionNegocio.RequerirNoNulo(mod, "mod", "Los datos de la especialidad son obligatorios.");
            ValidacionNegocio.RequerirIdPositivo(mod.Id, "mod", "El identificador de la especialidad debe ser mayor a cero.");
            ValidacionNegocio.RequerirTexto(mod.Descripcion, "mod", "La descripción de la especialidad es obligatoria.");

            if (existe(mod.Descripcion, mod.Id))
            {
                throw new Exception("Ya existe otra especialidad registrada con la descripción '" + mod.Descripcion.Trim() + "'.");
            }

            AccesoDatos datos = new AccesoDatos();

            try
            {
                datos.setearProcedimiento("storedModificarEspecialidad");
                datos.setearParametro("@Id", mod.Id);
                datos.setearParametro("@Descripcion", mod.Descripcion.Trim());
                datos.ejecutarAccion();
            }
            finally
            {
                datos.cerrarConexion();
            }
        }

        public void eliminar(int id)
        {
            ValidacionNegocio.RequerirIdPositivo(id, "id", "El identificador de la especialidad debe ser mayor a cero.");

            AccesoDatos datos = new AccesoDatos();

            try
            {
                datos.setearProcedimiento("storedEliminarEspecialidad");
                datos.setearParametro("@Id", id);
                datos.ejecutarAccion();
            }
            finally
            {
                datos.cerrarConexion();
            }
        }
    }
}
