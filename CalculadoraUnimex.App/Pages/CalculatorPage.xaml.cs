/*Autor: Pablo Fecha: 25/07/2026*/
using System.Globalization;
using CalculadoraUnimex.App.Models;
using CalculadoraUnimex.App.Services;
using Microsoft.Maui.Controls.Shapes;

namespace CalculadoraUnimex.App.Pages;

[QueryProperty(nameof(UserEmail), "UserEmail")]
public partial class CalculatorPage : ContentPage
{
    private const int TotalMaterias = 5;

    private readonly ApiService _apiService;
    private readonly List<MateriaFila> _filas = [];
    private string _userEmail = string.Empty;
    private CancellationTokenSource? _guardadoCts;
    private bool _cargando;

    public CalculatorPage()
        : this(IPlatformApplication.Current!.Services.GetRequiredService<ApiService>())
    {
    }

    public CalculatorPage(ApiService apiService)
    {
        InitializeComponent();
        _apiService = apiService;
        ConstruirFilasMaterias();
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

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await CargarCalificacionesAsync();
    }

    private void ConstruirFilasMaterias()
    {
        for (int i = 1; i <= TotalMaterias; i++)
        {
            var materiaEntry = new Entry
            {
                Placeholder = $"Materia {i}",
                TextColor = Colors.White,
                PlaceholderColor = Color.FromArgb("#C7DAF5"),
                BackgroundColor = Color.FromArgb("#22FFFFFF"),
                HeightRequest = 50,
                Margin = new Thickness(0, 3)
            };

            var parcialEntry = new Entry
            {
                Placeholder = "Parcial (0-10)",
                Keyboard = Keyboard.Numeric,
                TextColor = Colors.White,
                PlaceholderColor = Color.FromArgb("#C7DAF5"),
                BackgroundColor = Color.FromArgb("#22FFFFFF"),
                HeightRequest = 50,
                Margin = new Thickness(0, 3)
            };

            var examenEntry = new Entry
            {
                Placeholder = "Examen (0-10)",
                Keyboard = Keyboard.Numeric,
                TextColor = Colors.White,
                PlaceholderColor = Color.FromArgb("#C7DAF5"),
                BackgroundColor = Color.FromArgb("#22FFFFFF"),
                HeightRequest = 50,
                Margin = new Thickness(0, 3)
            };

            var necesitaLabel = new Label
            {
                Text = "Necesitas en examen: -",
                TextColor = Color.FromArgb("#D9ECFF"),
                FontSize = 13
            };

            var finalLabel = new Label
            {
                Text = "Calificación final: -",
                TextColor = Color.FromArgb("#D9ECFF"),
                FontSize = 13
            };

            var resultadoLabel = new Label
            {
                Text = "Resultado: -",
                TextColor = Color.FromArgb("#69F0AE"),
                FontSize = 14,
                FontAttributes = FontAttributes.Bold
            };

            var entriesGrid = new Grid
            {
                ColumnDefinitions =
                {
                    new ColumnDefinition { Width = GridLength.Star },
                    new ColumnDefinition { Width = GridLength.Star }
                },
                ColumnSpacing = 10
            };

            entriesGrid.Children.Add(parcialEntry);
            entriesGrid.Children.Add(examenEntry);
            Grid.SetColumn(parcialEntry, 0);
            Grid.SetColumn(examenEntry, 1);

            var contenido = new VerticalStackLayout { Spacing = 8 };
            contenido.Children.Add(new Label
            {
                Text = $"Materia {i}",
                TextColor = Colors.White,
                FontAttributes = FontAttributes.Bold,
                FontSize = 15
            });
            contenido.Children.Add(materiaEntry);
            contenido.Children.Add(entriesGrid);
            contenido.Children.Add(necesitaLabel);
            contenido.Children.Add(finalLabel);
            contenido.Children.Add(resultadoLabel);

            var tarjeta = new Border
            {
                Padding = 16,
                BackgroundColor = Color.FromArgb("#55001435"),
                Stroke = Color.FromArgb("#4400E5FF"),
                StrokeThickness = 1,
                StrokeShape = new RoundRectangle { CornerRadius = 18 },
                Content = contenido
            };

            MateriasContainer.Children.Add(tarjeta);

            var fila = new MateriaFila(
                materiaEntry,
                parcialEntry,
                examenEntry,
                necesitaLabel,
                finalLabel,
                resultadoLabel);

            materiaEntry.TextChanged += (_, _) => OnCampoCambiado();
            parcialEntry.TextChanged += (_, _) => OnCampoCambiado();
            examenEntry.TextChanged += (_, _) => OnCampoCambiado();

            _filas.Add(fila);
        }

        NombreEntry.TextChanged += (_, _) => OnCampoCambiado();
        CarreraPicker.SelectedIndexChanged += (_, _) => OnCampoCambiado();
    }

