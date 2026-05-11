using System.Reflection.Metadata;
using System.Security.Cryptography.X509Certificates;
namespace Zadanie3;
// klasa abstrakcyjna, brak moliwości tworzenia obiektu bo nie ma po co.
abstract class ObiektySportowe
{
    public string Nazwa { get; set; }
    public string Adres { get; set; }
    public string GodzinyOtwarcia { get; set;}   
    public List<(string nazwa, double cena)> Cennik { get; set;}

    public ObiektySportowe (string nazwa, string adres, string godzinyOtwarcia, List<(string nazwa, double cena)> cennik)
    {
        this.Cennik = cennik;
        this.Nazwa = nazwa;
        this.Adres = adres;
        this.GodzinyOtwarcia = godzinyOtwarcia;
    }
    // Funkcja statyczna, sprawdzanie czy dany obiekt jest otwarty   
    public static bool CzyOtwarty(string godzinyOtwarcia)
    {
        // np. "6:00 - 22:00" rozbijamy na dwie godziny otwarcie i zamkniecie
        string[] godziny = godzinyOtwarcia.Split(" - ");
        TimeSpan otwarcie = TimeSpan.Parse(godziny[0]);
        TimeSpan zamkniecie = TimeSpan.Parse(godziny[1]);
        TimeSpan teraz = DateTime.Now.TimeOfDay; // pobiranie aktualnej godziny
        return teraz >= otwarcie && teraz < zamkniecie; // sprawdzanie akutalnej godziny z godzinami otwarcia i zamknięcia
    }
    public static void WyswietlWszystkie(List<ObiektySportowe> listaObiektow)
    {
        foreach (var obiekt in listaObiektow)
        {
            obiekt.Info();
        }
    }
    //  info o obiekcie to polimorfizm
    // dzięki tej metodzie mozna wyswietlac za pomoca base bez potrzeby pisania tego samego w kazdej klasie
    // wszystkie podstawowe informacje znajduja sie odnosząc sie w klasie to base.Info() a dodatkowe 'specjalne' infomracje na temat danego obiektu juz w danej klasie
    public virtual void Info()
    {
        Console.WriteLine($"Nazwa: {Nazwa}");
        Console.WriteLine($"Adres: {Adres}");
        Console.WriteLine($"Godziny otwarcia: {GodzinyOtwarcia}");
        Console.WriteLine("Cennik:");
        foreach (var item in Cennik){
            Console.WriteLine($"- {item.nazwa}: {item.cena} zł");
        }
        Console.WriteLine($"Status: {(CzyOtwarty(this.GodzinyOtwarcia) ? "Otwarte" : "Zamknięte")}");
    }
}
class Silownia : ObiektySportowe
{
    public List<string> Sprzet { get; set;}
    public Silownia (string nazwa, string adres, string godzinyOtwarcia, List<(string nazwa, double cena)> cennik, List<string> sprzet): base(nazwa, adres, godzinyOtwarcia, cennik)
    {
        this.Sprzet = sprzet;
    }
    // przeciążanie metod, dodawanie jednego sprzętu lub całej listy, w zależności od potrzeb
    public void DodajSprzet(string sprzet)
    {
        Sprzet.Add(sprzet);
        // Console.WriteLine($"Dodano {sprzet}");
    }
    public void DodajSprzet(List<string> sprzety)
    {
        Sprzet.AddRange(sprzety);
        // Console.WriteLine($"Dodanie {sprzety.Count} elementów");
    }
    public override void Info()
    {
        base.Info();
        Console.WriteLine("Sprzęt:");
        foreach (var item in Sprzet)
        {
            Console.WriteLine($"- {item}");
        }
        Console.WriteLine();
    }
}
class Basen : ObiektySportowe
{
    public List <string> Strefy { get; set;}
    
    public Basen (string nazwa, string adres, string godzinyOtwarcia, List<(string nazwa, double cena)> cennik, List<string> strefy): base(nazwa, adres, godzinyOtwarcia, cennik)
    {
        this.Strefy = strefy;
    }
    public override void Info()
    {
        base.Info();
        Console.WriteLine("Strefy:");
        foreach (var item in Strefy)
        {
            Console.WriteLine($"- {item}");
        }
        Console.WriteLine();
    }
}
class KortTenisowy : ObiektySportowe
{
    public string Powierzchnia { get; set;}
    public KortTenisowy (string nazwa, string adres, string godzinyOtwarcia,List<(string nazwa, double cena)> cennik, string powierzchnia): base(nazwa, adres, godzinyOtwarcia, cennik)
    {
        this.Powierzchnia = powierzchnia;
    }
    public override void Info()
    {
        base.Info();
        Console.WriteLine($"Powierzchnia {Powierzchnia}");
        Console.WriteLine();
    }
}
class Program
{
    static void Main(string[] args)
    {
            Silownia s1 = new Silownia(
                "FitGym", 
                "ul. Sportowa 10", 
                "6:00 - 12:00", 
                new List<(string nazwa, double cena)> { ("Wejściówka jednorazowa", 49), ("Karnet miesięczny", 150)}, 
                new List<string> { "Bieżnia", "Hantle", "Rower stacjonarny" }
            );
            s1.DodajSprzet("Atlas");
            s1.DodajSprzet(new List<string> { "Ławki", "Sztangi" });
            // s1.Info();

            Basen b1 = new Basen(
                "AquaPark", 
                "ul. Wodna 5", 
                "8:00 - 20:00", 
                new List<(string nazwa, double cena)> { ("1h", 20), ("2h", 35), ("Cały dzień", 79) }, 
                new List<string> { "Relaks", "Sport", "Dzieci" }
            );
            // b1.Info();

            KortTenisowy k1 = new KortTenisowy(
                "TenisClub", 
                "ul. Rakietowa 45", 
                "6:00 - 22:00", 
                new List<(string nazwa, double cena)> { ("1h", 5), ("2h", 6.50)}, 
                "Kałczug"
            );
            // k1.Info();
            // lista obiektow do wyswietlenia łatwe dodwanie kolejnych obiektów do listy 
            List<ObiektySportowe> obiekty = new List<ObiektySportowe> { s1, b1, k1 };
            //np obiekty.Add(s2) gdzie s2 to kolejna silownia którą chcemy wyświetlić
            // wywołanie funkcji statycznej do wyswietlenia wszystkich obiektow, zawartych w liscie
            ObiektySportowe.WyswietlWszystkie(obiekty);
    }
}