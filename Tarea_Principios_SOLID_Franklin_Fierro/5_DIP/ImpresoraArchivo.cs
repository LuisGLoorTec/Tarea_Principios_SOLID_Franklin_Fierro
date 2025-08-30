using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Principios_SOLID._5_DIP
{
    public class ImpresoraArchivo : IImpresora5
    {
        public void Imprimir5(Usuario5 usuario)
        {
            File.WriteAllText("usuario.txt", $"ARCHIVO: {usuario.Nombre} - {usuario.Email}");
            Console.WriteLine("Datos guardados en archivo");
        }
    }
}
