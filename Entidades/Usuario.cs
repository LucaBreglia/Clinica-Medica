using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public class Usuario
    {
        public int idUsuario_U {  get; set; }
        public string nombreUsuario_U { get; set; }
        public string contraseña_U { get; set; }
        public string rol_U {  get; set; }
        public bool estado_U {  get; set; }

        public Usuario() { }


    }
}
