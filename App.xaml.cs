using DisneyContactHart.Pages;

namespace DisneyContactHart;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(new NavigationPage(new ContactsPage()));
    }
}