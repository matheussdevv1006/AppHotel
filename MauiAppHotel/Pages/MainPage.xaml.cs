using MauiAppHotel.Models;

namespace MauiAppHotel.Pages;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private void OnStepperAdultosChanged(object? sender, ValueChangedEventArgs e)
    {
        labelAdultos.Text = $"{(int)e.NewValue} adulto(s)";
    }

    private void OnStepperCriancasChanged(object? sender, ValueChangedEventArgs e)
    {
        labelCriancas.Text = $"{(int)e.NewValue} criança(s)";
    }

    private void OnStepperQuartosChanged(object? sender, ValueChangedEventArgs e)
    {
        labelQuantidade.Text = $"{(int)e.NewValue} quarto(s)";
    }

    private async void OnReservarClicked(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(entryNome.Text))
        {
            await DisplayAlertAsync("Atenção", "Por favor, informe o nome do hóspede.", "OK");
            return;
        }

        if (pickerTipoQuarto.SelectedIndex == -1)
        {
            await DisplayAlertAsync("Atenção", "Por favor, selecione o tipo de quarto.", "OK");
            return;
        }

        DateTime entrada = datePickerEntrada.Date ?? DateTime.Today;
        DateTime saida = datePickerSaida.Date ?? DateTime.Today.AddDays(1);

        if (saida <= entrada)
        {
            await DisplayAlertAsync("Atenção", "O check-out deve ser posterior ao check-in.", "OK");
            return;
        }

        // Instanciando o objeto Reserva (orientação a objetos - Agenda 14)
        var reserva = new Reserva();
        reserva.NomeHospede = entryNome.Text;
        reserva.Adultos = (int)stepperAdultos.Value;
        reserva.Criancas = (int)stepperCriancas.Value;
        reserva.TipoQuarto = pickerTipoQuarto.SelectedItem?.ToString() ?? string.Empty;
        reserva.NumeroQuartos = (int)stepperQuartos.Value;
        reserva.DataEntrada = entrada;
        reserva.DataSaida = saida;

        // Passa o objeto para ResumoPage via BindingContext
        var resumoPage = new ResumoPage();
        resumoPage.BindingContext = reserva;

        await Navigation.PushAsync(resumoPage);
    }

    private async void OnSobreClicked(object? sender, EventArgs e)
    {
        await Navigation.PushAsync(new SobrePage());
    }
}
