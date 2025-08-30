using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Principios_SOLID._2_OCP
{
    public interface IFormatoImpresion
    {
        string Formatear(Usuario2 usuario);
    }
}
