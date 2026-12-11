namespace Webshop.Models
{
    public class Narudzba
    {
        private static int _sljedeciId = 1;

        public int Id { get; }
        public Kupac Kupac { get; }
        public List<StavkaNarudzbe> Stavke { get; }
        public DateTime DatumKupnje { get; }
        public StatusNarudzbe Status { get; private set; }

        public Narudzba(Kupac kupac, List<StavkaNarudzbe> stavke)
        {
            Id = _sljedeciId++;
            Kupac = kupac;
            Stavke = stavke;
            DatumKupnje = DateTime.Now;
            Status = StatusNarudzbe.UObradi;
        }

        public decimal UkupnaCijena
        {
            get
            {
                decimal ukupno = 0;
                foreach (StavkaNarudzbe stavka in Stavke)
                {
                    ukupno += stavka.UkupnaCijena;
                }
                return ukupno;
            }
        }

        public void PromijeniStatus(StatusNarudzbe noviStatus)
        {
            if (noviStatus == StatusNarudzbe.Otkazano)
            {
                foreach (StavkaNarudzbe stavka in Stavke)
                {
                    stavka.Proizvod.PovecajStanje(stavka.Kolicina);
                }
            }

            Status = noviStatus;
        }

        private string StatusTekst()
        {
            if (Status == StatusNarudzbe.UObradi)
            {
                return "U obradi";
            }
            return Status.ToString();
        }

        public override string ToString()
        {
            return $"[{Id}] {Kupac.Ime} {Kupac.Prezime} | {Stavke.Count} stavke | {UkupnaCijena} EUR | {DatumKupnje.ToString("yyyy-MM-dd")} | {StatusTekst()}";
        }
    }
}