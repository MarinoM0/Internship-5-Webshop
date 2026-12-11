namespace Webshop.Models
{
    public class StavkaNarudzbe
    {
        public Proizvod Proizvod { get; }
        public int Kolicina { get; }

        public StavkaNarudzbe(Proizvod proizvod, int kolicina)
        {
            Proizvod = proizvod;
            Kolicina = kolicina;
        }

        public decimal UkupnaCijena
        {
            get { return Proizvod.Cijena * Kolicina; }
        }
    }
}