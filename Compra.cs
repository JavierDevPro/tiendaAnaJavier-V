namespace tiendaAna;

public class Compra
{
    public static void adicionarCompra()
    {
        Console.WriteLine("Que producto quieres");
        string productoAcomprar = Console.ReadLine().ToLower();

        Console.WriteLine("Que cantidad del  producto desea");
        int cantidadProducto = Convert.ToInt32(Console.ReadLine().ToLower());
            
        Console.WriteLine($"El producto es {productoAcomprar} y una cantidad de {cantidadProducto} unidades"); 
        Console.ReadLine();
        Menu.menu();
    }
}