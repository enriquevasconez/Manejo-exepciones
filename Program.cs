using excepciones;

internal class Program
{
    private static void Main(string[] args)
    {
        // Si dntro del try se genera una exepcion el catch se encarga de atraparla para mostara sobre el error
        //se pueden tener multiples catchs
        try
        {
            int[] array = {};
            int data = array[0];
            //int data = Convert.ToInt16("k");
        }
        catch (FormatException e)
        {

            String m = e.Message;
            Console.WriteLine(m);
        }
        catch (IndexOutOfRangeException e)
        {
            throw new CursosException("Se ha generado una exepcion");
            //String m = e.Message;
        }
        //ejecuta cuaquier instruccion sin importar que existan expeciones
        finally
        {
            Console.WriteLine("Hello, World!");
        }
        
    }
}