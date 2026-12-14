using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public class Paciente : Persona
    {
        public int IdPaciente_P { get; set; }
        public bool Estado_P { get; set; }

        public Paciente()
        {
        }
    }
}
