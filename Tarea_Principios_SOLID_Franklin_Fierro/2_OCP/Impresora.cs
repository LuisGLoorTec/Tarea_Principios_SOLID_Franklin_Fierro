using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Principios_SOLID._2_OCP
{
    public class Impresora
    {
        public void Imprimir(Usuario2 usuario, IFormatoImpresion formato)
        {
            Console.WriteLine(formato.Formatear(usuario));
        }
    }
}
