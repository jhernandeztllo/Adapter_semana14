using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Adapter
{
    public class RappiEnviosAPI
    {
        public void Mandar(string dir, string desc, double kg)
        {
            Console.WriteLine($"[Rappi] Enviando a {dir} - {desc} ({kg}kg)");
        }
    }
}
