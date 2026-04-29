namespace Zadanie3;
// klasa instacyjna
public abstract class ObiektySportowe
{
    public string nazwa { get; set;}
}
// SILOWNIA
public class Silownia : ObiektySportowe
{
    public class GodzinaOtwarcia
    {
        public double otwarcie {get; set;}
        public double zamkniecie {get; set;}
    }
    public class Sprzet
    {
        public string nazwa {get; set;}
    }
}
// BASEN
public class Basen : ObiektySportowe
{
    public double dlugosc { get; set;}
    public double szerokosc { get; set;}
    public class GodzinyOtwarcia
    {
        public double otwarcie {get; set;}
        public double zamkniecie {get; set;}
    }
    public class Strefy
    {
        public string rodzaj {get; set;}
    }
}
// KORT TENISOWY
public class KortTenisowy : ObiektySportowe
{
    public double dlugosc { get; set;}
    public double szerokosc { get; set;}
    public class Powierzchnia
    {
        public string rodzaj {get; set;}
    }
    public class GodzinyOtwarcia
    {
        public double otwarcie {get; set;}
        public double zamkniecie {get; set;}
    }
    public abstract bool CzyDostepny();

}
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello, World!");
    }
}
