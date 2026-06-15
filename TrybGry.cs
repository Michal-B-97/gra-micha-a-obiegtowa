using System;
using System.Diagnostics;

namespace SzostyZmyslLiczb
{
    class GraStandardowa : TrybGry
    {
        public GraStandardowa(TablicaWynikow tablica, Ustawienia ust, Translator translator, string imie) 
            : base(tablica, ust, translator, imie) 
        { 
        }

        public override void PrzeprowadzRunde()
        {
            Console.Clear();
            Console.WriteLine($"--- {tr.T("TRYB STANDARDOWY", "STANDARD MODE")} ---");
            
            int poziom = WybierzPoziom(out int maxLiczba);
            
            bool trybZakladu = false;
            int limitProb = 0;

            if (ustawienia.PytajOZaklad)
            {
                limitProb = UstalZaklad(out trybZakladu);
            }
            
            int liczbaDoZgadniecia = rand.Next(1, maxLiczba + 1);
            int liczbaProb = 0;
            int strzal = 0;
            bool przegrana = false;

            Console.WriteLine($"\n{tr.T("Zgadnij liczbe od 1 do", "Guess a number from 1 to")} {maxLiczba}:");

            Stopwatch stoper = new Stopwatch();
            stoper.Start();

            do
            {
                liczbaProb++;
                Console.WriteLine($"--- {tr.T("Proba", "Attempt")} #{liczbaProb} ---");
                if (trybZakladu) Console.WriteLine($"({tr.T("Pozostalo prob", "Attempts left")}: {limitProb - liczbaProb + 1})");
                Console.Write(tr.T("Podaj liczbe: ", "Enter number: "));

                if (!int.TryParse(Console.ReadLine() ?? "", out strzal))
                {
                    Console.WriteLine(tr.T("Niepoprawny format wejscia! Sprobuj ponownie.\n", "Invalid input! Try again.\n"));
                    liczbaProb--;
                    continue;
                }

                ReagujNaStrzal(strzal, liczbaDoZgadniecia);

                if (trybZakladu && strzal != liczbaDoZgadniecia && liczbaProb >= limitProb)
                {
                    stoper.Stop();
                    Console.WriteLine($"\n❌ {tr.T("PRZEGRALES ZAKLAD! Przekroczono limit prob.", "YOU LOST THE BET! Attempt limit exceeded.")}");
                    Console.WriteLine($"{tr.T("Szukana liczba to:", "The number was:")} {liczbaDoZgadniecia}\n");
                    przegrana = true;
                    break;
                }

            } while (strzal != liczbaDoZgadniecia);

            stoper.Stop();
            int czasGry = (int)stoper.Elapsed.TotalSeconds;

            if (!przegrana && strzal == liczbaDoZgadniecia)
            {
                ZapytajOImie(); 
                
                Console.WriteLine($"{imieGracza}, {tr.T("udalo ci sie odgadnac liczbe w", "you guessed the number in")} **{liczbaProb} {tr.T("probach", "attempts")}!**");
                Console.WriteLine($"{tr.T("Czas gry:", "Game time:")} {czasGry} {tr.T("sekund.", "seconds.")}\n");
                tablicaWynikow.DodajWynik(imieGracza, poziom, liczbaProb, czasGry, false);
            }
        }

        private int UstalZaklad(out bool trybZakladu)
        {
            Console.Write($"\n{tr.T("Czy chcesz zagrac w trybie zakladu? (okreslasz max liczbe prob) (t/n): ", "Do you want to play bet mode? (set max attempts) (y/n): ")}");
            string odpZaklad = Console.ReadLine() ?? "";
            trybZakladu = !string.IsNullOrEmpty(odpZaklad) && (odpZaklad[0] == 't' || odpZaklad[0] == 'T' || odpZaklad[0] == 'y' || odpZaklad[0] == 'Y');
            int limitProb = 0;

            if (trybZakladu)
            {
                Console.Write(tr.T("Podaj w ilu maksymalnie probach zgadniesz liczbe: ", "Enter max attempts to guess the number: "));
                while (!int.TryParse(Console.ReadLine() ?? "", out limitProb) || limitProb <= 0)
                {
                    Console.Write(tr.T("Niepoprawna wartosc! Podaj dodatnia liczbe: ", "Invalid value! Enter a positive number: "));
                }
                Console.WriteLine($"\n{tr.T("ZAKLAD PRZYJETY! Musisz zgadnac w maksymalnie", "BET ACCEPTED! You must guess in max")} {limitProb} {tr.T("probach.", "attempts.")}");
            }

            return limitProb;
        }
    }
}