using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Adapter
{
    public class OlvaCourierAPI
    {
        public void EnviarOlva(string destino, string info, double pesoKG)
        {
            Console.WriteLine($"[Olva] Destino: {destino} - {info} ({pesoKG}kg)");
        }
    }
}
    