using System.Collections.Generic;
using System.Linq;
using RadionicaApp.Models;

namespace RadionicaApp.Services
{
    public static class PredavacServis
    {
        private const string Fajl = "predavaci.json";

        public static List<Predavac> GetSvi() => JsonServis.UcitajSve<Predavac>(Fajl);

        public static Predavac GetByKorisnickoIme(string km) =>
            GetSvi().FirstOrDefault(p => p.KorisnickoIme == km);

        public static bool PostojiKorisnickoIme(string km) =>
            GetSvi().Any(p => p.KorisnickoIme == km);

        public static bool PostojiJMBG(string jmbg) =>
            GetSvi().Any(p => p.JMBG == jmbg);

        public static bool PostojiEmail(string email, string izuzetakKm = null) =>
            GetSvi().Any(p => p.Email == email && p.KorisnickoIme != izuzetakKm);

        public static void Dodaj(Predavac p)
        {
            var lista = GetSvi();
            lista.Add(p);
            JsonServis.SacuvajSve(Fajl, lista);
        }

        public static void Sacuvaj(List<Predavac> lista) =>
            JsonServis.SacuvajSve(Fajl, lista);
    }
}