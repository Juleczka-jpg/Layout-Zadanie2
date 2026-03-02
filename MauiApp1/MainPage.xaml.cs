using System.Text.RegularExpressions;

namespace MauiApp4
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private async void OnRegisterButtonClicked(object sender, EventArgs e)
        {
            string name = NameEntry.Text?.Trim();
            string email = EmailEntry.Text?.Trim();
            string subject = TitleEntry.Text?.Trim();
            string message = ContentEditor.Text?.Trim();

            if (string.IsNullOrWhiteSpace(name) ||
           string.IsNullOrWhiteSpace(email) ||
           string.IsNullOrWhiteSpace(subject) ||
           string.IsNullOrWhiteSpace(message))
            {
                await DisplayAlert("Błąd", "Wszystkie pola są wymagane.", "OK");
                return;
            }

            await DisplayAlert("Sukces", "Twoja wiadomość została wysłana.", "OK");

            NameEntry.Text = string.Empty;
            EmailEntry.Text = string.Empty;
            TitleEntry.Text = string.Empty;
            ContentEditor.Text = string.Empty;
        }

    }
}
