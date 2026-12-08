using System;
using System.Collections.Generic;

abstract class Cihaz
{
    public string kimlik;
    public string ad;
    public bool acikMi;

    public Cihaz(string Kimlik, string Ad)
    {
        kimlik = Kimlik;
        ad = Ad;
        acikMi = false;
    }

    public void Ac()
    {
        if (acikMi == false)
        {
            acikMi = true;
        }
        else
        {
            Console.WriteLine($"{ad} zaten açık.");
        }
    }

    public void Kapat()
    {
        if (acikMi == true)
        {
            acikMi = false;
        }
        else
        {
            Console.WriteLine($"{ad} zaten kapalı.");
        }
    }

    public abstract void BilgileriGoster();
    
}

interface IAyarlanabilir
{
    void Ayarla(int value);
}

interface IBildirimServisi
{
    void BildirimGonder();
}

class Lamba : Cihaz, IAyarlanabilir
{
    public int parlaklik {get; set;} ;
    public Lamba(string Kimlik, string Ad) : base(Kimlik, Ad) { parlaklik = 50;  }
    public void Ayarla(int value)
    {
        if (value < 1 || value > 100)
        {
            Console.WriteLine("Parlaklik değeri 1 ile 100 arasında olmalıdır.");
        }
        else
        {
            parlaklik = value;
            Console.WriteLine($"{ad} parlaklığı {parlaklik}% olarak ayarlandı.");
        }

    }

    public void BilgileriGoster()
    {
        Console.WriteLine($"Cihaz Kimliği: {kimlik}");
        Console.WriteLine($"Cihaz Adı: {ad}");
        Console.WriteLine($"Cihaz Durumu: {(acikMi ? "Açık" : "Kapalı")}");
        Console.WriteLine($"Parlaklık: {parlaklik}%");
    }
}

class Klima : Cihaz, IAyarlanabilir
{
    public double hedefSicaklik {get; set; };
    public Klima(string Kimlik, string Ad) : base(Kimlik, Ad) { hedefSicaklik = 24 }
    public void Ayarla(int value)
    {
        if (value < 16 || value > 30)
        {
            Console.WriteLine("Sıcaklık değeri 16 ile 30 arasında olmalıdır.");
        }
        else
        {
            hedefSicaklik = value;
            Console.WriteLine($"{ad} hedef sıcaklığı {hedefSicaklik}C olarak ayarlandı.");
        }

    }

    public void BilgileriGoster()
    {
        Console.WriteLine($"Cihaz Kimliği: {kimlik}");
        Console.WriteLine($"Cihaz Adı: {ad}");
        Console.WriteLine($"Cihaz Durumu: {(acikMi ? "Açık" : "Kapalı")}");
        Console.WriteLine($"Hedef Sıcaklık: {hedefSicaklik}C");
    }
}

class GüvenlikSistemi : Cihaz
{
    public GüvenlikSistemi(string Kimlik, string Ad) : base(Kimlik, Ad) {}

    public void BilgileriGoster()
    {
        Console.WriteLine($"Cihaz Kimliği: {kimlik}");
        Console.WriteLine($"Cihaz Adı: {ad}");
        Console.WriteLine($"Cihaz Durumu: {(acikMi ? "Açık" : "Kapalı")}");
    }
}

class KonsolBildirimServisi
{
    public void EklemeBildirimi(string ad,string kimlik)
    {
        Console.WriteLine($"{ad}/{kimlik} eklendi.");
    }

    public void CihazBulundu(Cihaz c)
    {
        Console.WriteLine($"{c} bulundu.");
    }

    public void CihazAcildi(Cihaz c)
    {
        Console.WriteLine($"{c.ad} açıldı.");
    }

    public void CihazKapatildi(Cihaz c)
    {
        Console.WriteLine($"{c.ad} kapatıldı.");
    }

}

