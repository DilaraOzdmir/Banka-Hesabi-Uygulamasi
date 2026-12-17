using System.Globalization;

Console.OutputEncoding = System.Text.Encoding.UTF8;

var dilara = new BankaHesabi("Dilara Özdemir", "TR001", 1000);

var ramazan = new BankaHesabi("Ramazan Gülmez", "TR002",10000000);

while (true)
{
    Console.WriteLine("\n1) Bakiye  2) Para yatır  3) Para çek  4) Havale  5) Hareketler  q) Çıkış");
    Console.Write("Seçim: ");

    
    string secim = (Console.ReadLine() ?? "").Trim();


    if (secim == "q")
    {
        Console.WriteLine("iyi günler");
        break;
    }

    switch (secim)
    {
        case "1": 
        dilara.BilgiYazdir();
        break; 

        case "2":
        dilara.ParaYatir(TutarAl());
        break;

        case"3": 
        dilara.ParaCek(TutarAl());
        break;

        case "4":
            if (dilara.HavaleYap(ramazan, TutarAl()))
            
              Console.WriteLine($"havale yapildi{ramazan.Sahip} yeni bakiye {ramazan.Bakiye:N2}");  
               break;
        case "5":
        dilara.HareketleriYazdir();
        break;


       default:

       Console.WriteLine("gecersiz secim");
       break;
    }
}
// Geçerli bir tutar girilene kadar sorar
decimal TutarAl()
{
    while (true)
    {
        Console.Write("Tutar: ");
        string giris = (Console.ReadLine() ?? "").Trim().Replace(',', '.');

        if (decimal.TryParse(giris, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal tutar))
            return tutar;

        Console.WriteLine("Bu bir sayı değil, tekrar dene.");
    }
}



dilara.ParaYatir(500);
dilara.ParaCek(2000);



ramazan.ParaYatir(250);
ramazan.ParaCek(100);

ramazan.HavaleYap(dilara,500000);