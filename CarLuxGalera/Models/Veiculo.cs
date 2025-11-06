using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace CarLuxGalera.Models
{
    public class Veiculo : INotifyPropertyChanged
    {
        private int _id;
        private string _marca;
        private string _modelo;
        private int _ano;
        private string _cor;
        private string _placa;
        private string _chassi;
        private int? _portas;
        private string _motor;
        private string _cambio;
        private string _combustivel;
        private decimal? _km;
        private decimal _precoVenda;
        private decimal? _precoCusto;
        private string _status;
        private string _opcionais;
        private string _observacoes;

        public int Id
        {
            get => _id;
            set
            {
                if (_id != value)
                {
                    _id = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(Titulo));
                }
            }
        }

        public string Marca
        {
            get => _marca;
            set
            {
                if (_marca != value)
                {
                    _marca = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(Titulo));
                }
            }
        }

        public string Modelo
        {
            get => _modelo;
            set
            {
                if (_modelo != value)
                {
                    _modelo = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(Titulo));
                }
            }
        }

        public int Ano
        {
            get => _ano;
            set
            {
                if (_ano != value)
                {
                    _ano = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(Titulo));
                }
            }
        }

        public string Cor
        {
            get => _cor;
            set
            {
                if (_cor != value)
                {
                    _cor = value;
                    OnPropertyChanged();
                }
            }
        }

        public string Placa
        {
            get => _placa;
            set
            {
                if (_placa != value)
                {
                    _placa = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(Titulo));
                }
            }
        }

        public string Chassi
        {
            get => _chassi;
            set
            {
                if (_chassi != value)
                {
                    _chassi = value;
                    OnPropertyChanged();
                }
            }
        }

        public int? Portas
        {
            get => _portas;
            set
            {
                if (_portas != value)
                {
                    _portas = value;
                    OnPropertyChanged();
                }
            }
        }

        public string Motor
        {
            get => _motor;
            set
            {
                if (_motor != value)
                {
                    _motor = value;
                    OnPropertyChanged();
                }
            }
        }

        public string Cambio
        {
            get => _cambio;
            set
            {
                if (_cambio != value)
                {
                    _cambio = value;
                    OnPropertyChanged();
                }
            }
        }

        public string Combustivel
        {
            get => _combustivel;
            set
            {
                if (_combustivel != value)
                {
                    _combustivel = value;
                    OnPropertyChanged();
                }
            }
        }

        public decimal? Km
        {
            get => _km;
            set
            {
                if (_km != value)
                {
                    _km = value;
                    OnPropertyChanged();
                }
            }
        }

        public decimal PrecoVenda
        {
            get => _precoVenda;
            set
            {
                if (_precoVenda != value)
                {
                    _precoVenda = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(Titulo));
                }
            }
        }

        public decimal? PrecoCusto
        {
            get => _precoCusto;
            set
            {
                if (_precoCusto != value)
                {
                    _precoCusto = value;
                    OnPropertyChanged();
                }
            }
        }

        public string Status
        {
            get => _status;
            set
            {
                if (_status != value)
                {
                    _status = value;
                    OnPropertyChanged();
                }
            }
        }

        public string Opcionais
        {
            get => _opcionais;
            set
            {
                if (_opcionais != value)
                {
                    _opcionais = value;
                    OnPropertyChanged();
                }
            }
        }

        public string Observacoes
        {
            get => _observacoes;
            set
            {
                if (_observacoes != value)
                {
                    _observacoes = value;
                    OnPropertyChanged();
                }
            }
        }

        public virtual ICollection<VeiculoImagem> Imagens { get; set; }

        public string Titulo => $"{Marca} {Modelo} {Ano} - {Placa} - R$ {PrecoVenda:N2}";

        public Veiculo()
        {
            Imagens = new List<VeiculoImagem>();
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}