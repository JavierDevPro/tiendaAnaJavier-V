namespace tiendaAna;

public class Db
{
    public static List<string> productos = new List<string>{"chicles","barrilete","quipitos","papitas"};
    public static List<double> precio = new List<double> { 500, 600, 1000, 2500};
    public static List<int> stock = new List<int>{ 23, 19, 27, 30};
    
    public static (List<string>, List<double>, List<int>) productosDb()
    {
        return (productos, precio, stock);
    }
}