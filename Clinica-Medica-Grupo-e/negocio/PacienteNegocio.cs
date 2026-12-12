using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using dominio;

namespace negocio
{
    public class PacienteNegocio
    {
        public List<Paciente> listar(bool soloActivos = false)
        {
            List<Paciente> lista = new List<Paciente>();
            AccesoDatos datos = new AccesoDatos();

            try
            {
                datos.setearProcedimiento("storedListarPacientes");
                datos.ejecutarLectura();

                while (datos.Lector.Read())
                {
                    lista.Add(mapearPaciente(datos.Lector));
                }

                if (soloActivos)
                    return lista.Where(p => p.Activo).ToList();

                return lista;
            }
            catch (Exception)
            {
                // Fallback por consulta SQL directa si el procedimiento almacenado no fue instalado
                datos.cerrarConexion();
                datos = new AccesoDatos();
                datos.setearConsulta(@"
                    SELECT P.Id, P.Dni, P.Nombre, P.Apellido, P.FechaNacimiento, P.Email, P.Telefono, P.Direccion,
                           P.IdObraSocial, OS.Nombre AS ObraSocialNombre, OS.Sigla AS ObraSocialSigla,
                           P.IdPlan, PL.NombrePlan AS PlanNombre, P.NumeroAfiliado, P.Activo
                    FROM PACIENTES P
                    LEFT JOIN ObrasSociales OS ON OS.IdObraSocial = P.IdObraSocial
                    LEFT JOIN PlanesObraSocial PL ON PL.IdPlan = P.IdPlan
                    WHERE P.Activo = 1
                    ORDER BY P.Apellido, P.Nombre ASC");
                datos.ejecutarLectura();

                while (datos.Lector.Read())
                {
                    lista.Add(mapearPaciente(datos.Lector));
                }

                if (soloActivos)
                    return lista.Where(p => p.Activo).ToList();

                return lista;
            }
            finally
            {
                datos.cerrarConexion();
            }
        }

        public Paciente buscarPorId(int id)
        {
            if (!ValidacionNegocio.EsIdValido(id))
                return null;

            List<Paciente> lista = listar();
            Paciente encontrado = lista.FirstOrDefault(p => p.Id == id);
            if (encontrado != null)
                return encontrado;

            // Búsqueda directa por ID en caso de consultar un paciente inactivo
            AccesoDatos datos = new AccesoDatos();
            try
            {
                datos.setearConsulta(@"
                    SELECT P.Id, P.Dni, P.Nombre, P.Apellido, P.FechaNacimiento, P.Email, P.Telefono, P.Direccion,
                           P.IdObraSocial, OS.Nombre AS ObraSocialNombre, OS.Sigla AS ObraSocialSigla,
                           P.IdPlan, PL.NombrePlan AS PlanNombre, P.NumeroAfiliado, P.Activo
                    FROM PACIENTES P
                    LEFT JOIN ObrasSociales OS ON OS.IdObraSocial = P.IdObraSocial
                    LEFT JOIN PlanesObraSocial PL ON PL.IdPlan = P.IdPlan
                    WHERE P.Id = @Id");
                datos.setearParametro("@Id", id);
                datos.ejecutarLectura();

                if (datos.Lector.Read())
                {
                    return mapearPaciente(datos.Lector);
                }

                return null;
            }
            finally
            {
                datos.cerrarConexion();
            }
        }

        public void agregar(Paciente nuevo)
        {
            validarPaciente(nuevo, false);

            AccesoDatos datos = new AccesoDatos();

            try
            {
                datos.setearProcedimiento("storedAltaPaciente");
                datos.setearParametro("@Nombre", nuevo.Nombre);
                datos.setearParametro("@Apellido", nuevo.Apellido);
                datos.setearParametro("@Dni", nuevo.Dni);
                datos.setearParametro("@FechaNacimiento", nuevo.FechaNacimiento);
                datos.setearParametro("@Email", nuevo.Email);
                datos.setearParametro("@Telefono", string.IsNullOrEmpty(nuevo.Telefono) ? (object)DBNull.Value : nuevo.Telefono);
                datos.setearParametro("@Direccion", string.IsNullOrEmpty(nuevo.Direccion) ? (object)DBNull.Value : nuevo.Direccion);
                datos.setearParametro("@IdObraSocial", (nuevo.ObraSocial != null && nuevo.ObraSocial.IdObraSocial > 0) ? (object)nuevo.ObraSocial.IdObraSocial : DBNull.Value);
                datos.setearParametro("@IdPlan", (nuevo.Plan != null && nuevo.Plan.IdPlan > 0) ? (object)nuevo.Plan.IdPlan : DBNull.Value);
                datos.setearParametro("@NumeroAfiliado", string.IsNullOrWhiteSpace(nuevo.NumeroAfiliado) ? (object)DBNull.Value : nuevo.NumeroAfiliado.Trim());
                datos.ejecutarAccion();
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("storedAltaPaciente") || ex.Message.Contains("Could not find stored procedure"))
                {
                    datos.cerrarConexion();
                    datos = new AccesoDatos();
                    datos.setearConsulta(@"
                        IF EXISTS (SELECT 1 FROM PACIENTES WHERE Dni = @Dni)
                        BEGIN
                            RAISERROR('Ya existe un paciente registrado con el DNI ingresado.', 16, 1);
                            RETURN;
                        END
                        INSERT INTO PACIENTES (Nombre, Apellido, Dni, FechaNacimiento, Email, Telefono, Direccion, IdObraSocial, IdPlan, NumeroAfiliado, Activo)
                        VALUES (@Nombre, @Apellido, @Dni, @FechaNacimiento, @Email, @Telefono, @Direccion, @IdObraSocial, @IdPlan, @NumeroAfiliado, 1)");
                    datos.setearParametro("@Nombre", nuevo.Nombre);
                    datos.setearParametro("@Apellido", nuevo.Apellido);
                    datos.setearParametro("@Dni", nuevo.Dni);
                    datos.setearParametro("@FechaNacimiento", nuevo.FechaNacimiento);
                    datos.setearParametro("@Email", nuevo.Email);
                    datos.setearParametro("@Telefono", string.IsNullOrEmpty(nuevo.Telefono) ? (object)DBNull.Value : nuevo.Telefono);
                    datos.setearParametro("@Direccion", string.IsNullOrEmpty(nuevo.Direccion) ? (object)DBNull.Value : nuevo.Direccion);
                    datos.setearParametro("@IdObraSocial", (nuevo.ObraSocial != null && nuevo.ObraSocial.IdObraSocial > 0) ? (object)nuevo.ObraSocial.IdObraSocial : DBNull.Value);
                    datos.setearParametro("@IdPlan", (nuevo.Plan != null && nuevo.Plan.IdPlan > 0) ? (object)nuevo.Plan.IdPlan : DBNull.Value);
                    datos.setearParametro("@NumeroAfiliado", string.IsNullOrWhiteSpace(nuevo.NumeroAfiliado) ? (object)DBNull.Value : nuevo.NumeroAfiliado.Trim());
                    datos.ejecutarAccion();
                }
                else
                {
                    throw;
                }
            }
            finally
            {
                datos.cerrarConexion();
            }
        }

        public void modificar(Paciente mod)
        {
            validarPaciente(mod, true);

            AccesoDatos datos = new AccesoDatos();

            try
            {
                datos.setearProcedimiento("storedModificarPaciente");
                datos.setearParametro("@Id", mod.Id);
                datos.setearParametro("@Nombre", mod.Nombre);
                datos.setearParametro("@Apellido", mod.Apellido);
                datos.setearParametro("@Dni", mod.Dni);
                datos.setearParametro("@FechaNacimiento", mod.FechaNacimiento);
                datos.setearParametro("@Email", mod.Email);
                datos.setearParametro("@Telefono", string.IsNullOrEmpty(mod.Telefono) ? (object)DBNull.Value : mod.Telefono);
                datos.setearParametro("@Direccion", string.IsNullOrEmpty(mod.Direccion) ? (object)DBNull.Value : mod.Direccion);
                datos.setearParametro("@IdObraSocial", (mod.ObraSocial != null && mod.ObraSocial.IdObraSocial > 0) ? (object)mod.ObraSocial.IdObraSocial : DBNull.Value);
                datos.setearParametro("@IdPlan", (mod.Plan != null && mod.Plan.IdPlan > 0) ? (object)mod.Plan.IdPlan : DBNull.Value);
                datos.setearParametro("@NumeroAfiliado", string.IsNullOrWhiteSpace(mod.NumeroAfiliado) ? (object)DBNull.Value : mod.NumeroAfiliado.Trim());
                datos.ejecutarAccion();
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("storedModificarPaciente") || ex.Message.Contains("Could not find stored procedure"))
                {
                    datos.cerrarConexion();
                    datos = new AccesoDatos();
                    datos.setearConsulta(@"
                        IF EXISTS (SELECT 1 FROM PACIENTES WHERE Dni = @Dni AND Id <> @Id)
                        BEGIN
                            RAISERROR('El DNI ingresado ya pertenece a otro paciente.', 16, 1);
                            RETURN;
                        END
                        UPDATE PACIENTES
                        SET Nombre = @Nombre,
                            Apellido = @Apellido,
                            Dni = @Dni,
                            FechaNacimiento = @FechaNacimiento,
                            Email = @Email,
                            Telefono = @Telefono,
                            Direccion = @Direccion,
                            IdObraSocial = @IdObraSocial,
                            IdPlan = @IdPlan,
                            NumeroAfiliado = @NumeroAfiliado
                        WHERE Id = @Id");
                    datos.setearParametro("@Id", mod.Id);
                    datos.setearParametro("@Nombre", mod.Nombre);
                    datos.setearParametro("@Apellido", mod.Apellido);
                    datos.setearParametro("@Dni", mod.Dni);
                    datos.setearParametro("@FechaNacimiento", mod.FechaNacimiento);
                    datos.setearParametro("@Email", mod.Email);
                    datos.setearParametro("@Telefono", string.IsNullOrEmpty(mod.Telefono) ? (object)DBNull.Value : mod.Telefono);
                    datos.setearParametro("@Direccion", string.IsNullOrEmpty(mod.Direccion) ? (object)DBNull.Value : mod.Direccion);
                    datos.setearParametro("@IdObraSocial", (mod.ObraSocial != null && mod.ObraSocial.IdObraSocial > 0) ? (object)mod.ObraSocial.IdObraSocial : DBNull.Value);
                    datos.setearParametro("@IdPlan", (mod.Plan != null && mod.Plan.IdPlan > 0) ? (object)mod.Plan.IdPlan : DBNull.Value);
                    datos.setearParametro("@NumeroAfiliado", string.IsNullOrWhiteSpace(mod.NumeroAfiliado) ? (object)DBNull.Value : mod.NumeroAfiliado.Trim());
                    datos.ejecutarAccion();
                }
                else
                {
                    throw;
                }
            }
            finally
            {
                datos.cerrarConexion();
            }
        }

        public void eliminar(int id)
        {
            ValidacionNegocio.RequerirIdPositivo(id, "id", "El identificador del paciente debe ser mayor a cero.");

            AccesoDatos datos = new AccesoDatos();

            try
            {
                datos.setearProcedimiento("storedEliminarPaciente");
                datos.setearParametro("@Id", id);
                datos.ejecutarAccion();
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("storedEliminarPaciente") || ex.Message.Contains("Could not find stored procedure"))
                {
                    datos.cerrarConexion();
                    datos = new AccesoDatos();
                    datos.setearConsulta("UPDATE PACIENTES SET Activo = 0 WHERE Id = @Id");
                    datos.setearParametro("@Id", id);
                    datos.ejecutarAccion();
                }
                else
                {
                    throw;
                }
            }
            finally
            {
                datos.cerrarConexion();
            }
        }

        public bool existeDni(string dni, int idExcluir = 0)
        {
            if (string.IsNullOrWhiteSpace(dni))
                return false;

            AccesoDatos datos = new AccesoDatos();
            try
            {
                if (idExcluir > 0)
                {
                    datos.setearConsulta("SELECT COUNT(1) FROM PACIENTES WHERE LTRIM(RTRIM(Dni)) = @Dni AND Id <> @IdExcluir");
                    datos.setearParametro("@IdExcluir", idExcluir);
                }
                else
                {
                    datos.setearConsulta("SELECT COUNT(1) FROM PACIENTES WHERE LTRIM(RTRIM(Dni)) = @Dni");
                }

                datos.setearParametro("@Dni", dni.Trim());
                return datos.ejecutarAccionScalar() > 0;
            }
            finally
            {
                datos.cerrarConexion();
            }
        }

        private void validarPaciente(Paciente paciente, bool requiereId)
        {
            ValidacionNegocio.RequerirNoNulo(paciente, "paciente", "Los datos del paciente son obligatorios.");

            if (requiereId)
                ValidacionNegocio.RequerirIdPositivo(paciente.Id, "paciente", "El identificador del paciente debe ser mayor a cero.");

            ValidacionNegocio.RequerirTexto(paciente.Nombre, "paciente", "El nombre del paciente es obligatorio.");
            ValidacionNegocio.RequerirTexto(paciente.Apellido, "paciente", "El apellido del paciente es obligatorio.");
            ValidacionNegocio.RequerirTexto(paciente.Dni, "paciente", "El DNI del paciente es obligatorio.");

            int idExcluir = requiereId ? paciente.Id : 0;
            if (existeDni(paciente.Dni, idExcluir))
                throw new ArgumentException("El DNI \"" + paciente.Dni.Trim() + "\" ya se encuentra registrado en el sistema. Ingrese un DNI diferente.", "paciente");

            if (paciente.FechaNacimiento == DateTime.MinValue || paciente.FechaNacimiento.Date > DateTime.Today)
                throw new ArgumentException("La fecha de nacimiento del paciente no es válida.", "paciente");

            ValidacionNegocio.RequerirTexto(paciente.Email, "paciente", "El correo electrónico del paciente es obligatorio.");

            if (paciente.ObraSocial != null && paciente.ObraSocial.IdObraSocial > 0)
            {
                ObraSocial os = new ObraSocialNegocio().buscarPorId(paciente.ObraSocial.IdObraSocial);
                bool esParticular = os == null ||
                    string.Equals(os.Sigla, "PARTICULAR", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(os.Nombre, "Particular", StringComparison.OrdinalIgnoreCase);

                if (esParticular)
                {
                    paciente.ObraSocial = null;
                    paciente.Plan = null;
                    paciente.NumeroAfiliado = null;
                }
                else
                {
                    if (paciente.Plan == null || !ValidacionNegocio.EsIdValido(paciente.Plan.IdPlan))
                        throw new ArgumentException("Debe seleccionar un plan para la obra social elegida.", "paciente");

                    ValidacionNegocio.RequerirTexto(paciente.NumeroAfiliado, "paciente",
                        "El número de afiliado es obligatorio cuando el paciente posee obra social.");
                    paciente.NumeroAfiliado = paciente.NumeroAfiliado.Trim();
                }
            }
            else
            {
                paciente.ObraSocial = null;
                paciente.Plan = null;
                paciente.NumeroAfiliado = null;
            }
        }

        private Paciente mapearPaciente(SqlDataReader lector)
        {
            Paciente aux = new Paciente();
            aux.Id = (int)lector["Id"];
            aux.Dni = (string)lector["Dni"];
            aux.Nombre = (string)lector["Nombre"];
            aux.Apellido = (string)lector["Apellido"];
            aux.FechaNacimiento = (DateTime)lector["FechaNacimiento"];

            if (!(lector["Email"] is DBNull))
                aux.Email = (string)lector["Email"];

            if (!(lector["Telefono"] is DBNull))
                aux.Telefono = (string)lector["Telefono"];

            if (!(lector["Direccion"] is DBNull))
                aux.Direccion = (string)lector["Direccion"];

            if (TieneColumna(lector, "IdObraSocial") && !(lector["IdObraSocial"] is DBNull))
            {
                aux.ObraSocial = new ObraSocial
                {
                    IdObraSocial = (int)lector["IdObraSocial"],
                    Nombre = TieneColumna(lector, "ObraSocialNombre") && !(lector["ObraSocialNombre"] is DBNull)
                        ? (string)lector["ObraSocialNombre"]
                        : string.Empty,
                    Sigla = TieneColumna(lector, "ObraSocialSigla") && !(lector["ObraSocialSigla"] is DBNull)
                        ? (string)lector["ObraSocialSigla"]
                        : string.Empty
                };
            }

            if (TieneColumna(lector, "IdPlan") && !(lector["IdPlan"] is DBNull))
            {
                aux.Plan = new PlanObraSocial
                {
                    IdPlan = (int)lector["IdPlan"],
                    IdObraSocial = aux.ObraSocial != null ? aux.ObraSocial.IdObraSocial : 0,
                    NombrePlan = TieneColumna(lector, "PlanNombre") && !(lector["PlanNombre"] is DBNull)
                        ? (string)lector["PlanNombre"]
                        : string.Empty
                };
            }

            if (TieneColumna(lector, "NumeroAfiliado") && !(lector["NumeroAfiliado"] is DBNull))
                aux.NumeroAfiliado = (string)lector["NumeroAfiliado"];

            aux.Activo = (bool)lector["Activo"];

            return aux;
        }

        private static bool TieneColumna(SqlDataReader lector, string nombre)
        {
            for (int i = 0; i < lector.FieldCount; i++)
            {
                if (string.Equals(lector.GetName(i), nombre, StringComparison.OrdinalIgnoreCase))
                    return true;
            }
            return false;
        }
    }
}
