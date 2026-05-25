namespace MauiAppHotel.Models
{
    public class Reserva
    {
        // Propriedades com get e set (conceito da Agenda 14)
        public string? NomeHospede { get; set; }
        public int NumeroQuartos { get; set; }
        public string? TipoQuarto { get; set; }

        private int _adultos;
        public int Adultos
        {
            get { return _adultos; }
            set
            {
                if (value >= 1)
                    _adultos = value;
                else
                    throw new ArgumentException("Deve haver pelo menos 1 adulto.");
            }
        }

        private int _criancas;
        public int Criancas
        {
            get { return _criancas; }
            set
            {
                if (value >= 0)
                    _criancas = value;
                else
                    throw new ArgumentException("Número de crianças não pode ser negativo.");
            }
        }

        private DateTime _dataEntrada;
        public DateTime DataEntrada
        {
            get { return _dataEntrada; }
            set
            {
                if (value >= DateTime.Today)
                    _dataEntrada = value;
                else
                    throw new ArgumentException("A data de entrada não pode ser no passado.");
            }
        }

        private DateTime _dataSaida;
        public DateTime DataSaida
        {
            get { return _dataSaida; }
            set
            {
                if (value > _dataEntrada)
                    _dataSaida = value;
                else
                    throw new ArgumentException("A data de saída deve ser posterior à entrada.");
            }
        }

        // Método que calcula o número de diárias
        public int CalcularNumeroDiarias()
        {
            return (_dataSaida - _dataEntrada).Days;
        }

        // Método que calcula o valor total da diária (conceito de método da Agenda 14)
        public decimal CalcularDiaria()
        {
            decimal valorBase = TipoQuarto switch
            {
                "Standard" => 150.00m,
                "Luxo" => 250.00m,
                "Super Luxo" => 400.00m,
                "Suite" => 600.00m,
                _ => 150.00m
            };

            decimal valorCriancas = _criancas * 50.00m;
            int diarias = CalcularNumeroDiarias();

            return (valorBase + valorCriancas) * NumeroQuartos * diarias;
        }
    }
}