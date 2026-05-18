using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using RadionicaApp.Models;

namespace RadionicaApp.Services
{
    public static class PrijavaServis
    {
        private const string Fajl = "prijave.json";

        public static List<Prijava> GetSve() => JsonServis.UcitajSve<Prijava>(Fajl);

        public static List<Prijava> GetByUcesnik(string km) =>
            GetSve().Where(p => p.UcesnikKorisnickoIme == km).ToList();

        public static List<Prijava> GetAktivneByRadionica(string radionicaId) =>
            GetSve().Where(p => p.RadionicaId == radionicaId && p.Status == "AKTIVNA").ToList();

        public static bool VecPrijavljen(string ucesnikKm, string radionicaId) =>
            GetSve().Any(p => p.UcesnikKorisnickoIme == ucesnikKm
                           && p.RadionicaId == radionicaId
                           && p.Status == "AKTIVNA");

        public static void Dodaj(Prijava p)
        {
            var lista = GetSve();
            p.Id = "pr" + DateTime.Now.Ticks;
            p.DatumVremeKreiranja = DateTime.Now.ToString("dd/MM/yyyy HH:mm");
            p.Status = "AKTIVNA";
            lista.Add(p);
            JsonServis.SacuvajSve(Fajl, lista);
        }

        public static void Otkazi(string prijavaId)
        {
            var lista = GetSve();
            var prijava = lista.FirstOrDefault(p => p.Id == prijavaId);
            if (prijava != null)
                prijava.Status = "OTKAZANA";
            JsonServis.SacuvajSve(Fajl, lista);
        }

        public static void OtkaziZaRadionicu(string radionicaId)
        {
            var lista = GetSve();
            foreach (var p in lista.Where(p => p.RadionicaId == radionicaId && p.Status == "AKTIVNA"))
                p.Status = "OTKAZANA";
            JsonServis.SacuvajSve(Fajl, lista);
        }

        public static bool MozeOtkazati(string prijavaId)
        {
            var prijava = GetSve().FirstOrDefault(p => p.Id == prijavaId);
            if (prijava == null) return false;
            var radionica = RadionicaServis.GetById(prijava.RadionicaId);
            if (radionica == null) return false;
            var pocetak = DateTime.ParseExact(radionica.DatumVremePocetka,
                "dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture);
            return (pocetak - DateTime.Now).TotalHours >= 24;
        }

        public static void Sacuvaj(List<Prijava> lista) =>
            JsonServis.SacuvajSve(Fajl, lista);
    }
}