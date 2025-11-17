using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Adapter
{
    public class SolicitudRecojoService
    {
        private readonly IProveedorEnvio proveedor;

        public SolicitudRecojoService(IProveedorEnvio proveedor)
        {
            this.proveedor = proveedor;
        }

        public void ProcesarSolicitud(string direccion, string descripcion, double peso)
        {
            proveedor.EnviarPaquete(direccion, descripcion, peso);
        }
    }
}
