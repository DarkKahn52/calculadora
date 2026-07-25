/*Autor: Pablo Fecha: 25/07/2026*/
namespace CalculadoraUnimex.App;

public partial class App : Application
{
    private readonly AppSell _shell;

    public App(AppSell shell)
    {
        InitializeComponent();
        _shell = shell;
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(_shell);
    }
}
