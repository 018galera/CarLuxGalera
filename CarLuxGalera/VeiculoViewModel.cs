using System.Windows.Media.Imaging;
using CarLuxGalera.Models;

namespace CarLuxGalera
{
    public class VeiculoViewModel
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public string Ano { get; set; }
        public string Cor { get; set; }
        public string Cambio { get; set; }
        public string Combustivel { get; set; }
        public string Motor { get; set; }
        public string Km { get; set; }
        public string Opcionais { get; set; }
        public string PrecoVenda { get; set; }
        public string Status { get; set; }
        public string StatusColor { get; set; } // NOVA PROPRIEDADE ADICIONADA
        public BitmapImage ImagemPrincipal { get; set; }
        public string Placa { get; set; }
        public string Portas { get; set; }
        public Veiculo Veiculo { get; set; }
    }
}