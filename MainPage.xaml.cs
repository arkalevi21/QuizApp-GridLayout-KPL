using System;
using Microsoft.Maui.Controls;

namespace TugasJurnalModul3
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private async void OnAnswerClicked(object sender, EventArgs e)
        {
            var button = (Button)sender;

            Color originalColor = Colors.Gray;

            button.BorderColor = Color.FromArgb("#4B0082"); 
            button.BorderWidth = 5;

            if (button.Text == "A") 
            {
                button.BackgroundColor = Colors.Green;
                ResultLabel.Text = "Jawaban benar";
                ResultLabel.TextColor = Colors.Green;
            }
            else 
            {
                button.BackgroundColor = Colors.Red;
                ResultLabel.Text = "Jawaban salah";
                ResultLabel.TextColor = Colors.Red;
            }

            this.IsEnabled = false; 
            await Task.Delay(1000);
            this.IsEnabled = true;

            button.BackgroundColor = originalColor;
            button.BorderColor = Colors.Transparent;
            ResultLabel.Text = "";
        }
    }
}