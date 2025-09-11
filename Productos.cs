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
}