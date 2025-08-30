using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Principios_SOLID._5_DIP
{
    public class ServicioUsuario
    {
        private readonly IImpresora5 _impresora;

        public ServicioUsuario(IImpresora5 impresora)
        {
            _impresora = impresora;
        }

        public void ProcesarUsuario(Usuario5 usuario)
        {
            Console.WriteLine("Procesando usuario...");
            _impresora.Imprimir5(usuario);
        }
    }
}
