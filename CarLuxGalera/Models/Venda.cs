using System;
using System.ComponentModel;

namespace CarLuxGalera.Models
{
    public class Venda : INotifyPropertyChanged
    {
        private int _id;
        private int _veiculoId;
        private int _clienteId;
        private DateTime _dataVenda;
        private decimal _valorVenda;
        private string _formaPagamento;
        private string _observacoes;

        public int Id
        {
            get { return _id; }
            set { _id = value; OnPropertyChanged(nameof(Id)); }
        }

        public int VeiculoId
        {
            get { return _veiculoId; }
            set { _veiculoId = value; OnPropertyChanged(nameof(VeiculoId)); }
        }

        public int ClienteId
        {
            get { return _clienteId; }
            set { _clienteId = value; OnPropertyChanged(nameof(ClienteId)); }
        }

        public DateTime DataVenda
        {
            get { return _dataVenda; }
            set { _dataVenda = value; OnPropertyChanged(nameof(DataVenda)); }
        }

        public decimal ValorVenda
        {
            get { return _valorVenda; }
            set { _valorVenda = value; OnPropertyChanged(nameof(ValorVenda)); }
        }

        public string FormaPagamento
        {
            get { return _formaPagamento; }
            set { _formaPagamento = value; OnPropertyChanged(nameof(FormaPagamento)); }
        }

        public string Observacoes
        {
            get { return _observacoes; }
            set { _observacoes = value; OnPropertyChanged(nameof(Observacoes)); }
        }

        // Propriedades de navegação
        public virtual Veiculo Veiculo { get; set; }
        public virtual Cliente Cliente { get; set; }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}