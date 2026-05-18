using System.Collections.Generic;
using System.Linq;
using RadionicaApp.Models;

namespace RadionicaApp.Services
{
    public static class AdminServis
    {
        private const string Fajl = "administratori.json";

        public static List<Administrator> GetSvi() => JsonServis.UcitajSve<Administrator>(Fajl);

        public static Administrator GetByKorisnickoIme(string km) =>
            GetSvi().FirstOrDefault(a => a.KorisnickoIme == km);
    }
}