using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Datos
{
    internal class DSolicitud:AccesoBD
    {
        public (bool validacion, string mensaje) RegistrarSolicitud(Solicitud p)
        {
            return Registrar(p);
        }
        public (bool validacion, string mensaje) ModificarSolicitud(Solicitud p,int id)
        {
            return Modificar(p,id);
        }
    }
}
