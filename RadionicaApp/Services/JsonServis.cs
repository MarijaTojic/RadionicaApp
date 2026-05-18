using System.Collections.Generic;
using System.IO;
using System.Web;
using Newtonsoft.Json;

namespace RadionicaApp.Services
{
    public static class JsonServis
    {
        private static string GetPath(string fileName)
        {
            return HttpContext.Current.Server.MapPath("~/App_Data/" + fileName);
        }

        public static List<T> UcitajSve<T>(string fileName)
        {
            string path = GetPath(fileName);
            if (!File.Exists(path)) return new List<T>();
            string json = File.ReadAllText(path);
            return JsonConvert.DeserializeObject<List<T>>(json) ?? new List<T>();
        }

        public static void SacuvajSve<T>(string fileName, List<T> lista)
        {
            string path = GetPath(fileName);
            string json = JsonConvert.SerializeObject(lista, Formatting.Indented);
            File.WriteAllText(path, json);
        }
    }
}