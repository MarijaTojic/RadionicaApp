using System.Collections.Generic;

namespace RadionicaApp.Models
{
    public class Ucesnik
    {
        public string KorisnickoIme { get; set; }
        public string Sifra { get; set; }
        public string JMBG { get; set; }
        public string Ime { get; set; }
        public string Prezime { get; set; }
        public string DatumRodjenja { get; set; }
        public string Email { get; set; }
        public string NivoObrazovanja { get; set; }
        public List<string> ListaPrijava { get; set; } = new List<string>();
    }
}