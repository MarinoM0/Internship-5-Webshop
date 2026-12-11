using Webshop.Models;

namespace Webshop
{
    internal class Program
    {
        static List<Proizvod> proizvodi = new List<Proizvod>();
        static List<Kupac> kupci = new List<Kupac>();
        static List<Narudzba> narudzbe = new List<Narudzba>();

        static void Main(string[] args)
        {
            DodajPocetneProizvode();
            DodajPocetneKupce();

            bool radi = true;
            while (radi)
            {
                Console.Clear();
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
                    case "2":
                        IzbornikNarudzbi();
                        break;
                    case "3":
                        radi = false;
                        break;
                    default:
                        Console.WriteLine("Neispravan odabir.");
                        Pauza();
                        break;
                }
            }
        }

        static void IzbornikProizvoda()
        {
            bool radi = true;
            while (radi)
            {
                Console.Clear();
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
                    case "2":
                        DodajProizvod();
                        break;
                    case "3":
                        PretraziProizvode();
                        break;
                    case "4":
                        radi = false;
                        break;
                    default:
                        Console.WriteLine("Neispravan odabir.");
                        break;
                }

                if (radi)
                {
                    Pauza();
                }
            }
        }

        static void IzbornikNarudzbi()
        {
            bool radi = true;
            while (radi)
            {
                Console.Clear();
                Console.WriteLine("1 - Prikaz svih narudzbi");
                Console.WriteLine("2 - Nova narudzba");
                Console.WriteLine("3 - Promjena statusa narudzbe");
                Console.WriteLine("4 - Povratak na prethodni izbornik");
                Console.Write("Odabir: ");
                string? odabir = Console.ReadLine();

                switch (odabir)
                {
                    case "1":
                        PrikaziNarudzbe();
                        break;
                    case "2":
                        NovaNarudzba();
                        break;
                    case "3":
                        PromijeniStatusNarudzbe();
                        break;
                    case "4":
                        radi = false;
                        break;
                    default:
                        Console.WriteLine("Neispravan odabir.");
                        break;
                }

                if (radi)
                {
                    Pauza();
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

        static void DodajProizvod()
        {
            Console.Write("Naziv: ");
            string? naziv = Console.ReadLine();
            while (string.IsNullOrWhiteSpace(naziv))
            {
                Console.Write("Naziv ne smije biti prazan. Naziv: ");
                naziv = Console.ReadLine();
            }

            Kategorija kategorija = UnosKategorije();

            Console.Write("Cijena: ");
            decimal cijena;
            while (!decimal.TryParse(Console.ReadLine(), out cijena) || cijena <= 0)
            {
                Console.Write("Cijena mora biti broj veci od 0. Cijena: ");
            }

            Console.Write("Kolicina na stanju: ");
            int kolicina;
            while (!int.TryParse(Console.ReadLine(), out kolicina) || kolicina < 0)
            {
                Console.Write("Kolicina mora biti cijeli broj, 0 ili veci. Kolicina na stanju: ");
            }

            Proizvod proizvod = new Proizvod(naziv, kategorija, cijena, kolicina);
            proizvodi.Add(proizvod);

            Console.WriteLine("Proizvod je dodan:");
            Console.WriteLine(proizvod);
        }

        static Kategorija UnosKategorije()
        {
            while (true)
            {
                Console.WriteLine("Kategorija:");
                Console.WriteLine("1 - Elektronika");
                Console.WriteLine("2 - Periferija");
                Console.WriteLine("3 - Software");
                Console.WriteLine("4 - Ostalo");
                Console.Write("Odabir: ");
                string? odabir = Console.ReadLine();

                switch (odabir)
                {
                    case "1":
                        return Kategorija.Elektronika;
                    case "2":
                        return Kategorija.Periferija;
                    case "3":
                        return Kategorija.Software;
                    case "4":
                        return Kategorija.Ostalo;
                    default:
                        Console.WriteLine("Neispravan odabir.");
                        break;
                }
            }
        }

        static void PretraziProizvode()
        {
            Console.WriteLine("1 - Pretrazivanje po nazivu");
            Console.WriteLine("2 - Pretrazivanje po kategoriji");
            Console.Write("Odabir: ");
            string? odabir = Console.ReadLine();

            switch (odabir)
            {
                case "1":
                    PretraziPoNazivu();
                    break;
                case "2":
                    PretraziPoKategoriji();
                    break;
                default:
                    Console.WriteLine("Neispravan odabir.");
                    break;
            }
        }

        static void PretraziPoNazivu()
        {
            Console.Write("Unesi naziv ili dio naziva: ");
            string? pojam = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(pojam))
            {
                Console.WriteLine("Pojam za pretrazivanje ne smije biti prazan.");
                return;
            }

            bool pronaden = false;
            foreach (Proizvod proizvod in proizvodi)
            {
                if (proizvod.Naziv.ToLower().Contains(pojam.ToLower()))
                {
                    Console.WriteLine(proizvod);
                    pronaden = true;
                }
            }

            if (!pronaden)
            {
                Console.WriteLine("Nema proizvoda s tim nazivom.");
            }
        }

        static void PretraziPoKategoriji()
        {
            Kategorija kategorija = UnosKategorije();

            bool pronaden = false;
            foreach (Proizvod proizvod in proizvodi)
            {
                if (proizvod.Kategorija == kategorija)
                {
                    Console.WriteLine(proizvod);
                    pronaden = true;
                }
            }

            if (!pronaden)
            {
                Console.WriteLine("Nema proizvoda u toj kategoriji.");
            }
        }

        static void PrikaziNarudzbe()
        {
            if (narudzbe.Count == 0)
            {
                Console.WriteLine("Nema narudzbi.");
                return;
            }

            foreach (Narudzba narudzba in narudzbe)
            {
                Console.WriteLine(narudzba);
            }
        }

        static void NovaNarudzba()
        {
            Console.WriteLine("Kupci:");
            foreach (Kupac k in kupci)
            {
                Console.WriteLine(k);
            }

            Kupac? kupac = null;
            while (kupac == null)
            {
                Console.Write("Id kupca: ");
                if (int.TryParse(Console.ReadLine(), out int idKupca))
                {
                    kupac = PronadiKupca(idKupca);
                }

                if (kupac == null)
                {
                    Console.WriteLine("Kupac s tim id-em ne postoji.");
                }
            }

            List<StavkaNarudzbe> stavke = new List<StavkaNarudzbe>();
            while (true)
            {
                Console.WriteLine();
                PrikaziProizvode();
                Console.Write("Id proizvoda (0 za kraj): ");
                if (!int.TryParse(Console.ReadLine(), out int idProizvoda))
                {
                    Console.WriteLine("Neispravan unos.");
                    continue;
                }

                if (idProizvoda == 0)
                {
                    break;
                }

                Proizvod? proizvod = PronadiProizvod(idProizvoda);
                if (proizvod == null)
                {
                    Console.WriteLine("Proizvod s tim id-em ne postoji.");
                    continue;
                }

                bool vecDodan = false;
                foreach (StavkaNarudzbe stavka in stavke)
                {
                    if (stavka.Proizvod == proizvod)
                    {
                        vecDodan = true;
                    }
                }

                if (vecDodan)
                {
                    Console.WriteLine("Taj proizvod je vec dodan u narudzbu.");
                    continue;
                }

                Console.Write("Kolicina: ");
                if (!int.TryParse(Console.ReadLine(), out int kolicina) || kolicina <= 0)
                {
                    Console.WriteLine("Kolicina mora biti cijeli broj veci od 0.");
                    continue;
                }

                if (kolicina > proizvod.KolicinaNaStanju)
                {
                    Console.WriteLine($"Nema dovoljno na stanju. Dostupno: {proizvod.KolicinaNaStanju}");
                    continue;
                }

                stavke.Add(new StavkaNarudzbe(proizvod, kolicina));
                Console.WriteLine("Stavka je dodana.");
            }

            if (stavke.Count == 0)
            {
                Console.WriteLine("Narudzba nema stavki i nije kreirana.");
                return;
            }

            Console.WriteLine();
            Console.WriteLine($"Kupac: {kupac.Ime} {kupac.Prezime}");
            decimal ukupno = 0;
            foreach (StavkaNarudzbe stavka in stavke)
            {
                Console.WriteLine($"{stavka.Proizvod.Naziv} x {stavka.Kolicina} = {stavka.UkupnaCijena} EUR");
                ukupno += stavka.UkupnaCijena;
            }
            Console.WriteLine($"Ukupno: {ukupno} EUR");

            Console.Write("Potvrdi narudzbu (d/n): ");
            string? potvrda = Console.ReadLine();
            if (potvrda != "d" && potvrda != "D")
            {
                Console.WriteLine("Narudzba je odbacena.");
                return;
            }

            foreach (StavkaNarudzbe stavka in stavke)
            {
                stavka.Proizvod.SmanjiStanje(stavka.Kolicina);
            }

            Narudzba narudzba = new Narudzba(kupac, stavke);
            narudzbe.Add(narudzba);

            Console.WriteLine("Narudzba je kreirana:");
            Console.WriteLine(narudzba);
        }

        static void PromijeniStatusNarudzbe()
        {
            if (narudzbe.Count == 0)
            {
                Console.WriteLine("Nema narudzbi.");
                return;
            }

            PrikaziNarudzbe();
            Console.Write("Id narudzbe: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Neispravan unos.");
                return;
            }

            Narudzba? narudzba = PronadiNarudzbu(id);
            if (narudzba == null)
            {
                Console.WriteLine("Narudzba s tim id-em ne postoji.");
                return;
            }

            if (narudzba.Status == StatusNarudzbe.Otkazano)
            {
                Console.WriteLine("Otkazana narudzba se ne moze mijenjati.");
                return;
            }

            StatusNarudzbe noviStatus = UnosStatusa();
            if (noviStatus == narudzba.Status)
            {
                Console.WriteLine("Narudzba vec ima taj status.");
                return;
            }

            narudzba.PromijeniStatus(noviStatus);
            Console.WriteLine("Status je promijenjen:");
            Console.WriteLine(narudzba);
        }

        static StatusNarudzbe UnosStatusa()
        {
            while (true)
            {
                Console.WriteLine("Novi status:");
                Console.WriteLine("1 - U obradi");
                Console.WriteLine("2 - Poslano");
                Console.WriteLine("3 - Dostavljeno");
                Console.WriteLine("4 - Otkazano");
                Console.Write("Odabir: ");
                string? odabir = Console.ReadLine();

                switch (odabir)
                {
                    case "1":
                        return StatusNarudzbe.UObradi;
                    case "2":
                        return StatusNarudzbe.Poslano;
                    case "3":
                        return StatusNarudzbe.Dostavljeno;
                    case "4":
                        return StatusNarudzbe.Otkazano;
                    default:
                        Console.WriteLine("Neispravan odabir.");
                        break;
                }
            }
        }

        static Narudzba? PronadiNarudzbu(int id)
        {
            foreach (Narudzba narudzba in narudzbe)
            {
                if (narudzba.Id == id)
                {
                    return narudzba;
                }
            }
            return null;
        }

        static Kupac? PronadiKupca(int id)
        {
            foreach (Kupac kupac in kupci)
            {
                if (kupac.Id == id)
                {
                    return kupac;
                }
            }
            return null;
        }

        static Proizvod? PronadiProizvod(int id)
        {
            foreach (Proizvod proizvod in proizvodi)
            {
                if (proizvod.Id == id)
                {
                    return proizvod;
                }
            }
            return null;
        }

        static void DodajPocetneProizvode()
        {
            proizvodi.Add(new Proizvod("Tipkovnica", Kategorija.Periferija, 50, 12));
            proizvodi.Add(new Proizvod("Mis", Kategorija.Periferija, 19.99m, 30));
            proizvodi.Add(new Proizvod("Monitor", Kategorija.Elektronika, 150, 5));
            proizvodi.Add(new Proizvod("Win11", Kategorija.Software, 29.99m, 100));
        }

        static void DodajPocetneKupce()
        {
            kupci.Add(new Kupac("Marino", "Maric"));
            kupci.Add(new Kupac("Marko", "Maric"));
            kupci.Add(new Kupac("Ivan", "Ivic"));
        }

        static void Pauza()
        {
            Console.WriteLine();
            Console.Write("Pritisni bilo koju tipku za nastavak...");
            Console.ReadKey();
        }
    }
}