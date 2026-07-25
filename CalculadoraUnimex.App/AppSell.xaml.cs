/*Autor: Pablo Fecha: 25/07/2026*/
using CalculadoraUnimex.App.Pages;

namespace CalculadoraUnimex.App;

public partial class AppSell : Shell
{
    public AppSell()
    {
        InitializeComponent();
        Routing.RegisterRoute(nameof(RegisterPage), typeof(RegisterPage));
        Routing.RegisterRoute(nameof(CarPage), typeof(CarPage));
        Routing.RegisterRoute(nameof(CalculatorPage), typeof(CalculatorPage));
    }
}
