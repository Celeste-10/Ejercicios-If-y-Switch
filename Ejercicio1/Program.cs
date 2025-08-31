// Determinar si un número ingresado es positivo, negativo o cero usando if.

int numero;
Console.Write(" Dime un numero: ");
numero= Convert.ToInt32(Console.ReadLine());

if (numero > 0)
{
    Console.WriteLine(" El numero ingresado es positivo");
}
else if (numero < 0)
{
    Console.WriteLine(" El numero ingresado es negativo ");
}
else
{
    Console.WriteLine(" El numero ingresado es cero ");
}
