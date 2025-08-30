using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Principios_SOLID._3_LSP
{
    public class Impresora3
    {
        public void Imprimir3(Usuario3 usuario)
        {
            Console.WriteLine(usuario.ObtenerDatos()); // ✅ Funciona con cualquier Usuario
        }
    }
}
