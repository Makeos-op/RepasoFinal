using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Datos
{
    internal class DApp:AccesoBD
    {
        public (bool validacion, string mensaje) RegistrarApp(App p)
        {
            return Registrar(p);
        }
        public (bool validacion, string mensaje) ModificarApp(App p, int id)
        {
            return Modificar(p, id);
        }
        public List<App> MostrarApps()
        {
            return Listar<App>();
        }
        public List<Solicitud> MostrarSolicitudes(int id)
        {
            return Listar<Solicitud>().Where(x => x.AppId.Equals(id)).ToList();
        }
    }
}
