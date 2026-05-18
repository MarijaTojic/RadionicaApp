using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using RadionicaApp.Models;

namespace RadionicaApp.Services
{
    public static class RadionicaServis
    {
        private const string Fajl = "radionice.json";

        public static List<Radionica> GetSve() => JsonServis.UcitajSve<Radionica>(Fajl);

        public static Radionica GetById(string id) =>
            GetSve().FirstOrDefault(r => r.Id == id);

        public static List<Radionica> GetByPredavac(string km) =>
            GetSve().Where(r => r.PredavacKorisnickoIme == km).ToList();

        public static int GetBrojSlobodnihMesta(string radionicaId)
        {
            var radionica = GetById(radionicaId);
            if (radionica == null) return 0;
            var aktivne = PrijavaServis.GetSve()
                .Count(p => p.RadionicaId == radionicaId && p.Status == "AKTIVNA");
            return radionica.MaksimalanBrojUcesnika - aktivne;
        }

        public static bool JePocela(Radionica r)
        {
            var datum = DateTime.ParseExact(r.DatumVremePocetka,
                "dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture);
            return datum <= DateTime.Now;
        }

        public static void Dodaj(Radionica r)
        {
            var lista = GetSve();
            r.Id = "r" + DateTime.Now.Ticks;
            lista.Add(r);
            JsonServis.SacuvajSve(Fajl, lista);
        }

        public static void Obrisi(string id)
        {
            PrijavaServis.OtkaziZaRadionicu(id);
            var lista = GetSve();
            lista.RemoveAll(r => r.Id == id);
            JsonServis.SacuvajSve(Fajl, lista);
        }

        public static void ObrisiZaPredavaca(string predavacKm)
        {
            var radionice = GetByPredavac(predavacKm);
            foreach (var r in radionice)
                PrijavaServis.OtkaziZaRadionicu(r.Id);
            var lista = GetSve();
            lista.RemoveAll(r => r.PredavacKorisnickoIme == predavacKm);
            JsonServis.SacuvajSve(Fajl, lista);
        }

        public static void Sacuvaj(List<Radionica> lista) =>
            JsonServis.SacuvajSve(Fajl, lista);
    }
}