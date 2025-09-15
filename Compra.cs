namespace tiendaAna;

public class Compra
{
    public static void adicionarCompra()
    {
        int cantidadProducto = 0;

        Console.Clear();
        Console.WriteLine(" NUEVA COMPRA\n");
        Console.WriteLine($"productos disponibles: ");
        Productos.mostrarProductosNombre();
        Console.WriteLine("Que producto Deseas? (salir) para volver");
        string productoAcomprar = Console.ReadLine().ToLower();
        if (salir(productoAcomprar)) Menu.menu();
        salir(productoAcomprar);
        while (!Productos.validarProductoNombre(productoAcomprar))
        {
            Console.WriteLine($"No se pudo comprar el producto \nError: el producto {productoAcomprar} no existe.");
            Console.WriteLine("Que producto Deseas? (salir) para volver");
            productoAcomprar = Console.ReadLine().ToLower();
            if (salir(productoAcomprar)) Menu.menu();
        }

        if (!Productos.validarProductoStock(productoAcomprar, cantidadProducto)){
            Console.WriteLine("Volveras al menu principal.");
            Console.ReadLine();
            Menu.menu();
        }
        Console.WriteLine("Que cantidad del  producto deseas?");
        cantidadProducto = Convert.ToInt32(Console.ReadLine().ToLower());
        if (!Productos.validarProductoStock(productoAcomprar, cantidadProducto)){
            Console.WriteLine("Volveras al menu principal.");
            Console.ReadLine();
            Menu.menu();
        } else {
            //aqui va el reducir el stock 
            Db.actualizarStock(productoAcomprar, cantidadProducto);
        }
            
        Console.WriteLine($"El producto es {productoAcomprar} y una cantidad de {cantidadProducto} unidades"); 
        Console.ReadLine();
        Menu.menu();
    }

    public static bool salir(string res)
    {
        if (res == "salir")
        {
            return true;
        }
        return false;
    }
}