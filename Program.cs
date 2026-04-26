namespace calculAire;

class Program
{
    static void Main(string[] args)
    {
    
        int choix;
        
        Console.WriteLine("Faites LE CHOIX ENTRE 1, 2 ou 3");
        choix = Convert.ToInt32(Console.ReadLine());
        switch(choix)
        {
            case 1:
            Console.WriteLine("Eau minerale, de prix : 500F");
            break;
            case 2:
            Console.WriteLine("jus d'orange, de prix : 1000F");
            break;
            case 3:
            Console.WriteLine("Café, de prix : 700F ");
            default:
            Console.WriteLine("Choix invalid");
            break;
        }
    }
}
