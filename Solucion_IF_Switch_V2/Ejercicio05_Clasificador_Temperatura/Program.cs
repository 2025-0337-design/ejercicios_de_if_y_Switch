// Solución: Solucion_IF_Switch_V2
// Proyecto: Ejercicio05_Clasificador_Temperatura
// Ejercicio 5: Clasificador de temperatura ambiental

Console.Write("Ingrese la temperatura en °C: ");
double temperatura = double.Parse(Console.ReadLine());

if ( temperatura <= 5)
{
    Console.WriteLine("Pero y que Frío e Dios mio !");
}

else if (temperatura < 15)
{
    Console.WriteLine("Clima Frío");
}
else if (temperatura <= 28)
{
    Console.WriteLine("Clima Templado");
}
else
{
    Console.WriteLine("Dioos que calooor!");
}