    private void OnCampoCambiado()
    {
        if (_cargando)
        {
            return;
        }

        RecalcularVista();
        ProgramarGuardadoAutomatico();
    }

    private async void OnCalcularClicked(object sender, EventArgs e)
    {
        (bool valido, bool sinDatos) = RecalcularVista();

        if (!valido)
        {
            await DisplayAlert("Aviso", "Las calificaciones deben estar entre 0 y 10", "Aceptar");
            return;
        }

        if (sinDatos)
        {
            await DisplayAlert("Aviso", "Ingresa al menos una materia con parcial y examen", "Aceptar");
        }

        await GuardarCalificacionesAsync(mostrarMensaje: true);
    }

    private async void OnLimpiarClicked(object sender, EventArgs e)
    {
        bool confirmar = await DisplayAlert(
            "Confirmar",
            "¿Quieres borrar las materias y calificaciones guardadas de este estudiante?",
            "Sí",
            "No");

        if (!confirmar)
        {
            return;
        }

        _cargando = true;

        NombreEntry.Text = string.Empty;
        CarreraPicker.SelectedIndex = -1;

        foreach (MateriaFila fila in _filas)
        {
            fila.MateriaEntry.Text = string.Empty;
            fila.ParcialEntry.Text = string.Empty;
            fila.ExamenEntry.Text = string.Empty;
            fila.NecesitaLabel.Text = "Necesitas en examen: -";
            fila.FinalLabel.Text = "Calificación final: -";
            fila.ResultadoLabel.Text = "Resultado: -";
        }

        PromedioLabel.Text = "-";
        ResultadoGeneralLabel.Text = "-";
        RecomendacionLabel.Text = "Ingresa tus calificaciones para obtener una recomendación.";

        _cargando = false;

        await GuardarCalificacionesAsync(mostrarMensaje: true);
    }

