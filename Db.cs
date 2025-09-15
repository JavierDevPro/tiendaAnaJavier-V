namespace tiendaAna;

public class Db
{
    public static List<string> productos = new List<string>{"chicles","barrilete","quipitos","papitas"};
    public static List<double> precios = new List<double> { 500, 600, 1000, 2500};
    public static List<int> stock = new List<int>{ 23, 19, 27, 30};
    
    public static (List<string>, List<double>, List<int>) productosDb()
    {
        return (productos, precios, stock);
    }
    
    public static void actualizarStock(string nombreProducto, int cantidad)
    {
        int indice = productos.IndexOf(nombreProducto);
        if (indice != -1)
        {
            stock[indice] -= cantidad;
        }
    }
    
    public static double obtenerPrecio(string nombreProducto)
    {
        int indice = productos.IndexOf(nombreProducto);
        if (indice != -1)
        {
            return precios[indice];
        }
        return 0;
    }
}