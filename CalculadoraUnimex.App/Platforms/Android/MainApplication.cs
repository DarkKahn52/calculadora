/*Autor: Pablo Fecha: 25/07/2026*/
using Android.App;
using Android.Runtime;

namespace CalculadoraUnimex.App;

[Application]
public class MainApplication : MauiApplication
{
    public MainApplication(nint handle, JniHandleOwnership ownership)
        : base(handle, ownership)
    {
    }

    protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();
}
