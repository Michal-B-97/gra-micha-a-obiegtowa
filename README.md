# gra-micha-a-obiegtowa
# Szósty Zmysł Liczb 🎮

Konsolowa gra w zgadywanie ukrytej liczby napisana w języku C#. Projekt jest w pełni obiektowy i został zbudowany z wykorzystaniem czterech głównych filarów programowania obiektowego (OOP): abstrakcji, hermetyzacji, dziedziczenia oraz polimorfizmu.

## 🌟 Funkcje gry

* **Dwa tryby rozgrywki:**
  * **Gra Standardowa:** Klasyczne zgadywanie liczby z opcjonalnym systemem "Zakładu" (gracz deklaruje, w ilu maksymalnie próbach odgadnie liczbę).
  * **Nowa Gra Plus (NG+):** Tryb bez zakładów, w którym gra co kilka strzałów (w zależności od poziomu trudności) przelosowuje ukrytą liczbę, zmieniając zasady gry w trakcie!
* **Trzy poziomy trudności:** Łatwy (1-10), Średni (1-50) oraz Trudny (1-150).
* **Hall of Fame:** System zapisu najlepszych wyników do pliku tekstowego (`top5.txt`). Wyniki są sortowane po ilości prób oraz czasie gry (w sekundach).
* **Wielojęzyczność:** Możliwość płynnego przełączania interfejsu pomiędzy językiem polskim (PL) i angielskim (EN) z poziomu menu ustawień.
* **Menu Ustawień:** Opcje zmiany języka, czyszczenia tabeli wyników oraz włączania/wyłączania pytań o tryb zakładu.

## 🏗️ Architektura i Programowanie Obiektowe (OOP)

Projekt został podzielony na 11 osobnych plików (`.cs`), z których każdy odpowiada za jedno konkretne zadanie (Zasada Pojedynczej Odpowiedzialności - SRP). Zastosowano w nim:

1. **Dziedziczenie (Inheritance):** Klasy `GraStandardowa` oraz `GraPlus` dziedziczą wspólne cechy i metody (np. wczytywanie imienia, generowanie komunikatów) z klasy bazowej `TrybGry`.
2. **Polimorfizm (Polymorphism):** Przesłonięcie abstrakcyjnej metody `PrzeprowadzRunde()`. Główna pętla gry nie musi wiedzieć, jaki tryb został wybrany – po prostu uruchamia rundę, a odpowiedni kod wykonuje się sam w zależności od wybranego trybu (obiektu).
3. **Hermetyzację (Encapsulation):** Chronienie kluczowych danych, np. ukrycie listy wyników (`private List<Wynik> wszystkieWyniki`) w klasie `TablicaWynikow` i udostępnienie do niej dostępu tylko poprzez specjalnie wyznaczone, bezpieczne metody.
4. **Abstrakcję (Abstraction):** Klasa `TrybGry` jest abstrakcyjna – służy tylko jako fundament dla innych trybów. Cała skomplikowana logika działania programu jest "ukryta" pod jedną prostą komendą `gra.Start()` w głównym pliku aplikacji.

## 📁 Struktura plików

* `Program.cs` - Punkt wejścia do aplikacji.
* `Aplikacja.cs` - Główny kontroler zarządzający menu i nawigacją.
* `Rozgrywka.cs` - Menedżer uruchamiający odpowiednie tryby gry.
* `TrybGry.cs` - Abstrakcyjna klasa bazowa dla wszystkich trybów.
* `GraStandardowa.cs` - Logika klasycznego trybu gry.
* `GraPlus.cs` - Logika trybu z przelosowywaniem liczby.
* `TablicaWynikow.cs` - Odczyt, sortowanie i zapis wyników do pliku `top5.txt`.
* `Wynik.cs` - Model pojedynczego rekordu wyniku.
* `Ustawienia.cs` - Przechowywanie konfiguracji (język, opcje zakładów).
* `Translator.cs` - Prosty system tłumaczeń obsługujący dwujęzyczność.
* `JezykGry.cs` - Typ wyliczeniowy (enum) dostępnych języków.

## 🚀 Jak uruchomić?

1. Upewnij się, że masz zainstalowany pakiet **.NET SDK**.
2. Pobierz lub sklonuj repozytorium na swój dysk.
3. Otwórz terminal / wiersz poleceń i przejdź do folderu z plikami projektu.
4. Wpisz poniższą komendę i naciśnij `Enter`:

```bash
dotnet run
