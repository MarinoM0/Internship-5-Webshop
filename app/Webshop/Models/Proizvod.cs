namespace Webshop.Models
{
    public class Proizvod
    {
        private static int _sljedeciId = 1;

        public int Id { get; }
        public string Naziv { get; }
        public Kategorija Kategorija { get; }
        public decimal Cijena { get; }
        public int KolicinaNaStanju { get; private set; }

        public Proizvod(string naziv, Kategorija kategorija, decimal cijena, int kolicinaNaStanju)
        {
            Id = _sljedeciId++;
            Naziv = naziv;
            Kategorija = kategorija;
            Cijena = cijena;
            KolicinaNaStanju = kolicinaNaStanju;
        }

        public void SmanjiStanje(int kolicina)
        {
            KolicinaNaStanju -= kolicina;
        }

        public void PovecajStanje(int kolicina)
        {
            KolicinaNaStanju += kolicina;
        }

        public override string ToString()
        {
            return $"[{Id}] {Naziv} | {Kategorija} | {Cijena} EUR | na stanju: {KolicinaNaStanju}";
        }
    }
}