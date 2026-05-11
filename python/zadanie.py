print("Zadanie 3");
from datetime import datetime

class ObiektySportowe():
    def __init__(self, nazwa, adres, godzinyOtwarcia, cennik):
        self.nazwa = nazwa
        self.adres = adres
        self.godzinyOtwarcia = godzinyOtwarcia
        self.cennik = cennik
        # uzycie datetime do konwersji godzin otwarcia i zamkniecia i porównania jej z aktualną godziną
    def czy_otwarte(godzinyOtwarcia):
        godziny = godzinyOtwarcia.split("-");
        otwarcie = datetime.strptime(godziny[0], "%H:%M").time();
        zamkniecie = datetime.strptime(godziny[1], "%H:%M").time();
        teraz = datetime.now().time();
        return otwarcie <= teraz < zamkniecie;
    def WyswietlObiekty(listaObiektow):
        for obiekt in listaObiektow:
            obiekt.info()
    def info(self):
        print(f"Nazwa: {self.nazwa}")
        print(f"Adres: {self.adres}")
        print(f"Godziny otwarcia: {self.godzinyOtwarcia}")
        print(f"Cennik:")
        for nazwa, cena in self.cennik:
            print(f"- {nazwa}: {cena} zł")
        print(f"Status: {'Otwarty' if ObiektySportowe.czy_otwarte(self.godzinyOtwarcia) else 'Zamknięty'}")

class Silownia(ObiektySportowe):
    def __init__(self, nazwa, adres, godzinyOtwarcia, cennik, sprzet):
        # super dziedziczenie z klasy obiektu sportowego
        super().__init__(nazwa, adres, godzinyOtwarcia, cennik)
        self.sprzet = sprzet
    def dodajSprzet(self, sprzet):
    # rozróznienie czy lista czy string
        if isinstance(sprzet, list):
            self.sprzet.extend(sprzet)
        else:
            self.sprzet.append(sprzet)
    def info(self):
        super().info()
        print(f"Sprzęt:")
        for item in self.sprzet:
            print(f"- {item}")
        print()
class Basen(ObiektySportowe):
    def __init__(self, nazwa, adres, godzinyOtwarcia, cennik, strefa):
        super().__init__(nazwa, adres, godzinyOtwarcia, cennik)
        self.strefa = strefa
    def info(self):
        super().info()
        print(f"Strefa:")
        for item in self.strefa:
            print(f"- {item}")
        print()
class Kort(ObiektySportowe):
    def __init__(self, nazwa, adres, godzinyOtwarcia, cennik, rodzajPodloza):
        super().__init__(nazwa, adres, godzinyOtwarcia, cennik)
        self.rodzajPodloza = rodzajPodloza
    def info(self):
        super().info()
        print(f"Rodzaj podłoża: {self.rodzajPodloza}")
        print()

s1 = Silownia(
    "FlyGym",
    "ul. Warszawska 13",
    "6:00-22:00",
    [("Wejściówka jednorazowa", 20), ("Karnet miesięczny", 135)],
    ["Wolne ciezary", "Maszyny"]
)
b1 = Basen(
    "AquaFun",
    "ul. Długa 6",
    "8:00-20:00",
    [("1 godzina", 25), ("2 godziny", 40), ("całodobowy", 75)],
    ["Relaks", "Sport", "Dla dzieci"]
)
k1 = Kort(
    "TennisMaster",
    "ul. Rakietowa 8",
    "6:00-22:00",
    [("1 godzina", 10), ("2 godziny", 18)],
    "Beton"
)

listaObiektow = [s1, b1, k1]
ObiektySportowe.WyswietlObiekty(listaObiektow)