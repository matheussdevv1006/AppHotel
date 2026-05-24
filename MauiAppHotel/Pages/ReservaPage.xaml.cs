using MauiAppHotel.Models;

namespace MauiAppHotel.Pages;

public partial class ReservaPage : ContentPage
{
    public ReservaPage()
    {
        InitializeComponent();
    }

    private void OnStepperValueChanged(object? sender, ValueChangedEventArgs e)
    {
        int quantidade = (int)e.NewValue;
        labelQuantidade.Text = $"{quantidade} quarto(s)";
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

        if (datePickerSaida.Date <= datePickerEntrada.Date)
        {
            await DisplayAlertAsync("Atenção", "A data de saída deve ser posterior à data de entrada.", "OK");
            return;
        }

        DateTime entrada = datePickerEntrada.Date ?? DateTime.Today;
        DateTime saida = datePickerSaida.Date ?? DateTime.Today.AddDays(1);

        var reserva = new Reserva
        {
            NomeHospede = entryNome.Text,
            DataEntrada = entrada,
            DataSaida = saida,
            NumeroQuartos = (int)stepperQuartos.Value,
            TipoQuarto = pickerTipoQuarto.SelectedItem?.ToString() ?? string.Empty
        };

        var resumoPage = new ResumoPage();
        resumoPage.BindingContext = reserva;

        await Navigation.PushAsync(resumoPage);
    }

    private async void OnSobreClicked(object? sender, EventArgs e)
    {
        await Navigation.PushAsync(new SobrePage());
    }
}
