using System.Collections.Generic;
using System.Linq;
using RadionicaApp.Models;

namespace RadionicaApp.Services
{
    public static class UcesnikServis
    {
        private const string Fajl = "uczesnici.json";

        public static List<Ucesnik> GetSvi() => JsonServis.UcitajSve<Ucesnik>(Fajl);

        public static Ucesnik GetByKorisnickoIme(string km) =>
            GetSvi().FirstOrDefault(u => u.KorisnickoIme == km);

        public static bool PostojiKorisnickoIme(string km) =>
            GetSvi().Any(u => u.KorisnickoIme == km);

        public static bool PostojiJMBG(string jmbg) =>
            GetSvi().Any(u => u.JMBG == jmbg);

        public static bool PostojiEmail(string email) =>
            GetSvi().Any(u => u.Email == email);

        public static void Dodaj(Ucesnik u)
        {
            var lista = GetSvi();
            lista.Add(u);
            JsonServis.SacuvajSve(Fajl, lista);
        }

        public static void Sacuvaj(List<Ucesnik> lista) =>
            JsonServis.SacuvajSve(Fajl, lista);
    }
}