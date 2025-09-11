namespace tiendaAna;

public class Menu
{
    public static void menu()
    {
        Console.Clear();
        Console.WriteLine("----------Menu de opciones----------");
        Console.WriteLine("1. Mostrar Productos");
        Console.WriteLine("2. Adicionar Compra");
        Console.WriteLine("3. Terminar Compra");
        Console.WriteLine("4. Salir");

        Console.WriteLine("Que deseas hacer");
        string opcion= Console.ReadLine();
        switch (opcion)
        {
            case "1":
                Productos.mostrarProductos();
                break;
            case "2":
                Compra.adicionarCompra();
                break;
            case "3":
                break;
            case "4":
                break;
            default:
                Console.WriteLine("Opcion no valida");
                Console.ReadLine();
                break;
        }
    }
}