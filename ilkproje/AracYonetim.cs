using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ilkproje
{
    public class AracYonetim
    {
        List<Arac> aracs = new List<Arac>();
        public void aracEkle()
        {
            Arac arac = new Arac();
            Console.Write("Araç marka Ekle: ");
            arac.Marka = Console.ReadLine();
            Console.Write("Araç Model Ekle: ");
            arac.Model = Console.ReadLine();
            Console.Write("Araç plaka Ekle: ");
            arac.Plaka = Console.ReadLine();
            aracs.Add(arac);
        }
        public void AracListele()
        {
            Console.WriteLine("Tüm araçlarınız: ");
            foreach (var araclar in aracs)
            {

                araclar.aracListele();

            }
        }
        public void aracGuncelle()
        {
            Console.Write("Araç plaka: ");
            string plaka= Console.ReadLine();
            var arac=aracs.FirstOrDefault(a=>a.Plaka==plaka);
            if (arac != null)
            {
                Console.Write("Marka:");
                arac.Marka = Console.ReadLine();
                Console.Write("Model:");
                arac.Model = Console.ReadLine();
                Console.Write("Plakalar: ");
                arac.Plaka = Console.ReadLine();
            }
            else
            {
                Console.WriteLine("boş geçilemez");
            }
            

        }

    }
}
