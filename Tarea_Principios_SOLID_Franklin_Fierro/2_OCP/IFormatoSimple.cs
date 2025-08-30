using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Principios_SOLID._2_OCP
{
    public class FormatoSimple : IFormatoImpresion
    {
        public string Formatear(Usuario2 usuario) => $"{usuario.Nombre} - {usuario.Email}";
    }
}
