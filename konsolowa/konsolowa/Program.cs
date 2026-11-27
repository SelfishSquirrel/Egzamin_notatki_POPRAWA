using System;
using System.Collections.Generic;

namespace MainProgram
{
    public class Program
    {
        public static void Main(string[] argc)
        {
            notatka not1 = new notatka("Dziady cz. 3", "Ksiazka ciekawa");
            not1.PrintTextInfo();
            not1.PrintAllInfo();


            notatka not2 = new notatka("Metro 2033", "Ksiazka o apokalipsie");
            not2.PrintTextInfo();
            not2.PrintAllInfo();
        }
    }

    public class notatka
    {
        private static int utworzoneNotatki = 0;
        private int id = 0;
        protected string tytul = String.Empty;
        protected string tresc = String.Empty;

        public notatka(string newTutyl, string newTresc)
        {
            utworzoneNotatki++;
            id = utworzoneNotatki;
            tytul = newTutyl;
            tresc = newTresc;
        }

        public void PrintTextInfo()
        {
            Console.WriteLine($"Tutyl: {tytul}, Tresc: {tresc}");
        }

        public void PrintAllInfo()
        {
            Console.WriteLine($"{utworzoneNotatki}; {id}; {tytul}; {tresc}");
        }

    }
}
