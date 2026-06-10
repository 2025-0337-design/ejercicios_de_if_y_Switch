// Solución: Solucion_IF_Switch_V2
// Proyecto: Ejercicio09_Dispensador_Bebidas
// Ejercicio 9: Dispensador automático de bebidas

Console.WriteLine("1. Café");
Console.WriteLine("2. Té");
Console.WriteLine("3. Chocolate");
Console.WriteLine("4. Capuchino");
Console.WriteLine("5. Coca_Cola");

Console.Write("Seleccione una opción: ");
int opcion = int.Parse(Console.ReadLine());

switch (opcion)
{
    case 1:
        Console.WriteLine("Café - $2.00");
        break;

    case 2:
        Console.WriteLine("Té - $1.50");
        break;

    case 3:
        Console.WriteLine("Chocolate - $2.50");
        break;

    case 4:
        Console.WriteLine("Capuchino - $3.00");
        break;

    case 5:
        Console.WriteLine("Coca_Cola - $4.00");
        break;

    default:
        Console.WriteLine("Opción no disponible.");
        break;
}
