using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public class Medico : Persona
    {
        public string Legajo_M { get; set; }
        public int IdEspecialidad_M { get; set; }
        public bool Estado_M { get; set; }
        public int IdUsuario_M { get; set;}
        public Usuario Usuario_M { get; set; }
        public List<HorarioMedico> Horarios_M { get; set; }

        public Medico()
        {
            Usuario_M = new Usuario();
            Horarios_M = new List<HorarioMedico>();
            Estado_M = true;
        }
    }
}
