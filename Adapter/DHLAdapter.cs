using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Adapter
{
    public class DHLAdapter : IProveedorEnvio
    {
        private readonly DHLExpressAPI api = new DHLExpressAPI();

        public void EnviarPaquete(string direccion, string contenido, double peso)
        {
            api.ShipDHL(direccion, contenido, peso);
        }
    }
}
