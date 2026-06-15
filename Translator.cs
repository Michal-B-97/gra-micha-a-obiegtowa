using System;
using System.Diagnostics;

namespace SzostyZmyslLiczb
{
    class GraPlus : TrybGry
    {
        public GraPlus(TablicaWynikow tablica, Ustawienia ust, Translator translator, string imie) 
            : base(tablica, ust, translator, imie) 
        { 
        }

        public override void PrzeprowadzRunde()
        {
            Console.Clear();
            Console.WriteLine($"--- {tr.T("NOWA GRA PLUS (Brak zakladu, przelosowania)", "NEW GAME PLUS (No bets, re-rolls)")} ---");
            
            int poziom = WybierzPoziom(out int maxLiczba);
            
            int liczbaDoZgadniecia = rand.Next(1, maxLiczba + 1);
            int liczbaProb = 0;
            int strzal = 0;

            int limitPrzelosowania = poziom == 1 ? 6 : (poziom == 2 ? 7 : 8);

            Console.WriteLine($"\n{tr.T("Zgadnij liczbe od 1 do", "Guess a number from 1 to")} {maxLiczba}:");

            Stopwatch stoper = new Stopwatch();
            stoper.Start();

            do
            {
                if (liczbaProb > 0 && liczbaProb % limitPrzelosowania == 0)
                {
                    liczbaDoZgadniecia = rand.Next(1, maxLiczba + 1);
                    Console.WriteLine($"\n[✨] {tr.T("UWAGA! Liczba zostala przelosowana!", "WARNING! The number has been re-rolled!")}\n");
                }

                liczbaProb++;
                Console.WriteLine($"--- {tr.T("Proba", "Attempt")} #{liczbaProb} ---");
                Console.Write(tr.T("Podaj liczbe: ", "Enter number: "));

                if (!int.TryParse(Console.ReadLine() ?? "", out strzal))
                {
                    Console.WriteLine(tr.T("Niepoprawny format wejscia! Sprobuj ponownie.\n", "Invalid input! Try again.\n"));
                    liczbaProb--;
                    continue;
                }

                ReagujNaStrzal(strzal, liczbaDoZgadniecia);

            } while (strzal != liczbaDoZgadniecia);

            stoper.Stop();
            int czasGry = (int)stoper.Elapsed.TotalSeconds;

            ZapytajOImie();

            Console.WriteLine($"{imieGracza}, {tr.T("udalo ci sie odgadnac liczbe w", "you guessed the number in")} **{liczbaProb} {tr.T("probach", "attempts")}!**");
            Console.WriteLine($"{tr.T("Czas gry:", "Game time:")} {czasGry} {tr.T("sekund.", "seconds.")}\n");
            
            tablicaWynikow.DodajWynik(imieGracza, poziom, liczbaProb, czasGry, true);
        }
    }
}