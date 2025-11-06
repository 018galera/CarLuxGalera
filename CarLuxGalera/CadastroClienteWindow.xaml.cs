using System.Windows;
using CarLuxGalera.Services;
using CarLuxGalera.Models;
using System.Linq;
using System;

namespace CarLuxGalera
{
    public partial class CadastroClienteWindow : Window
    {
        private ClienteService _clienteService;
        private Cliente _cliente;
        private bool _editando = false;

        public CadastroClienteWindow()
        {
            InitializeComponent();
            _clienteService = new ClienteService();
            Title = "Novo Cliente";

            // Focar no primeiro campo ao carregar
            Loaded += (s, e) => txtNome.Focus();
        }

        public CadastroClienteWindow(int clienteId) : this()
        {
            _editando = true;
            _cliente = _clienteService.ObterClientePorId(clienteId);
            if (_cliente != null)
            {
                txtTitulo.Text = "Editar Cliente";
                txtNome.Text = _cliente.Nome;
                txtCPF.Text = _cliente.CPF;
                txtTelefone.Text = _cliente.Telefone;
                txtEmail.Text = _cliente.Email;
                txtEndereco.Text = _cliente.Endereco;
            }
        }

        private void BtnSalvar_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidarFormulario())
                return;

            try
            {
                if (_cliente == null)
                {
                    _cliente = new Cliente();
                }

                _cliente.Nome = txtNome.Text.Trim();
                _cliente.CPF = txtCPF.Text.Trim();
                _cliente.Telefone = txtTelefone.Text.Trim();
                _cliente.Email = txtEmail.Text.Trim();
                _cliente.Endereco = txtEndereco.Text.Trim();

                _clienteService.SalvarCliente(_cliente);

                string mensagem = _editando ?
                    $"✅ CLIENTE ATUALIZADO COM SUCESSO!\n\n" +
                    $"👤 {_cliente.Nome}\n" +
                    $"🔢 {_cliente.CPF}\n" +
                    $"📞 {_cliente.Telefone}" :

                    $"✅ CLIENTE CADASTRADO COM SUCESSO!\n\n" +
                    $"👤 {_cliente.Nome}\n" +
                    $"🔢 {_cliente.CPF}\n" +
                    $"📞 {_cliente.Telefone}";

                MessageBox.Show(mensagem, _editando ? "ATUALIZAÇÃO CONCLUÍDA" : "CADASTRO CONCLUÍDO",
                              MessageBoxButton.OK, MessageBoxImage.Information);

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Erro ao salvar cliente: {ex.Message}", "ERRO",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private bool ValidarFormulario()
        {
            // Validação de campos obrigatórios
            if (string.IsNullOrWhiteSpace(txtNome.Text))
            {
                MostrarErro("Nome é obrigatório!");
                txtNome.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtCPF.Text))
            {
                MostrarErro("CPF é obrigatório!");
                txtCPF.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtTelefone.Text))
            {
                MostrarErro("Telefone é obrigatório!");
                txtTelefone.Focus();
                return false;
            }

            // Validação básica de CPF (apenas se tem 11 dígitos)
            string cpfLimpo = new string(txtCPF.Text.Where(char.IsDigit).ToArray());
            if (cpfLimpo.Length != 11)
            {
                MostrarErro("CPF deve conter 11 dígitos!");
                txtCPF.Focus();
                return false;
            }

            return true;
        }

        private void MostrarErro(string mensagem)
        {
            MessageBox.Show($"⚠️ {mensagem}", "Validação",
                          MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        private void BtnCancelar_Click(object sender, RoutedEventArgs e)
        {
            var resultado = MessageBox.Show("Tem certeza que deseja cancelar? Todas as alterações serão perdidas.",
                                          "Confirmar Cancelamento",
                                          MessageBoxButton.YesNo,
                                          MessageBoxImage.Question);

            if (resultado == MessageBoxResult.Yes)
            {
                DialogResult = false;
                Close();
            }
        }

        // Permite arrastar a janela
        protected override void OnMouseLeftButtonDown(System.Windows.Input.MouseButtonEventArgs e)
        {
            base.OnMouseLeftButtonDown(e);
            this.DragMove();
        }
    }
}