    private async void OnBackToCarClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }

    private async void OnLogoutClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//login");
    }

    /// <summary>
    /// Recalcula la vista. Devuelve (valido, sinDatos):
    /// valido=false cuando alguna calificación está fuera de rango (0-10).
    /// sinDatos=true cuando no hay ninguna materia con parcial y examen capturados.
    /// </summary>
    private (bool Valido, bool SinDatos) RecalcularVista()
    {
        decimal suma = 0;
        int contador = 0;

        foreach (MateriaFila fila in _filas)
        {
            bool parcialOk = TryParseDecimal(fila.ParcialEntry.Text, out decimal parcial);
            bool examenOk = TryParseDecimal(fila.ExamenEntry.Text, out decimal examen);

            fila.NecesitaLabel.Text = "Necesitas en examen: -";
            fila.FinalLabel.Text = "Calificación final: -";
            fila.ResultadoLabel.Text = "Resultado: -";

            if ((parcialOk && (parcial < 0 || parcial > 10)) ||
                (examenOk && (examen < 0 || examen > 10)))
            {
                return (false, false);
            }

            if (parcialOk)
            {
                decimal puntosParcial = parcial * 0.4m;
                decimal examenNecesario = (6 - puntosParcial) / 0.6m;

                if (examenNecesario < 0) examenNecesario = 0;
                if (examenNecesario > 10) examenNecesario = 10;

                fila.NecesitaLabel.Text = $"Necesitas en examen: {examenNecesario.ToString("0.0", CultureInfo.InvariantCulture)}";
            }

            if (parcialOk && examenOk)
            {
                decimal final = Math.Round((parcial * 0.4m) + (examen * 0.6m), 1, MidpointRounding.AwayFromZero);

                fila.FinalLabel.Text = $"Calificación final: {final.ToString("0.0", CultureInfo.InvariantCulture)}";
                fila.ResultadoLabel.Text = $"Resultado: {MensajePorCalificacion(final)}";

                suma += final;
                contador++;
            }
        }

        if (contador > 0)
        {
            decimal promedio = Math.Round(suma / contador, 1, MidpointRounding.AwayFromZero);

            PromedioLabel.Text = promedio.ToString("0.0", CultureInfo.InvariantCulture);
            ResultadoGeneralLabel.Text = promedio >= 6 ? "Aprobado" : "Reprobado";
            RecomendacionLabel.Text = MensajeGeneral(promedio);

            return (true, false);
        }

        PromedioLabel.Text = "-";
        ResultadoGeneralLabel.Text = "-";
        RecomendacionLabel.Text = "Ingresa tus calificaciones para obtener una recomendación.";

        return (true, true);
    }

    private static bool TryParseDecimal(string? texto, out decimal valor)
        => decimal.TryParse(texto, NumberStyles.Any, CultureInfo.InvariantCulture, out valor);

    private static string MensajePorCalificacion(decimal calificacion)
    {
        if (calificacion >= 9) return "Excelente, muy buen desempeño.";
        if (calificacion >= 8) return "Muy bien, vas por buen camino.";
        if (calificacion >= 7) return "Bien, pero todavía puedes mejorar.";
        if (calificacion >= 6) return "Pasaste, pero debes estudiar más.";
        if (calificacion >= 5) return "Debiste estudiar más y sacar mejores parciales.";
        if (calificacion >= 4) return "Necesitas esforzarte mucho más.";
        return "Riesgo alto, necesitas apoyo y estudiar bastante.";
    }

    private static string MensajeGeneral(decimal promedio)
    {
        if (promedio >= 9) return "Excelente trabajo, tus calificaciones muestran mucho esfuerzo.";
        if (promedio >= 8) return "Muy buen resultado, sigue estudiando para mantenerlo.";
        if (promedio >= 7) return "Buen resultado, pero puedes subir más tu promedio.";
        if (promedio >= 6) return "Aprobaste, pero necesitas reforzar tus materias.";
        if (promedio >= 5) return "Debiste estudiar más y sacar mejores calificaciones en los parciales.";
        return "Necesitas mejorar tus hábitos de estudio y prepararte mejor para los exámenes.";
    }

    private void ProgramarGuardadoAutomatico()
    {
        _guardadoCts?.Cancel();
        _guardadoCts = new CancellationTokenSource();
        CancellationToken token = _guardadoCts.Token;

        _ = GuardadoDiferidoAsync(token);
    }

    private async Task GuardadoDiferidoAsync(CancellationToken token)
    {
        try
        {
            await Task.Delay(800, token);
        }
        catch (TaskCanceledException)
        {
            return;
        }

        if (token.IsCancellationRequested)
        {
            return;
        }

        await GuardarCalificacionesAsync(mostrarMensaje: false);
    }

    private async Task CargarCalificacionesAsync()
    {
        if (string.IsNullOrWhiteSpace(_userEmail))
        {
            return;
        }

        _cargando = true;
        Loading.IsRunning = true;
        Loading.IsVisible = true;

        try
        {
            List<CalificacionDto> datos = await _apiService.GetCalificacionesAsync(_userEmail);

            if (datos.Count > 0)
            {
                NombreEntry.Text = datos[0].NombreAlumno ?? string.Empty;

                if (!string.IsNullOrWhiteSpace(datos[0].Carrera))
                {
                    CarreraPicker.SelectedItem = datos[0].Carrera;
                }

                for (int i = 0; i < datos.Count && i < _filas.Count; i++)
                {
                    _filas[i].MateriaEntry.Text = datos[i].Materia ?? string.Empty;
                    _filas[i].ParcialEntry.Text = datos[i].PromedioParciales?.ToString("0.0", CultureInfo.InvariantCulture) ?? string.Empty;
                    _filas[i].ExamenEntry.Text = datos[i].CalificacionExamen?.ToString("0.0", CultureInfo.InvariantCulture) ?? string.Empty;
                }
            }
        }
        catch (Exception ex)
        {
            MostrarEstadoGuardado("No se pudieron cargar tus calificaciones guardadas. " + ex.Message);
        }
        finally
        {
            Loading.IsRunning = false;
            Loading.IsVisible = false;
            _cargando = false;
            RecalcularVista();
        }
    }

    private async Task GuardarCalificacionesAsync(bool mostrarMensaje)
    {
        if (string.IsNullOrWhiteSpace(_userEmail))
        {
            return;
        }

        var calificaciones = new List<CalificacionDto>();
        string nombreAlumno = NombreEntry.Text?.Trim() ?? string.Empty;
        string carrera = CarreraPicker.SelectedItem as string ?? string.Empty;

        foreach (MateriaFila fila in _filas)
        {
            string materia = fila.MateriaEntry.Text?.Trim() ?? string.Empty;
            string parcialTexto = fila.ParcialEntry.Text ?? string.Empty;
            string examenTexto = fila.ExamenEntry.Text ?? string.Empty;

            if (string.IsNullOrWhiteSpace(materia) &&
                string.IsNullOrWhiteSpace(parcialTexto) &&
                string.IsNullOrWhiteSpace(examenTexto))
            {
                continue;
            }

            bool parcialOk = TryParseDecimal(parcialTexto, out decimal parcial);
            bool examenOk = TryParseDecimal(examenTexto, out decimal examen);

            calificaciones.Add(new CalificacionDto
            {
                NombreAlumno = nombreAlumno,
                Carrera = carrera,
                Materia = materia,
                PromedioParciales = parcialOk ? parcial : null,
                NecesitaExamen = ExtraerNumero(fila.NecesitaLabel.Text),
                CalificacionExamen = examenOk ? examen : null,
                CalificacionFinal = ExtraerNumero(fila.FinalLabel.Text),
                Mensaje = fila.ResultadoLabel.Text == "Resultado: -"
                    ? string.Empty
                    : fila.ResultadoLabel.Text.Replace("Resultado: ", string.Empty)
            });
        }

        try
        {
            (bool success, string message) = await _apiService.GuardarCalificacionesAsync(
                new GuardarCalificacionesRequest { Correo = _userEmail, Calificaciones = calificaciones });

            if (mostrarMensaje)
            {
                await DisplayAlert(success ? "Guardado" : "Aviso", message, "Aceptar");
            }
            else
            {
                MostrarEstadoGuardado(success ? "Guardado en el servidor" : message);
            }
        }
        catch (Exception ex)
        {
            string error = "No se pudo conectar con el servidor. " + ex.Message;

            if (mostrarMensaje)
            {
                await DisplayAlert("Aviso", error, "Aceptar");
            }
            else
            {
                MostrarEstadoGuardado(error);
            }
        }
    }

    private static decimal? ExtraerNumero(string? texto)
    {
        if (string.IsNullOrWhiteSpace(texto))
        {
            return null;
        }

        int idx = texto.IndexOf(':');
        string valor = idx >= 0 ? texto[(idx + 1)..].Trim() : texto.Trim();

        return TryParseDecimal(valor, out decimal numero) ? numero : null;
    }

    private void MostrarEstadoGuardado(string texto)
    {
        MessageLabel.Text = texto;
        MessageLabel.IsVisible = true;
    }

    private sealed class MateriaFila(
        Entry materiaEntry,
        Entry parcialEntry,
        Entry examenEntry,
        Label necesitaLabel,
        Label finalLabel,
        Label resultadoLabel)
    {
        public Entry MateriaEntry { get; } = materiaEntry;
        public Entry ParcialEntry { get; } = parcialEntry;
        public Entry ExamenEntry { get; } = examenEntry;
        public Label NecesitaLabel { get; } = necesitaLabel;
        public Label FinalLabel { get; } = finalLabel;
        public Label ResultadoLabel { get; } = resultadoLabel;
    }
}
