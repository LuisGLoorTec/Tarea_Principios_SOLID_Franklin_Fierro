using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Principios_SOLID._5_DIP
{
    public class Usuario5
    {
        private string nombre;
        private string email;

        public Usuario5(string nombre, string email)
        {
            this.Nombre = nombre;
            this.Email = email;
        }

        public string Nombre { get; set; }
        public string Email { get; set; }
    }
}
