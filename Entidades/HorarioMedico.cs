using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public class HorarioMedico
    {
        public int idHorario_HM { get; set; }
        public int idMedico_M { get;set; }
        public string diaSemana_HM { get;set; }
        public TimeSpan horaDesde_HM { get;set; }
        public TimeSpan horaHasta_HM { get;set; }
        public bool estado_HM { get; set; }

        public HorarioMedico () { }
    }
}
