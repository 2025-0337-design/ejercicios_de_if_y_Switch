// Solución: Solucion_IF_Switch_V2
// Ejercicio 4: Simulador de cajero automático

double saldo = 1000;

Console.WriteLine($"Saldo disponible: ${saldo}");
Console.Write("Ingrese el monto a retirar: ");
double retiro = double.Parse(Console.ReadLine());

if (saldo >= retiro)
{
    saldo -= retiro;

    Console.WriteLine("Retiro exitoso.");
    Console.WriteLine($"Saldo restante: ${saldo}");
}
else
{
    Console.WriteLine("No hay Cuarto para eso.");
}