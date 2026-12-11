using Webshop.Models;

namespace Webshop
{
    internal class Program
    {
        static List<Proizvod> proizvodi = new List<Proizvod>();

        static void Main(string[] args)
        {
            DodajPocetneProizvode();

            bool radi = true;
            while (radi)
            {
                Console.WriteLine();
                Console.WriteLine("1 - Proizvodi");
                Console.WriteLine("2 - Narudzbe");
                Console.WriteLine("3 - Izlaz iz programa");
                Console.Write("Odabir: ");
                string? odabir = Console.ReadLine();

                switch (odabir)
                {
                    case "1":
                        IzbornikProizvoda();
                        break;
                    case "3":
                        radi = false;
                        break;
                    default:
                        Console.WriteLine("Neispravan odabir.");
                        break;
                }
            }
        }

        static void IzbornikProizvoda()
        {
            bool radi = true;
            while (radi)
            {
                Console.WriteLine();
                Console.WriteLine("1 - Prikaz svih proizvoda");
                Console.WriteLine("2 - Dodavanje proizvoda");
                Console.WriteLine("3 - Pretrazivanje proizvoda");
                Console.WriteLine("4 - Povratak na prethodni izbornik");
                Console.Write("Odabir: ");
                string? odabir = Console.ReadLine();

                switch (odabir)
                {
                    case "1":
                        PrikaziProizvode();
                        break;
                    case "4":
                        radi = false;
                        break;
                    default:
                        Console.WriteLine("Neispravan odabir.");
                        break;
                }
            }
        }

        static void PrikaziProizvode()
        {
            if (proizvodi.Count == 0)
            {
                Console.WriteLine("Nema proizvoda.");
                return;
            }

            foreach (Proizvod proizvod in proizvodi)
            {
                Console.WriteLine(proizvod);
            }
        }

        static void DodajPocetneProizvode()
        {
            proizvodi.Add(new Proizvod("Tipkovnica", Kategorija.Periferija, 50, 12));
            proizvodi.Add(new Proizvod("Mis", Kategorija.Periferija, 19.99m, 30));
            proizvodi.Add(new Proizvod("Monitor", Kategorija.Elektronika, 150, 5));
            proizvodi.Add(new Proizvod("Win11", Kategorija.Software, 29.99m, 100));
        }
    }
}