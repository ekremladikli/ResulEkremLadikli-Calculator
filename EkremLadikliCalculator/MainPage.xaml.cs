namespace EkremLadikliCalculator;

public partial class MainPage : ContentPage
{
  
    double ilkSayi = 0;
    double ikinciSayi = 0;
    string mevcutOperator = "";
    bool yeniSayiGiriliyor = true; 

    public MainPage()
    {
        InitializeComponent();
        Temizle(); 
    }

    
    private void RakamButonu_Clicked(object? sender, EventArgs e)
    {
       
        Button? buton = sender as Button; 

        
        string basilanRakam = buton?.Text ?? ""; 

        if (EkranLabel.Text == "0" || yeniSayiGiriliyor)
        {
            EkranLabel.Text = basilanRakam;
            yeniSayiGiriliyor = false;
        }
        else
        {
            if (EkranLabel.Text.Length < 10)
            {
                EkranLabel.Text += basilanRakam;
            }
        }
    }


    private void OperatorButonu_Clicked(object? sender, EventArgs e)
    {
        Button? buton = sender as Button; 

        ilkSayi = double.Parse(EkranLabel.Text);
        mevcutOperator = buton?.Text ?? ""; 
        yeniSayiGiriliyor = true;
    }
    private void EsittirButonu_Clicked(object? sender, EventArgs e)
    {
        ikinciSayi = double.Parse(EkranLabel.Text);

        double sonuc = 0;
        
        switch (mevcutOperator)
        {
            case "+":
                sonuc = ilkSayi + ikinciSayi;
                break;
            case "-":
                sonuc = ilkSayi - ikinciSayi;
                break;
            case "X":
                sonuc = ilkSayi * ikinciSayi;
                break;
            case "/":
                if (ikinciSayi == 0)
                {
                    EkranLabel.Text = "Hata";
                    yeniSayiGiriliyor = true;
                    return; 
                }
                sonuc = ilkSayi / ikinciSayi;
                break;
        }
        
        EkranLabel.Text = sonuc.ToString();
        ilkSayi = sonuc;
        yeniSayiGiriliyor = true;
    }

    private void TemizleButonu_Clicked(object? sender, EventArgs e)
    {
        Temizle(); 
    }

    private void TemizleEntryButonu_Clicked(object? sender, EventArgs e)
    {
        EkranLabel.Text = "0";
        yeniSayiGiriliyor = true;
    }

    private void Temizle()
    {
        ilkSayi = 0;
        ikinciSayi = 0;
        mevcutOperator = "";
        yeniSayiGiriliyor = true;
        EkranLabel.Text = "0";
    }
}
