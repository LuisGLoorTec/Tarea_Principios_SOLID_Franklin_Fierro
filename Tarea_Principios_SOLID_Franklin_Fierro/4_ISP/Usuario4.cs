using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Principios_SOLID._4_ISP
{
    public class Usuario4 : IUsuario4, IImprimible4
    {
        private string nombre;
        private string email;

        public Usuario4(string nombre, string email)
        {
            this.Nombre = nombre;
            this.Email = email;
        }

        public string Nombre { get; set; }
        public string Email { get; set; }

        public string ObtenerTextoImpresion() => $"Usuario: {Nombre} ({Email})";
    }
}
