using System;
using System.Windows;
using System.Windows.Controls;
using CarLuxGalera.Services;
using CarLuxGalera.Models;
using System.Linq;

namespace CarLuxGalera
{
    public partial class GerenciarClientesWindow : Window
    {
        private ClienteService _clienteService;

        public GerenciarClientesWindow()
        {
            InitializeComponent();
            _clienteService = new ClienteService();
            Loaded += GerenciarClientesWindow_Loaded;
        }

        private void GerenciarClientesWindow_Loaded(object sender, RoutedEventArgs e)
        {
            CarregarClientes();
        }

        private void CarregarClientes()
        {
            try
            {
                loadingIndicator.Visibility = Visibility.Visible;

                var clientes = _clienteService.ObterTodosClientes();
                itemsClientes.ItemsSource = clientes;

                txtContadorClientes.Text = $"{clientes.Count} clientes cadastrados";

                if (!clientes.Any())
                {
                    txtContadorClientes.Text = "Nenhum cliente cadastrado";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar clientes: {ex.Message}", "Erro",
                              MessageBoxButton.OK, MessageBoxImage.Error);
                txtContadorClientes.Text = "Erro ao carregar clientes";
            }
            finally
            {
                loadingIndicator.Visibility = Visibility.Collapsed;
            }
        }

        private void BtnNovoCliente_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new CadastroClienteWindow();
            if (dialog.ShowDialog() == true)
            {
                CarregarClientes();
            }
        }

        private void BtnEditarCliente_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is int clienteId)
            {
                var dialog = new CadastroClienteWindow(clienteId);
                if (dialog.ShowDialog() == true)
                {
                    CarregarClientes();
                }
            }
        }

        private void BtnExcluirCliente_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is int clienteId)
            {
                var cliente = _clienteService.ObterClientePorId(clienteId);
                if (cliente != null)
                {
                    var result = MessageBox.Show(
                        $"Tem certeza que deseja excluir o cliente?\n\n👤 {cliente.Nome}\n🔢 {cliente.CPF}\n📞 {cliente.Telefone}",
                        "Confirmar Exclusão",
                        MessageBoxButton.YesNo,
                        MessageBoxImage.Warning);

                    if (result == MessageBoxResult.Yes)
                    {
                        _clienteService.ExcluirCliente(clienteId);
                        CarregarClientes();
                        MessageBox.Show("✅ Cliente excluído com sucesso!", "Sucesso",
                                      MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
            }
        }

        private void BtnAtualizar_Click(object sender, RoutedEventArgs e)
        {
            CarregarClientes();
        }

        private void BtnVoltar_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = new MainWindow();
            mainWindow.Show();
            this.Close();
        }
    }
}