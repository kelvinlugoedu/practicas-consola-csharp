//TAREA PARA PRACTICAS:
partial class Program
{
    static void SalaryCalculator()
    {
/*
        string name = "Laura";
        int horasTrabajadas = 40;
        double salarioPorHora = 12.5;
        double salarioTotal = horasTrabajadas * salarioPorHora;
        
        Console.WriteLine($"Ingrese su nombre: {name}");
        Console.WriteLine($"Ingrese el numero de horas trabajadas: {horasTrabajadas}");
        Console.WriteLine($"Ingrese el salario por hora: {salarioPorHora}");
        Console.WriteLine($"El salario para Laura es: {salarioTotal}");
*/

        Console.WriteLine("Caculadora de salario");
        Console.WriteLine();
        Console.WriteLine("Ingrese su nombre: ");
        string name = Console.ReadLine();
        Console.Write("Ingrese el numero de horas trabajadas: ");
        double hours = double.Parse(Console.ReadLine()!);
        Console.Write("Ingrese el salario por hora: ");
        double rate = double.Parse(Console.ReadLine()!);
        double salary = hours * rate;
        Console.WriteLine($"El salario para {name} es de {salary}");



    }
} 