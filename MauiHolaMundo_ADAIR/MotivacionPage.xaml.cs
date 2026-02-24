using Microsoft.Maui.Controls;

namespace MauiHolaMundo_ADAIR;

public partial class MotivacionPage : ContentPage
{
    public MotivacionPage()
    {
        InitializeComponent();
    }

    private async void OnRegresarClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}
