using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Adapter
{
    public class UrbanoAPI
    {
        public void SendUrbano(string to, string details, double k)
        {
            Console.WriteLine($"[Urbano] Enviando a {to} - {details} ({k}kg)");
        }
    }
}
