// Crear un programa que determine si un año es bisiesto usando if y operadores lógicos.

Console.Write("Ingrese un año: ");
int año = Convert.ToInt32(Console.ReadLine());

if ((año % 400 == 0) || (año % 4 == 0 && año % 100 != 0))
{
    Console.WriteLine($"{año} es un año bisiesto. ");
}
else
{
    Console.WriteLine($"{año} no es un año bisiesto. ");
}