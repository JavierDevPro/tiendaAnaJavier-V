namespace tiendaAna;

public class Db
{
    public static (List<string>, List<double>, List<int>) productosDb()
    {
        List<string> productos = new List<string>{"chicles","barrilete","quipitos","papitas"};
        List<double> precio = new List<double> { 500, 600, 1000, 2500};
        List<int> stock = new List<int>{ 23, 19, 27, 30};
        
        return (productos, precio, stock);
       
    }
}