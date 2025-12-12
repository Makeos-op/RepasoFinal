using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Datos
{
    internal class DProgramador:AccesoBD
    {
        public (bool validacion, string mensaje) RegistrarProgramador(App p)
        {
            return Registrar(p);
        }
        public (bool validacion, string mensaje) ModificarProgramador(App p, int id)
        {
            return Modificar(p,id);
        }
        public List<App> MostrarProgramadores()
        {
            return Listar<App>();
        }
        public List<Solicitud> MostrarSolicitudes(int id)
        {
            return Listar<Solicitud>().Where(x=>x.ProgramadorId.Equals(id)).ToList();
        }
    }
}
