namespace EkremLadikliCalculator; 
public partial class MainPage : ContentPage
{

    double ilkSayi = 0;
    string secilenOperator = "";

    public MainPage()
    {
        InitializeComponent();
    }


    private void Operator_Tiklandi(object? sender, EventArgs e)
    {
       
        if (!double.TryParse(GirisKutusu.Text, out ilkSayi))
        {
            SonucEtiketi.Text = "Hata: Geçerli bir ilk sayı girin.";
            return;
        }


        Button buton = (Button)sender;
        secilenOperator = buton.Text;
        GirisKutusu.Text = string.Empty; 
        SonucEtiketi.Text = $"İlk sayı: {ilkSayi} / İşlem: {secilenOperator}";
    }
    
    private void Esittir_Tiklandi(object? sender, EventArgs e)
    {
        if (!double.TryParse(GirisKutusu.Text, out double ikinciSayi))
        {
            SonucEtiketi.Text = "Hata: Geçerli bir ikinci sayı girin.";
            return;
        }
        
        if (string.IsNullOrEmpty(secilenOperator))
        {
            SonucEtiketi.Text = "Hata: Önce bir işlem seçmelisiniz.";
            return;
        }

        double sonuc = 0;
        
        switch (secilenOperator)
        {
            case "+":
                sonuc = ilkSayi + ikinciSayi;
                break;
            case "-":
                sonuc = ilkSayi - ikinciSayi;
                break;
            case "*":
                sonuc = ilkSayi * ikinciSayi;
                break;
            case "/":
                if (ikinciSayi == 0)
                {
                    SonucEtiketi.Text = "Hata: Sıfıra bölünemez!";
                    return;
                }
                sonuc = ilkSayi / ikinciSayi;
                break;
        }
        SonucEtiketi.Text = sonuc.ToString();
        GirisKutusu.Text = sonuc.ToString();
        secilenOperator = "";
    }
}

