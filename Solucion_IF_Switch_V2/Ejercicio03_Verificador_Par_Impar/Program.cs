// Solución: Solucion_IF_Switch_V2
// Proyecto: Ejercicio03_Verificador_Par_Impar
// Ejercicio 3: Verificador de números pares e impares

Console.Write("Ingrese un número entero: ");
int numero = int.Parse(Console.ReadLine());

if (numero % 2 == 0)
{
    Console.WriteLine("Número Par");
}
else if (numero <= 0)
{
    Console.WriteLine("Número no válido. Ingrese un número entero positivo.");
}
else
{
    Console.WriteLine("Número Impar");
}
