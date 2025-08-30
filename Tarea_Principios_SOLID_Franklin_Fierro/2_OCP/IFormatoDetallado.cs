using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Principios_SOLID._2_OCP
{
    public class FormatoDetallado : IFormatoImpresion
    {
        public string Formatear(Usuario2 usuario) => $"Usuario: {usuario.Nombre}\nEmail: {usuario.Email}";
    }
}
