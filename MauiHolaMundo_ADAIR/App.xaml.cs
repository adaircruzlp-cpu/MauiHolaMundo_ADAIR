using MauiHolaMundo_ADAIR;
using Microsoft.Maui.Controls;
using Microsoft.Maui;

namespace MauiHolaMundo_ADAIR;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(new NavigationPage(new MainPage()));
    }
}
