using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Principios_SOLID._3_LSP
{
    public class UsuarioPremium : Usuario3
    {
        public override string ObtenerDatos() => "Datos del usuario PREMIUM: Galadriel";
    }
}
