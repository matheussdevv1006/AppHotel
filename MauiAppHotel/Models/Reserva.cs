namespace MauiAppHotel.Models
{
    public class Reserva
    {
        public string? NomeHospede { get; set; }
        public DateTime DataEntrada { get; set; }
        public DateTime DataSaida { get; set; }
        public int NumeroQuartos { get; set; }
        public string? TipoQuarto { get; set; }
    }
}
