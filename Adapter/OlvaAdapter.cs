using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Adapter
{
    public class OlvaAdapter : IProveedorEnvio
    {
        private readonly OlvaCourierAPI api = new OlvaCourierAPI();

        public void EnviarPaquete(string direccion, string contenido, double peso)
        {
            api.EnviarOlva(direccion, contenido, peso);
        }
    }
}

