using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Adapter
{
    public interface IProveedorEnvio
    {
        void EnviarPaquete(string direccion, string contenido, double peso);
    }
}
