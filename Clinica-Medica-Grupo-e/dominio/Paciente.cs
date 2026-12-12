using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dominio
{
    public class Paciente
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Dni { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public string Email { get; set; }
        public string Telefono { get; set; }
        public string Direccion { get; set; }
        public ObraSocial ObraSocial { get; set; }
        public PlanObraSocial Plan { get; set; }
        public string NumeroAfiliado { get; set; }
        public bool Activo { get; set; }

        public string CoberturaTexto
        {
            get
            {
                if (ObraSocial == null || string.IsNullOrWhiteSpace(ObraSocial.Nombre) ||
                    string.Equals(ObraSocial.Sigla, "PARTICULAR", StringComparison.OrdinalIgnoreCase))
                    return "Particular";

                if (Plan != null && !string.IsNullOrWhiteSpace(Plan.NombrePlan) &&
                    !string.Equals(Plan.NombrePlan, ObraSocial.Nombre, StringComparison.OrdinalIgnoreCase))
                    return ObraSocial.Nombre + " - " + Plan.NombrePlan;

                return ObraSocial.Nombre;
            }
        }

        public string NombreCompleto
        {
            get { return Apellido + ", " + Nombre; }
        }

        public int Edad
        {
            get
            {
                DateTime hoy = DateTime.Today;
                int edad = hoy.Year - FechaNacimiento.Year;
                if (FechaNacimiento.Date > hoy.AddYears(-edad))
                    edad--;
                return edad >= 0 ? edad : 0;
            }
        }

        public override string ToString()
        {
            return Apellido + ", " + Nombre;
        }
    }
}