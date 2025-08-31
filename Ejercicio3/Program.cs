// Evaluar la calificación de un estudiante y mostrar si aprobó (≥70), recuperación (50–69) o reprobó (<50) con if.

int calificacion;
Console.Write(" Ingrese la calificacion del estudiante: ");
calificacion = Convert.ToInt32(Console.ReadLine());

if (calificacion >= 70)
{
    Console.WriteLine(" El estudiante aprobo ");
}
else if (calificacion < 70 && calificacion > 49)
{
    Console.WriteLine(" El estudiante esta en recuperacion ");
}
else
{
    Console.WriteLine(" El estudiante reprobo ");
}