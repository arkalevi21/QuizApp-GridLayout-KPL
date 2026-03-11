namespace TugasJurnalModul3;

public partial class MainPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    // Logika untuk menangani klik tombol jawaban
    private void OnAnswerClicked(object sender, EventArgs e)
    {
        var button = (Button)sender;
        
        // Cek apakah tombol yang diklik adalah jawaban A
        if (button.Text == "A") 
        {
            // Menampilkan pesan jika benar
            ResultLabel.Text = "Jawaban benar"; 
            ResultLabel.TextColor = Colors.Green;
        }
        else 
        {
            // Menampilkan pesan jika salah
            ResultLabel.Text = "Jawaban salah"; 
            ResultLabel.TextColor = Colors.Red;
        }
    }
}