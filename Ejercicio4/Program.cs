// Repetir el ejercicio anterior usando switch con rangos aproximados.
int Calificacion;
string Estado;
Console.WriteLine("---Menu---");
Console.WriteLine("1- Calificacion >= 70");
Console.WriteLine("2- Calificacion >= 50");
Console.WriteLine("3- Calificacion <50 ");
Console.Write(" Ingrese la opcion: ");
Calificacion= Convert.ToInt32(Console.ReadLine());
switch (Calificacion)
{
    case 1:
        Estado = " Aprobado ";
        break;
    case 2:
        Estado = " Recuperacion ";
        break;
    case 3:
        Estado = " Reprobo ";
        break;
    default:
        Estado = " Opcion invalida ";
        break;
}
Console.WriteLine(Estado);


