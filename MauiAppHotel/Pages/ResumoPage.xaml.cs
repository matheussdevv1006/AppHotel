using MauiAppHotel.Models;

namespace MauiAppHotel.Pages;

public partial class ResumoPage : ContentPage
{
    public ResumoPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        // Usa o BindingContext para chamar o método CalcularDiaria()
        if (BindingContext is Reserva reserva)
        {
            int diarias = reserva.CalcularNumeroDiarias();
            decimal total = reserva.CalcularDiaria();

            labelDiarias.Text = $"{diarias} diária(s)";
            labelValorTotal.Text = $"R$ {total:N2}";
        }
    }

    private async void OnNovaReservaClicked(object? sender, EventArgs e)
    {
        await Navigation.PopToRootAsync();
    }
}
