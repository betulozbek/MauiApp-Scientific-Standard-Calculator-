namespace MauiApp1;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        // Rotaları kaydetmek iyi bir pratiktir
        Routing.RegisterRoute(nameof(Pages.StandardCalculatorPage), typeof(Pages.StandardCalculatorPage));
        Routing.RegisterRoute(nameof(Pages.ScientificCalculatorPage), typeof(Pages.ScientificCalculatorPage));
    }
}