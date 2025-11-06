using System.ComponentModel;

namespace CarLuxGalera.Models
{
    public class Cliente : INotifyPropertyChanged
    {
        private int _id;
        private string _nome;
        private string _cpf;
        private string _telefone;
        private string _email;
        private string _endereco;

        public int Id
        {
            get { return _id; }
            set { _id = value; OnPropertyChanged(nameof(Id)); }
        }

        public string Nome
        {
            get { return _nome; }
            set { _nome = value; OnPropertyChanged(nameof(Nome)); }
        }

        public string CPF
        {
            get { return _cpf; }
            set { _cpf = value; OnPropertyChanged(nameof(CPF)); }
        }

        public string Telefone
        {
            get { return _telefone; }
            set { _telefone = value; OnPropertyChanged(nameof(Telefone)); }
        }

        public string Email
        {
            get { return _email; }
            set { _email = value; OnPropertyChanged(nameof(Email)); }
        }

        public string Endereco
        {
            get { return _endereco; }
            set { _endereco = value; OnPropertyChanged(nameof(Endereco)); }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}