class CihazYoneticisi:IBildirimServisi
{
    public  void CihazEkle(List<Cihaz> cihazlar)
    {
        Console.Write("Cihaz Kimliği: ");
                    string kimlik = Console.ReadLine();
                    foreach (var cihaz in cihazlar)
                    {
                        if (cihaz.kimlik == kimlik)
                        {
                            Console.WriteLine("İki cihaz aynı kimliğe sahip olamaz.");
                            break;
                        }
                    }
                    Console.Write("Cihaz Adı: ");
                    string ad = Console.ReadLine();
                    Console.WriteLine("Cihaz Türü (0: Lamba, 1: Klima, 2: GuvenlikSistemi): ");
                    int turSecim = Convert.ToInt32(Console.ReadLine());
                    switch (turSecim)
                    {
                        case 0:
                            Cihaz lamba = new Lamba(kimlik, ad);
                            cihazlar.Add(lamba);
                            break;
                        case 1:
                            Cihaz klima = new Klima(kimlik, ad);
                            cihazlar.Add(klima);
                            break;
                        case 2:
                            Cihaz guvenlikSistemi = new GüvenlikSistemi(kimlik, ad);
                            cihazlar.Add(guvenlikSistemi);
                            break;
                        default:
                            Console.WriteLine("Geçersiz cihaz türü.");
                            continue;
                    }
        KonsolBildirimServisi.EklemeBildirimi(ad,kimlik);
    }

    public void CihazBulma(Cihaz cihaz, List<Cihaz> cihazlar)
    {
        foreach(var c in cihazlar)
        {
            if(cihaz.kimlik == c.kimlik )
            {
                KonsolBildirimServisi.CihazBulundu(cihaz);
            }
        }
    }

    public void CihazlariListele(List<Cihaz> cihazlar)
    {
        foreach(Cihaz c in cihazlar)
        {
            c.BilgileriGoster();
            Console.WriteLine("-----------------");
        }
    }

    public void CihaziAc(List<Cihaz> cihazlar)
    {
        Console.Write("Açmak istediğiniz cihazın kimliğini girin: ");
                    string acilacakKimlik = Console.ReadLine();
                    foreach (var cihaz in cihazlar)
                    {
                        if (cihaz.Kimlik == acilacakKimlik)
                        {
                            cihaz.Ac();
                            KonsolBildirimServisi.CihazAcildi(cihaz);
                            break;
                        }
                    }
    }

    public void CihaziKapa(List<Cihaz> cihazlar)
    {
        Console.Write("Kapatmak istediğiniz cihazın kimliğini girin: ");
                    string kapatilacakKimlik = Console.ReadLine();
                    foreach (var cihaz in cihazlar)
                    {
                        if (cihaz.Kimlik == kapatilacakKimlik)
                        {
                            cihaz.Kapat();
                            KonsolBildirimServisi.CihazKapatildi(cihaz);
                            break;
                        }
                    }
    }

    public void CihazAyarlama(List<Cihaz> cihazlar)
    {
        Console.WriteLine("Ayarlanacak cihazın kimliğini girin: ");
                    string ayarlanacakKimlik = Console.ReadLine();
                    foreach (var cihaz in cihazlar)
                    {
                        if (cihaz.Kimlik == ayarlanacakKimlik)
                        {
                            if (cihaz is IAyarlanabilir ayarlanabilirCihaz)
                            {
                                if (cihaz == acikMi)
                                {
                                    Console.WriteLine("Yeni değeri girin: ");
                                    int yeniDeger = Convert.ToInt32(Console.ReadLine());
                                    ayarlanabilirCihaz.Ayarla(yeniDeger);
                                }
                                else
                                {
                                    Console.WriteLine("Cihaz kapalı. Önce cihazı açın.");
                                }
                            }
                            else
                            {
                                Console.WriteLine("Bu cihaz ayarlanabilir değil.");
                            }
                            break;
                        }
                    }
    }


}


class Program
{
    static void Main()
    {
        List<Cihaz> cihazlar = new List<Cihaz>();
        CihazYoneticisi yonetici;

        while (true)
        {
            Console.WriteLine("1. Cihaz Ekle");
            Console.WriteLine("2. Cihaz Aç");
            Console.WriteLine("3. Cihaz Kapat");
            Console.WriteLine("4. Cihazları Listele");
            Console.WriteLine("5. Cihazı ayarla");
            Console.WriteLine("6. Çıkış");
            Console.Write("Seçiminizi yapın: ");
            int secim = Console.ReadLine();

            switch (secim)
            {
                case 1:
                    yonetici.CihazEkle(cihazlar);
                    break;
                case 2:
                    yonetici.CihaziAc(cihazlar);
                    break;
                case 3:
                    yonetici.CihaziKapa(cihazlar);
                    break;
                case 4:
                    yonetici.CihazlariListele(cihazlar);
                    break;

                case 5:
                    yonetici.CihazAyarlama(cihazlar);
                    break;

                case 6:
                    return;
            }
        }
    }
}
