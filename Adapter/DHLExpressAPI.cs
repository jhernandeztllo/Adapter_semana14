using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Adapter
{
    public class DHLExpressAPI
    {
        public void ShipDHL(string address, string data, double weight)
        {
            Console.WriteLine($"[DHL] Direccion: {address} - {data} ({weight}kg)");
        }
    }
}
