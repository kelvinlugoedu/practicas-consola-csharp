partial class Program
{
    static void SlaeReport()
    {
        string product = "Laptop";
        int quantitySold = 3;
        double unitPrice = 750.99;
        double totalAmount = quantitySold * unitPrice;
        Console.WriteLine($"Producto: {product}");
        Console.WriteLine($"Cantidad vendida: {quantitySold}");
        // se le agrega :C para que ordene la cantidad generada por coma o punto
        Console.WriteLine($"Total generado: {totalAmount:C}");

    }
}