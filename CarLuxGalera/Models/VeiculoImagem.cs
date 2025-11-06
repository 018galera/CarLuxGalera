using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace CarLuxGalera.Models
{
    public class VeiculoImagem : INotifyPropertyChanged
    {
        private int _id;
        private string _nomeArquivo;
        private byte[] _dadosImagem;
        private int _veiculoId;
        private Veiculo _veiculo;

        public int Id
        {
            get => _id;
            set
            {
                if (_id != value)
                {
                    _id = value;
                    OnPropertyChanged();
                }
            }
        }

        public string NomeArquivo
        {
            get => _nomeArquivo;
            set
            {
                if (_nomeArquivo != value)
                {
                    _nomeArquivo = value;
                    OnPropertyChanged();
                }
            }
        }

        public byte[] DadosImagem
        {
            get => _dadosImagem;
            set
            {
                if (_dadosImagem != value)
                {
                    _dadosImagem = value;
                    OnPropertyChanged();
                }
            }
        }

        public int VeiculoId
        {
            get => _veiculoId;
            set
            {
                if (_veiculoId != value)
                {
                    _veiculoId = value;
                    OnPropertyChanged();
                }
            }
        }

        public virtual Veiculo Veiculo
        {
            get => _veiculo;
            set
            {
                if (_veiculo != value)
                {
                    _veiculo = value;
                    OnPropertyChanged();
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}