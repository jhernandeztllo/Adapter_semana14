using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Adapter
{
    public interface ProveedorEnvio
    {
        void solicitarRecojo(String idPedido, String direccion, double peso);
    }
}
