using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ilkproje
{
    internal class Program
    {
        static void Main(string[] args)
        {
          AracYonetim aracYonetim = new AracYonetim();
            while (true) {
                Console.WriteLine("Araç menüsü: ");
                
                Console.WriteLine("1-Araç Ekle");
                Console.WriteLine("2-Araç  Listele");
                Console.WriteLine("3-Plaka Güncelle");
            
           
            int secim;
            Console.Write("Seçim yapınız: ");
            secim=int.Parse(Console.ReadLine());

            switch (secim)
            {
                case 1:
                        aracYonetim.aracEkle();
                   
                    break;
                    case 2:
                        aracYonetim.AracListele();
                        break;
                        case 3:
                        aracYonetim.aracGuncelle();
                        break;
                    default:
                        Console.WriteLine("Hatalı secim");
                        break;
                    

            }
            }

        }
       
    }
}
