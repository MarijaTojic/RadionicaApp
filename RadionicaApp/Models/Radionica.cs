namespace RadionicaApp.Models
{
    public class Radionica
    {
        public string Id { get; set; }
        public string PredavacKorisnickoIme { get; set; }
        public string Naziv { get; set; }
        public string Opis { get; set; }
        public string Kategorija { get; set; }
        public string DatumVremePocetka { get; set; }
        public int Trajanje { get; set; }
        public string MestoOdrzavanja { get; set; }
        public int MaksimalanBrojUcesnika { get; set; }
        public string Status { get; set; }
    }
}