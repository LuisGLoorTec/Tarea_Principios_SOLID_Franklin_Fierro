// See https://aka.ms/new-console-template for more information

using Principios_SOLID._1_SRP;
using Principios_SOLID._2_OCP;
using Principios_SOLID._3_LSP;
using Principios_SOLID._4_ISP;
using Principios_SOLID._5_DIP;



////////////////////////////////////////////////////////////////////////////////////////////////////////////
// Principios SOLID
// 1. El primer principio menciona que cada clase debe tener una sola funcion, en este caso existe la clase
// Usuario solo para definir Usuario y la clase ImprimirUsuario, que imprime los datos de la clase Usuario

Console.WriteLine("PRINCIPIO 1: SINGLE RESPONSIBILITE PRINCIPLE");
var Usuario = new Usuario("Frank FS", "Frankie593@outlook.com");
var Imprimir = new ImprimirUsuario();
Imprimir.ImprimirUsuarios(Usuario);
Console.ReadLine();



////////////////////////////////////////////////////////////////////////////////////////////////////////////
// 2. El segundo principio establece que las clases deberían ser abiertas para extenderse y cerradas
// para modificarse

Console.WriteLine("PRINCIPIO 2: OPEN / CLOSE PRINCIPLE");
var usuario2 = new Usuario2("Luis Loor", "LuisL@gmail.com");
var impresora = new Impresora();

// Puedo añadir nuevos formatos sin modificar Impresora
impresora.Imprimir(usuario2, new FormatoSimple());
Console.WriteLine();
impresora.Imprimir(usuario2, new FormatoDetallado());
Console.ReadLine();



////////////////////////////////////////////////////////////////////////////////////////////////////////////
// 3. Este principio sugiere que si B es una subclase de la clase A, deberíamos poder pasar un objeto
// de la clase B a cualquier método que espere un objeto de la clase A sin arrojar errores

Console.WriteLine("PRINCIPIO 3: LISKOV SUBSTITUTION PRINCIPLE");
var impresora3 = new Impresora3();

// Todas las subclases son sustituibles
Usuario3 usuarioNormal = new Usuario3();
Usuario3 usuarioPremium = new UsuarioPremium();

impresora3.Imprimir3(usuarioNormal);
Console.ReadLine();
impresora3.Imprimir3(usuarioPremium);
Console.ReadLine();



////////////////////////////////////////////////////////////////////////////////////////////////////////////
// 4. Este principio nos indica que siempre es preferible contar con muchas interfaces que definan pocos métodos
// que tener una interface forzada a implementar muchos métodos a los que no dará uso.

Console.WriteLine("PRINCIPIO 4: INTERFACE SEGREGATION PRINCIPLE");

var usuario4 = new Usuario4("María Samaniego", "MaryChristmast@natal.com");
var impresora4 = new Impresora4();

impresora4.Imprimir4(usuario4);
Console.ReadLine();



////////////////////////////////////////////////////////////////////////////////////////////////////////////
// 5. Para el quinto principio, establece que nuestras clases deben depender de interfaces o clases abstractas
// en lugar de clases y funciones concretas.

Console.WriteLine("PRINCIPIO 5: DEPENDENCY INVERSION PRINCIPLE");
var usuario5 = new Usuario5("Lord Caballero", "Pinochio@RiotGames.com");

// Puedo cambiar fácilmente la impresora
IImpresora5 impresoraConsola = new ImpresoraConsola();
IImpresora5 impresoraArchivo = new ImpresoraArchivo();

var servicio1 = new ServicioUsuario(impresoraConsola);
var servicio2 = new ServicioUsuario(impresoraArchivo);

servicio1.ProcesarUsuario(usuario5);
servicio2.ProcesarUsuario(usuario5);
Console.ReadLine();



