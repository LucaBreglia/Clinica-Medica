using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public class Persona
    {
        public int IdPersona_Per { get; set; }
        public string Dni_Per { get; set; }
        public string Nombre_Per { get; set; }
        public string Apellido_Per { get; set; }
        public string Sexo_Per { get; set; }
        public string Nacionalidad_Per { get; set; }
        public DateTime FechaNacimiento_Per { get; set; }
        public string Direccion_Per { get; set; }
        public int IdLocalidad_Per { get; set; }
        public int IdProvincia_Per { get; set; }
        public string Email_Per { get; set; }
        public string Telefono_Per { get; set; }

        public Persona() { }
    }
}
