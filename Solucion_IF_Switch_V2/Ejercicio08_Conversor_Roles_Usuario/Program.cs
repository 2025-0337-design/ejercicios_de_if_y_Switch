// Solución: Solucion_IF_Switch_V2
// Proyecto: Ejercicio08_Conversor_Roles_Usuario
// Ejercicio 8: Conversor de tipo de usuario

Console.Write("Ingrese el rol (A, E, U, L): ");
char rol = char.ToUpper(char.Parse(Console.ReadLine()));

switch (rol)
{
    case 'A':
        Console.WriteLine("Admin: acceso total.");
        break;

    case 'E':
        Console.WriteLine("Editor: puede modificar contenido.");
        break;

    case 'U':
        Console.WriteLine("Autor: puede crear contenido.");
        break;

    case 'L':
        Console.WriteLine("Lector: solo lectura.");
        break;

    default:
        Console.WriteLine("Invitado.");
        break;
}
