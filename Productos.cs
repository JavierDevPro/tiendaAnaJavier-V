namespace tiendaAna;

public class Productos
{
    public static void mostrarProductos()
    {
        Console.Clear();
        var resultado = Db.productosDb();
        var productos = resultado.Item1;
        var precios = resultado.Item2;
        var stocks = resultado.Item3;
        while (true)
        {
            Console.WriteLine("-------------Tienda Ana--------------");
            Console.WriteLine("Productos   precios   stocks");

            for (int i = 0; i < productos.Count; i++)
            {
                Console.WriteLine($"{productos[i]}     {precios[i]}       {stocks[i]}");
            }
            break;
        }
        Console.ReadLine();
        Menu.menu();
    }

    public static void mostrarProductosNombre()
    {
        var resultado = Db.productosDb();
        var productos = resultado.Item1;
        while (true)
        {
            for (int i = 0; i < productos.Count; i++)
            {
                Console.Write($"{productos[i]} - ");
            }
            Console.WriteLine("");
            break;
        }
    }

    public static bool validarProductoNombre(string nombreProducto)
    {
        var resultado = Db.productosDb();
        var productos = resultado.Item1;

        foreach (var producto in productos)
        {
            if (nombreProducto == producto)
            {
                Console.WriteLine("Producto encontrado exitosamente.");
                return true;
            }
        }
        return false;
    }

    public static bool validarProductoStock(string nombreProducto, int cantidadDeseada)
    {
        var resultado = Db.productosDb();
        var productos = resultado.Item1;
        var stocks = resultado.Item3;
        
        for (int i = 0; i < productos.Count; i++)
        {
            if (productos[i] == nombreProducto)
            {
                if(stocks[i] <= 0)
                {
                    Console.WriteLine($"No hay ningun stock de {nombreProducto}.");
                    return false;
                }
                if (stocks[i] >= cantidadDeseada)
                {
                    return true;
                }
                else
                {
                    Console.WriteLine($"No hay suficiente stock. Solo quedan {stocks[i]} unidades de {nombreProducto}.");
                    return false;
                }
            }
        }
        return false;
    }
}