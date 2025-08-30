using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Principios_SOLID._4_ISP
{
    public class Impresora4
    {
        public void Imprimir4(IImprimible4 imprimible4)
        {
            Console.WriteLine(imprimible4.ObtenerTextoImpresion());
        }
    }
}
