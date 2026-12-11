namespace Webshop.Models
{
    public class Kupac
    {
        private static int _sljedeciId = 1;

        public int Id { get; }
        public string Ime { get; }
        public string Prezime { get; }

        public Kupac(string ime, string prezime)
        {
            Id = _sljedeciId++;
            Ime = ime;
            Prezime = prezime;
        }

        public override string ToString()
        {
            return $"[{Id}] {Ime} {Prezime}";
        }
    }
}