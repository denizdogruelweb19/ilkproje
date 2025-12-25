using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ilkproje
{
    public class Arac
    {
        public string Marka { get; set; }
        public string Model { get; set; }
        public string Plaka { get; set; }
        public void aracListele()
        {
            Console.WriteLine($"Model:{Model}");
            Console.WriteLine($"Marka:{Marka}");
            Console.WriteLine($"plaka:{Plaka}");
        }
    }
}
