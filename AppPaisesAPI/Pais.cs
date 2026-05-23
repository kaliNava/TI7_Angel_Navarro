using System.Collections.Generic;

namespace AppPaisesAPI
{
    public class Pais
    {
        public NombrePais name { get; set; }
        public List<string> capital { get; set; }
        public string region { get; set; }
        public string subregion { get; set; }
        public long population { get; set; }
        public double area { get; set; }
        public Dictionary<string, string> languages { get; set; }
        public Dictionary<string, Moneda> currencies { get; set; }
        public Banderas flags { get; set; }
    }
}