public class BankaHesabi
{
  public string Sahip {get;}
   public string HesapNo {get;}

   public Decimal Bakiye {get;private set;}  

   private  readonly List<string> hareketler =new();

   

  public BankaHesabi(string sahip, string hesapNo, decimal acilisBakiyesi)
  {


  Sahip = sahip;
  HesapNo = hesapNo;
  Bakiye = acilisBakiyesi;
  hareketler.Add($"hesap acildi{acilisBakiyesi:N2}TL");


  }
       




    
 public bool ParaYatir(decimal Tutar)
{
    if (Tutar <= 0)
    {
       Console.WriteLine("Tutar sifirdan büyük olmali");
       return false; 


    }  

    Bakiye +=Tutar;

    hareketler.Add($"para yatirildi");

    return true;


}

public bool ParaCek(decimal Tutar)
{
   if (Tutar <= 0)
    {
        return false;                  
    }

    if (Tutar >= Bakiye)
    {
        
        Console.WriteLine($"Yetersiz Bakiye. Bakiyeniz: {Bakiye:N2} ");
        return false;
    }
    
    Bakiye-=Tutar;

    hareketler.Add($"para cekildi{Tutar:N2}");

    return true;

}
public bool HavaleYap(BankaHesabi alici, decimal Tutar)
{
    if (Tutar <= 0)
    {
        return false;                  
    }

    if (Tutar >= Bakiye)
    {
        
        Console.WriteLine($"Yetersiz Bakiye. Bakiyeniz: {Bakiye:N2} ");
        return false;
    }
    Bakiye-=Tutar;

    alici.ParaYatir(Tutar);
    hareketler.Add($"havale yapildi{alici.Sahip}kişisine {Tutar:N2}TL ");
    return true;
}

public void BilgiYazdir()
    {
        Console.WriteLine($"{HesapNo} | {Sahip} | Bakiye: {Bakiye:N2} TL");
    }

    public void HareketleriYazdir()
    {
        Console.WriteLine($"--- {Sahip} hesap hareketleri ---");
        foreach (var hareket in hareketler)
        {
            Console.WriteLine(hareket);
        }
    }
}

