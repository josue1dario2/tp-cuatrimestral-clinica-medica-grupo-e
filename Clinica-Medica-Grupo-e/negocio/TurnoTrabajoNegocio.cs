using System;
using System.Collections.Generic;
using dominio;

namespace negocio
{
    public class TurnoTrabajoNegocio
    {
        // Solo los turnos activos. Lo usa, por ejemplo, la lista de turnos de FormularioMedico.
        public List<TurnoTrabajo> listar()
        {
            List<TurnoTrabajo> lista = new List<TurnoTrabajo>();
            AccesoDatos datos = new AccesoDatos();

            try
            {
                datos.setearProcedimiento("storedListarTurnosTrabajo");
                datos.ejecutarLectura();

                while (datos.Lector.Read())
                {
                    TurnoTrabajo turno = new TurnoTrabajo();
                    turno.Id = (int)datos.Lector["Id"];
                    turno.Nombre = (string)datos.Lector["Nombre"];
                    turno.HoraEntrada = (int)datos.Lector["HoraEntrada"];
                    turno.HoraSalida = (int)datos.Lector["HoraSalida"];
                    turno.Activo = true;
                    lista.Add(turno);
                }

                return lista;
            }
            finally
            {
                datos.cerrarConexion();
            }
        }

        // Todos los turnos (activos e inactivos) con la cantidad de médicos asignados. Lo usa TurnosTrabajo.aspx.
        public List<TurnoTrabajo> listarParaGestion()
        {
            List<TurnoTrabajo> lista = new List<TurnoTrabajo>();
            AccesoDatos datos = new AccesoDatos();

            try
            {
                datos.setearProcedimiento("storedListarTurnosTrabajoGestion");
                datos.ejecutarLectura();

                while (datos.Lector.Read())
                {
                    TurnoTrabajo turno = new TurnoTrabajo();
                    turno.Id = (int)datos.Lector["Id"];
                    turno.Nombre = (string)datos.Lector["Nombre"];
                    turno.HoraEntrada = (int)datos.Lector["HoraEntrada"];
                    turno.HoraSalida = (int)datos.Lector["HoraSalida"];
                    turno.Activo = (bool)datos.Lector["Activo"];
                    turno.CantidadMedicos = (int)datos.Lector["CantidadMedicos"];
                    lista.Add(turno);
                }

                return lista;
            }
            finally
            {
                datos.cerrarConexion();
            }
        }

        public TurnoTrabajo buscarPorId(int id)
        {
            if (!ValidacionNegocio.EsIdValido(id))
                return null;

            foreach (TurnoTrabajo turno in listarParaGestion())
            {
                if (turno.Id == id)
                    return turno;
            }
            return null;
        }

        public void agregar(TurnoTrabajo nuevo)
        {
            validarTurnoTrabajo(nuevo, false);

            AccesoDatos datos = new AccesoDatos();

            try
            {
                datos.setearProcedimiento("storedAltaTurnoTrabajo");
                datos.setearParametro("@Nombre", nuevo.Nombre);
                datos.setearParametro("@HoraEntrada", nuevo.HoraEntrada);
                datos.setearParametro("@HoraSalida", nuevo.HoraSalida);
                datos.ejecutarAccion();
            }
            finally
            {
                datos.cerrarConexion();
            }
        }

        public void modificar(TurnoTrabajo mod)
        {
            validarTurnoTrabajo(mod, true);

            AccesoDatos datos = new AccesoDatos();

            try
            {
                datos.setearProcedimiento("storedModificarTurnoTrabajo");
                datos.setearParametro("@Id", mod.Id);
                datos.setearParametro("@Nombre", mod.Nombre);
                datos.setearParametro("@HoraEntrada", mod.HoraEntrada);
                datos.setearParametro("@HoraSalida", mod.HoraSalida);
                datos.ejecutarAccion();
            }
            finally
            {
                datos.cerrarConexion();
            }
        }

        // Baja lógica: Activo = 0.
        public void eliminar(int id)
        {
            ValidacionNegocio.RequerirIdPositivo(id, "id", "El identificador del turno de trabajo debe ser mayor a cero.");

            AccesoDatos datos = new AccesoDatos();

            try
            {
                datos.setearProcedimiento("storedEliminarTurnoTrabajo");
                datos.setearParametro("@Id", id);
                datos.ejecutarAccion();
            }
            finally
            {
                datos.cerrarConexion();
            }
        }

        // Vuelve a activar un turno dado de baja: Activo = 1.
        public void reactivar(int id)
        {
            ValidacionNegocio.RequerirIdPositivo(id, "id", "El identificador del turno de trabajo debe ser mayor a cero.");

            AccesoDatos datos = new AccesoDatos();

            try
            {
                datos.setearProcedimiento("storedReactivarTurnoTrabajo");
                datos.setearParametro("@Id", id);
                datos.ejecutarAccion();
            }
            finally
            {
                datos.cerrarConexion();
            }
        }

        private void validarTurnoTrabajo(TurnoTrabajo turno, bool requiereId)
        {
            ValidacionNegocio.RequerirNoNulo(turno, "turno", "Los datos del turno de trabajo son obligatorios.");

            if (requiereId)
                ValidacionNegocio.RequerirIdPositivo(turno.Id, "turno", "El identificador del turno de trabajo debe ser mayor a cero.");

            ValidacionNegocio.RequerirTexto(turno.Nombre, "turno", "El nombre del turno de trabajo es obligatorio.");
            ValidacionNegocio.RequerirRangoEntero(turno.HoraEntrada, 0, 23, "turno", "El rango horario del turno de trabajo no es válido.");
            ValidacionNegocio.RequerirRangoEntero(turno.HoraSalida, turno.HoraEntrada + 1, 24, "turno", "El rango horario del turno de trabajo no es válido.");
        }
    }
}
