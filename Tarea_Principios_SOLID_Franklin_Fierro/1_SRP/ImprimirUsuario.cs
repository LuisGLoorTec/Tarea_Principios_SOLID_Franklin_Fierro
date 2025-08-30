using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Principios_SOLID._1_SRP
{
    public class ImprimirUsuario
    {
        public void ImprimirUsuarios(Usuario usuario)
        {
            Console.WriteLine($"Usuario: {usuario.Nombre}, Email: {usuario.Email}");
        }
    }
}
