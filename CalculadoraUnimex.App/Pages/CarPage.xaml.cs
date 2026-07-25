/*Autor: Pablo Fecha: 25/07/2026*/
using CalculadoraUnimex.App.Models;
using CalculadoraUnimex.App.Services;

namespace CalculadoraUnimex.App.Pages;

[QueryProperty(nameof(UserEmail), "UserEmail")]
public partial class CarPage : ContentPage
{
    private readonly ApiService _apiService;
    private string _userEmail = string.Empty;

    public CarPage()
        : this(IPlatformApplication.Current!.Services.GetRequiredService<ApiService>())
    {
    }

    public CarPage(ApiService apiService)
    {
        InitializeComponent();
        _apiService = apiService;
    }

    public string UserEmail
    {
        get => _userEmail;
        set
        {
            _userEmail = value ?? string.Empty;
            UserLabel.Text = string.IsNullOrWhiteSpace(_userEmail)
                ? "Sesión iniciada"
                : _userEmail;
        }
    }

    private async void OnChangeCarClicked(object sender, EventArgs e)
    {
        await LoadRandomCarAsync();
    }

    private async Task LoadRandomCarAsync()
    {
        SetBusy(true);
        MessageLabel.IsVisible = false;
        PhotographerLabel.IsVisible = false;
        DescriptionLabel.IsVisible = false;

        try
        {
            CarResponse result = await _apiService.GetRandomCarAsync();

            if (!result.Success || string.IsNullOrWhiteSpace(result.ImageUrl))
            {
                ShowMessage(string.IsNullOrWhiteSpace(result.Message)
                    ? "No se pudo obtener la imagen del coche."
                    : result.Message);
                return;
            }

            CarImage.Source = ImageSource.FromUri(new Uri(result.ImageUrl));

            if (!string.IsNullOrWhiteSpace(result.Photographer))
            {
                PhotographerLabel.Text = $"Fotografía: {result.Photographer} · Pexels";
                PhotographerLabel.IsVisible = true;
            }

            if (!string.IsNullOrWhiteSpace(result.Description))
            {
                DescriptionLabel.Text = result.Description;
                DescriptionLabel.IsVisible = true;
            }
        }
        catch (HttpRequestException ex)
        {
            ShowMessage("No se pudo conectar con el servidor. " + ex.Message);
        }
        catch (TaskCanceledException)
        {
            ShowMessage("El servidor tardó demasiado en responder.");
        }
        catch (Exception ex)
        {
            ShowMessage("Ocurrió un error al cargar el coche. " + ex.Message);
        }
        finally
        {
            SetBusy(false);
        }
    }

    private async void OnLogoutClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//login");
    }

    private async void OnContinueToCalculatorClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(
            nameof(CalculatorPage),
            new Dictionary<string, object> { ["UserEmail"] = _userEmail });
    }

    private void SetBusy(bool busy)
    {
        Loading.IsRunning = busy;
        Loading.IsVisible = busy;
        ChangeButton.IsEnabled = !busy;
    }

    private void ShowMessage(string message)
    {
        CarImage.Source = null;
        MessageLabel.Text = message;
        MessageLabel.IsVisible = true;
    }
}
