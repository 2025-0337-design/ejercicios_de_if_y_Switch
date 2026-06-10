// Solución: Solucion_IF_Switch_V2
// Proyecto: Ejercicio02_Sistema_Calificaciones
// Ejercicio 2: Sistema de calificaciones escolares

Console.Write("Ingrese la calificación: ");
double nota = double.Parse(Console.ReadLine());

if (nota >= 60)
{
    Console.WriteLine("Aprobado");
}
else
{
    Console.WriteLine("Reprobado");
}
