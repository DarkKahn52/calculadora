/*Autor: Pablo Fecha: 25/07/2026*/
using CalculadoraUnimex.App.Pages;
using CalculadoraUnimex.App.Services;

namespace CalculadoraUnimex.App;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder.UseMauiApp<App>();

        builder.Services.AddSingleton<AppSell>();
        builder.Services.AddSingleton<ApiService>();
        builder.Services.AddTransient<MainPage>();
        builder.Services.AddTransient<RegisterPage>();
        builder.Services.AddTransient<CarPage>();
        builder.Services.AddTransient<CalculatorPage>();
        return builder.Build();
    }
}
