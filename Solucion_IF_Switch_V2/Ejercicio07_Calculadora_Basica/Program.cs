// Solución: Solucion_IF_Switch_V2
// Proyecto: Ejercicio07_Calculadora_Basica
// Ejercicio 7: Calculadora básica de operaciones

Console.Write("Ingrese el primer número: ");
double num1 = double.Parse(Console.ReadLine());

Console.Write("Ingrese el segundo número: ");
double num2 = double.Parse(Console.ReadLine());

Console.Write("Ingrese la operación (, -, *, /): ");
char operacion = char.Parse(Console.ReadLine());

switch (operacion)
{
    case '+':
        Console.WriteLine("Resultado: " + (num1 + num2));
        break;

    case '-':
        Console.WriteLine("Resultado: " + (num1 - num2));
        break;

    case '*':
        Console.WriteLine("Resultado: " + (num1 * num2));
        break;

    case '/':
        if (num2 != 0)
        {
            Console.WriteLine("Resultado: " + (num1 / num2));
        }
        else
        {
            Console.WriteLine("No se puede dividir entre cero.");
        }
        break;

    default:
        Console.WriteLine("Operación inválida.");
        break;
}
