using System.Windows;

namespace CarLuxGalera
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            // Fecha a tela atual e volta para o login
            LoginWindow loginWindow = new LoginWindow();
            loginWindow.Show();
            this.Close();
        }

        // BOTÃO VEÍCULOS DISPONÍVEIS - vai para a tela de LISTAGEM
        private void BtnVeiculosDisponiveis_Click(object sender, RoutedEventArgs e)
        {
            VeiculosDisponiveisWindow veiculosWindow = new VeiculosDisponiveisWindow();
            veiculosWindow.Show();
            this.Close();
        }

        // BOTÃO CADASTRAR VEÍCULO - vai para a tela de CADASTRO
        private void BtnCadastrarVeiculo_Click(object sender, RoutedEventArgs e)
        {
            CadastroVeiculoWindow cadastroWindow = new CadastroVeiculoWindow();
            cadastroWindow.Show();
            this.Close();
        }

        // BOTÃO GERENCIAR CLIENTES - vai para a tela de CLIENTES
        private void BtnGerenciarClientes_Click(object sender, RoutedEventArgs e)
        {
            GerenciarClientesWindow clientesWindow = new GerenciarClientesWindow();
            clientesWindow.Show();
            this.Close();
        }

        // BOTÃO REGISTRAR VENDA - abre a tela de VENDAS (modal)
        private void BtnRegistrarVenda_Click(object sender, RoutedEventArgs e)
        {
            RegistrarVendaWindow vendaWindow = new RegistrarVendaWindow();
            vendaWindow.Owner = this;
            vendaWindow.ShowDialog(); // Usar ShowDialog para modal
        }

        // BOTÃO RELATÓRIOS - vai para a tela de RELATÓRIOS
        private void BtnRelatorios_Click(object sender, RoutedEventArgs e)
        {
            RelatoriosWindow relatoriosWindow = new RelatoriosWindow();
            relatoriosWindow.Show();
            this.Close();
        }
    }
}