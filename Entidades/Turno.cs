using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public class Turno
    {
        public int idTurno_T {  get; set; }
        public int idPaciente_T { get; set; }
        public int idMedico_T { get; set; }
        public DateTime fechaTurno_T { get; set; }
        public TimeSpan horaTurno_T { get; set; }
        public string estado_T { get; set; }
        public string observacion_T { get; set; }

        public Turno() { }
    }
}
