using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Adapter
{
    public class UrbanoAdapter : IProveedorEnvio
    {
        private readonly UrbanoAPI api = new UrbanoAPI();

        public void EnviarPaquete(string direccion, string contenido, double peso)
        {
            api.SendUrbano(direccion, contenido, peso);
        }
    }
}
