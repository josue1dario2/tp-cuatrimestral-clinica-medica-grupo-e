using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using dominio;
namespace negocio
{
    public class PlanObraSocialNegocio
    {
        public List<PlanObraSocial> ListarSP(string texto, int? idObraSocial, bool? activo)
        {
            List<PlanObraSocial> lista = new List<PlanObraSocial>();
            if (idObraSocial.HasValue && idObraSocial.Value <= 0)
                return lista;

            AccesoDatos datos = new AccesoDatos();

            try
            {
                datos.setearProcedimiento("StoredListarPlanesObraSocial");

                datos.setearParametro("@Texto", string.IsNullOrWhiteSpace(texto) ? (object)DBNull.Value : texto.Trim());

                datos.setearParametro("@IdObraSocial", idObraSocial.HasValue ? (object)idObraSocial.Value : DBNull.Value);

                datos.setearParametro("@Activo", activo.HasValue ? (object)activo.Value : DBNull.Value);

                datos.ejecutarLectura();

                while (datos.Lector.Read())
                {
                    PlanObraSocial aux = new PlanObraSocial();

                    aux.IdPlan = (int)datos.Lector["IdPlan"];
                    aux.IdObraSocial = (int)datos.Lector["IdObraSocial"];
                    aux.NombrePlan = datos.Lector["NombrePlan"].ToString();
                    aux.Activo = (bool)datos.Lector["Activo"];

                    aux.NombreObraSocial = datos.Lector["NombreObraSocial"].ToString();

                    aux.Sigla = datos.Lector["Sigla"] == DBNull.Value ? null : datos.Lector["Sigla"].ToString();

                    lista.Add(aux);
                }

                return lista;
            }
            finally
            {
                datos.cerrarConexion();
            }
        }

        public PlanObraSocial BuscarPorIDSP(int id)
        {
            if (id <= 0)
                return null;

            PlanObraSocial plan = null;
            AccesoDatos datos = new AccesoDatos();

            try
            {
                datos.setearProcedimiento("StoredBuscarPlanPorID");
                datos.setearParametro("@IdPlan", id);

                datos.ejecutarLectura();

                if (datos.Lector.Read())
                {
                    plan = new PlanObraSocial();

                    plan.IdPlan = (int)datos.Lector["IdPlan"];
                    plan.IdObraSocial = (int)datos.Lector["IdObraSocial"];
                    plan.NombrePlan = datos.Lector["NombrePlan"].ToString();
                    plan.Activo = (bool)datos.Lector["Activo"];

                    plan.NombreObraSocial = datos.Lector["NombreObraSocial"].ToString();

                    plan.Sigla = datos.Lector["Sigla"] == DBNull.Value ? null : datos.Lector["Sigla"].ToString();
                }

                return plan;
            }
            finally
            {
                datos.cerrarConexion();
            }
        }

        public void RegistrarSP(PlanObraSocial nuevo)
        {
            if (nuevo == null)
                throw new ArgumentNullException("nuevo", "Los datos del plan son obligatorios.");

            if (nuevo.IdObraSocial <= 0)
                throw new ArgumentException("Debe indicar una obra social válida para el plan.", "nuevo");

            if (string.IsNullOrWhiteSpace(nuevo.NombrePlan))
                throw new ArgumentException("El nombre del plan es obligatorio.", "nuevo");

            AccesoDatos datos = new AccesoDatos();

            try
            {
                datos.setearProcedimiento("StoredRegistrarPlanObraSocial");

                datos.setearParametro("@IdObraSocial", nuevo.IdObraSocial);
                datos.setearParametro("@NombrePlan", nuevo.NombrePlan);

                datos.ejecutarAccion();
            }
            finally
            {
                datos.cerrarConexion();
            }
        }

        public void ModificarSP(PlanObraSocial modificado)
        {
            if (modificado == null)
                throw new ArgumentNullException("modificado", "Los datos del plan son obligatorios.");

            if (modificado.IdPlan <= 0)
                throw new ArgumentException("El identificador del plan debe ser mayor a cero.", "modificado");

            if (modificado.IdObraSocial <= 0)
                throw new ArgumentException("Debe indicar una obra social válida para el plan.", "modificado");

            if (string.IsNullOrWhiteSpace(modificado.NombrePlan))
                throw new ArgumentException("El nombre del plan es obligatorio.", "modificado");

            AccesoDatos datos = new AccesoDatos();

            try
            {
                datos.setearProcedimiento("StoredModificarPlanObraSocial");

                datos.setearParametro("@IdPlan", modificado.IdPlan);
                datos.setearParametro("@IdObraSocial", modificado.IdObraSocial);
                datos.setearParametro("@NombrePlan", modificado.NombrePlan);

                datos.ejecutarAccion();
            }
            finally
            {
                datos.cerrarConexion();
            }
        }

        public void ModificarEstadoSP(int id)
        {
            if (id <= 0)
                throw new ArgumentException("El identificador del plan debe ser mayor a cero.", "id");

            AccesoDatos datos = new AccesoDatos();

            try
            {
                datos.setearProcedimiento("StoredModificarEstadoPlanObraSocial");

                datos.setearParametro("@IdPlan", id);

                datos.ejecutarAccion();
            }
            finally
            {
                datos.cerrarConexion();
            }
        }



    }
}
