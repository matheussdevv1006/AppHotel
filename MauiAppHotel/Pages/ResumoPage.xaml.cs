namespace MauiAppHotel.Pages;

public partial class ResumoPage : ContentPage
{
    public ResumoPage()
    {
        InitializeComponent();
    }

    private async void OnNovaReservaClicked(object? sender, EventArgs e)
    {
        await Navigation.PopToRootAsync();
    }
}
