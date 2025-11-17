using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Adapter
{
    public class RappiAdapter : IProveedorEnvio
    {
        private readonly RappiEnviosAPI api = new RappiEnviosAPI();

        public void EnviarPaquete(string direccion, string contenido, double peso)
        {
            api.Mandar(direccion, contenido, peso);
        }
    }
}

