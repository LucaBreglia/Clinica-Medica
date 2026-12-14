using Datos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Negocio
{
    public class NegocioUsuario
    {
        DatosUsuario datosUsuario = new DatosUsuario();

        public Usuario Login(string nombre, string contraseña)
        {
            if(string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(contraseña))
            {
                return null;
            }

            return datosUsuario.ValidarUsuario(nombre.Trim(), contraseña.Trim());
        }
    }
}
