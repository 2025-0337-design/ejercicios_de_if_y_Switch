// Solución: Solucion_IF_Switch_V2
// Proyecto: Ejercicio06_Selector_Dias_Semana
// Ejercicio 6: Selector de días de la semana

Console.Write("Ingrese un número del 1 al 7: ");
int dia = int.Parse(Console.ReadLine());

switch (dia)
{
    case 1:
        Console.WriteLine("Lunes(noo hay que trbajar");
        break;
    case 2:
        Console.WriteLine("Martes(solo faltan 2 dias para el Viernes)");
        break;
    case 3:
        Console.WriteLine("Miércoles(falta un dia para el Viernes)");
        break;
    case 4:
        Console.WriteLine("Jueves(mañana es viernes)");
        break;
    case 5:
        Console.WriteLine("Viernes(yeah viernes)");
        break;
    case 6:
        Console.WriteLine("Sábado(yeah sábado)");
        break;
    case 7:
        Console.WriteLine("Domingo(no mañana hay que trabajar) ");
        break;
    default:
        Console.WriteLine("Día inválido.");
        break;
}
