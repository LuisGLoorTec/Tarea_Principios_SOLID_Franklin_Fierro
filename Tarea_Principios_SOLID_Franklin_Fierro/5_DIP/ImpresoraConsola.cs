using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Principios_SOLID._5_DIP
{
    public class ImpresoraConsola : IImpresora5
    {
        public void Imprimir5(Usuario5 usuario)
        {
            Console.WriteLine($"CONSOLA: {usuario.Nombre} - {usuario.Email}");
        }
    }
}
