// Solución: Solucion_IF_Switch_V2
// Proyecto: Ejercicio01_Control_Acceso_Edad
// Ejercicio 1: Control de acceso por edad

Console.Write("Ingrese su edad: ");
int edad = int.Parse(Console.ReadLine());

if (edad >= 18)
{
    Console.WriteLine("Bienvenido, acceso permitido.");
}
else
{
    Console.WriteLine("Acceso denegado. Debe ser mayor de edad.");
}