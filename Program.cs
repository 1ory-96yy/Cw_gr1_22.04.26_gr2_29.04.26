using System;
using System.Collections.Generic;

namespace ConsoleApp21
{
    // Klasa Czytelnik
    class Czytelnik
    {
        public string Imie { get; set; }
        public string Nazwisko { get; set; }
        public int NumerKarty { get; set; }
        public int LiczbaWypozyczonychKsiazek { get; set; }

        public Czytelnik(string imie, string nazwisko, int numerKarty)
        {
            Imie = imie;
            Nazwisko = nazwisko;
            NumerKarty = numerKarty;
            LiczbaWypozyczonychKsiazek = 0;
        }

        public void WyswietlInformacje()
        {
            Console.WriteLine($"Czytelnik: {Imie} {Nazwisko}");
            Console.WriteLine($"Numer karty: {NumerKarty}");
            Console.WriteLine($"Wypożyczone książki: {LiczbaWypozyczonychKsiazek}");
        }
    }

    // Klasa Ksiazka
    class Ksiazka
    {
        public string Tytul { get; set; }
        public string Autor { get; set; }
        public int LiczbaEgzemplarzy { get; set; }
        public int RokWydania { get; set; }

        public Ksiazka(string tytul, string autor, int liczbaEgzemplarzy, int rokWydania)
        {
            Tytul = tytul;
            Autor = autor;
            LiczbaEgzemplarzy = liczbaEgzemplarzy;
            RokWydania = rokWydania;
        }

        public void WyswietlInformacje()
        {
            Console.WriteLine($"Tytuł: {Tytul}");
            Console.WriteLine($"Autor: {Autor}");
            Console.WriteLine($"Rok wydania: {RokWydania}");
            Console.WriteLine($"Dostępne egzemplarze: {LiczbaEgzemplarzy}");
            Console.WriteLine("----------------------------");
        }
    }

    // Klasa Biblioteka
    class Biblioteka
    {
        private List<Ksiazka> ksiazki = new List<Ksiazka>();

        // Dodawanie książki
        public void DodajKsiazke(Ksiazka ksiazka)
        {
            ksiazki.Add(ksiazka);
        }

        // Wyświetlanie wszystkich książek
        public void WyswietlKsiazki()
        {
            Console.WriteLine("Lista książek w bibliotece:\n");

            foreach (Ksiazka ksiazka in ksiazki)
            {
                ksiazka.WyswietlInformacje();
            }
        }

        // Wyszukiwanie książki po tytule
        public Ksiazka ZnajdzKsiazke(string tytul)
        {
            foreach (Ksiazka ksiazka in ksiazki)
            {
                if (ksiazka.Tytul.ToLower() == tytul.ToLower())
                {
                    return ksiazka;
                }
            }

            return null;
        }

        // Wypożyczanie książki
        public void WypozyczKsiazke(string tytul, Czytelnik czytelnik)
        {
            Ksiazka ksiazka = ZnajdzKsiazke(tytul);

            if (ksiazka != null && ksiazka.LiczbaEgzemplarzy > 0)
            {
                ksiazka.LiczbaEgzemplarzy--;
                czytelnik.LiczbaWypozyczonychKsiazek++;

                Console.WriteLine(
                    $"{czytelnik.Imie} wypożyczył książkę: {ksiazka.Tytul}");
            }
            else
            {
                Console.WriteLine("Książka jest niedostępna.");
            }
        }

        // Zwrot książki
        public void ZwrocKsiazke(string tytul, Czytelnik czytelnik)
        {
            Ksiazka ksiazka = ZnajdzKsiazke(tytul);

            if (ksiazka != null)
            {
                ksiazka.LiczbaEgzemplarzy++;
                czytelnik.LiczbaWypozyczonychKsiazek--;

                Console.WriteLine(
                    $"{czytelnik.Imie} zwrócił książkę: {ksiazka.Tytul}");
            }
        }

        // Obliczanie łącznej liczby egzemplarzy
        public int ObliczLiczbeEgzemplarzy()
        {
            int suma = 0;

            foreach (Ksiazka ksiazka in ksiazki)
            {
                suma += ksiazka.LiczbaEgzemplarzy;
            }

            return suma;
        }
    }

    // Klasa Program
    class Program
    {
        static void Main(string[] args)
        {
            // Utworzenie biblioteki
            Biblioteka biblioteka = new Biblioteka();

            // Dodanie przykładowych książek
            biblioteka.DodajKsiazke(
                new Ksiazka("Wiedźmin", "Andrzej Sapkowski", 3, 1993));

            biblioteka.DodajKsiazke(
                new Ksiazka("Pan Tadeusz", "Adam Mickiewicz", 2, 1834));

            biblioteka.DodajKsiazke(
                new Ksiazka("Lalka", "Bolesław Prus", 4, 1890));

            // Utworzenie czytelnika
            Czytelnik czytelnik =
                new Czytelnik("Jan", "Kowalski", 1001);

            // Wyświetlenie książek
            biblioteka.WyswietlKsiazki();

            // Informacje o czytelniku
            czytelnik.WyswietlInformacje();

            // Wypożyczenie książki
            biblioteka.WypozyczKsiazke("Lalka", czytelnik);

            Console.WriteLine("\nStan biblioteki po wypożyczeniu:\n");

            // Ponowne wyświetlenie książek
            biblioteka.WyswietlKsiazki();

            // Zwrot książki
            biblioteka.ZwrocKsiazke("Lalka", czytelnik);

            Console.WriteLine("\nStan biblioteki po zwrocie:\n");

            biblioteka.WyswietlKsiazki();

            // Łączna liczba egzemplarzy
            Console.WriteLine(
                $"Łączna liczba egzemplarzy: {biblioteka.ObliczLiczbeEgzemplarzy()}");

            Console.ReadKey();
        }
    }
}