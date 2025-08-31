// Pedir un número entre 1 y 7 y mostrar el día de la semana con switch.

int DiaSemana;
string NombreDia;
Console.Write(" Ingrese un numero entre 1 y 7: ");
DiaSemana= Convert.ToInt32(Console.ReadLine());
switch (DiaSemana)
{
    case 1:
        NombreDia = " Lunes ";
        break;
    case 2:
        NombreDia = " Martes ";
        break;
    case 3:
        NombreDia = " Miercoles ";
        break;
    case 4:
        NombreDia = " Jueves ";
        break;
    case 5:
        NombreDia = " Viernes ";
        break;
    case 6:
        NombreDia = " Sabado ";
        break;
    case 7:
        NombreDia = " Domingo ";
        break;
    default:
        NombreDia = " Dia Invalido ";
        break;

}

Console.WriteLine(NombreDia);
