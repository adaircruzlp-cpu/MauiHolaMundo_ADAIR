using Microsoft.Maui.Controls;

namespace MauiHolaMundo_ADAIR;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private async void OnVerFraseMotivadoraClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new MotivacionPage());
    }
}
