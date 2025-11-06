using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Linq;
using CarLuxGalera.Services;
using CarLuxGalera.Models;

namespace CarLuxGalera
{
    public partial class RegistrarVendaWindow : Window
    {
        private VendaService _vendaService;
        private VeiculoService _veiculoService;
        private ClienteService _clienteService;

        public RegistrarVendaWindow()
        {
            InitializeComponent();
            _vendaService = new VendaService();
            _veiculoService = new VeiculoService();
            _clienteService = new ClienteService();

            // Configura data atual
            txtDataVenda.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm");

            CarregarDados();
            ConfigurarEventos();
        }

        private void CarregarDados()
        {
            try
            {
                // Carrega veículos disponíveis usando o método correto
                var veiculosDisponiveis = _vendaService.ObterVeiculosDisponiveisParaVenda();
                cbVeiculos.ItemsSource = veiculosDisponiveis;

                // Carrega clientes
                var clientes = _clienteService.ObterTodosClientes();
                cbClientes.ItemsSource = clientes;

                if (!veiculosDisponiveis.Any())
                {
                    MostrarMensagemNenhumVeiculo();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar dados: {ex.Message}", "Erro",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ConfigurarEventos()
        {
            // Atualiza resumo quando o valor muda
            txtValorVenda.TextChanged += (s, e) => AtualizarResumo();

            // Atualiza resumo quando a forma de pagamento muda
            cbFormaPagamento.SelectionChanged += (s, e) => AtualizarResumo();
        }

        private void CbVeiculos_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cbVeiculos.SelectedItem is Veiculo veiculo)
            {
                MostrarInformacoesVeiculo(veiculo);
            }
            else
            {
                OcultarInformacoesVeiculo();
            }
        }

        private void MostrarInformacoesVeiculo(Veiculo veiculo)
        {
            panelInfoVeiculo.Visibility = Visibility.Visible;
            txtSelecioneVeiculo.Visibility = Visibility.Collapsed;

            txtInfoVeiculo.Text = $"{veiculo.Marca} {veiculo.Modelo}\n" +
                                $"📅 Ano: {veiculo.Ano}\n" +
                                $"🎨 Cor: {veiculo.Cor}\n" +
                                $"💰 Preço: R$ {veiculo.PrecoVenda:N2}\n" +
                                $"⚙️ Motor: {veiculo.Motor}\n" +
                                $"🔄 Câmbio: {veiculo.Cambio}\n" +
                                $"⛽ Combustível: {veiculo.Combustivel}";

            // Seta o valor da venda como preço do veículo
            txtValorVenda.Text = veiculo.PrecoVenda.ToString("N2");
            AtualizarResumo();
        }

        private void OcultarInformacoesVeiculo()
        {
            panelInfoVeiculo.Visibility = Visibility.Collapsed;
            txtSelecioneVeiculo.Visibility = Visibility.Visible;
        }

        private void MostrarMensagemNenhumVeiculo()
        {
            MessageBox.Show("Não há veículos disponíveis para venda no momento!\n\nCadastre veículos antes de registrar vendas.",
                          "Nenhum Veículo Disponível",
                          MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        private void AtualizarResumo()
        {
            // Atualiza valor no resumo
            if (decimal.TryParse(txtValorVenda.Text, out decimal valor))
            {
                txtResumoValor.Text = $"R$ {valor:N2}";
            }
            else
            {
                txtResumoValor.Text = "R$ 0,00";
            }

            // Atualiza forma de pagamento no resumo
            if (cbFormaPagamento.SelectedItem is ComboBoxItem item)
            {
                txtResumoPagamento.Text = item.Content.ToString().Replace("💵", "").Replace("🏦", "").Replace("💳", "").Replace("📱", "").Replace("🔗", "").Trim();
            }
            else
            {
                txtResumoPagamento.Text = "-";
            }
        }

        // Validação para permitir apenas números no campo de valor
        private void NumberValidationTextBox(object sender, TextCompositionEventArgs e)
        {
            var textBox = sender as TextBox;
            string currentText = textBox.Text;
            string newText = currentText + e.Text;

            // Permite apenas números, vírgula e ponto
            if (!string.IsNullOrEmpty(e.Text))
            {
                // Se for vírgula ou ponto
                if (e.Text == "," || e.Text == ".")
                {
                    // Permite apenas uma vírgula
                    if (currentText.Contains(",") || currentText.Contains("."))
                    {
                        e.Handled = true;
                        return;
                    }

                    // Se não houver números antes, adiciona "0" automaticamente
                    if (string.IsNullOrEmpty(currentText))
                    {
                        textBox.Text = "0,";
                        textBox.CaretIndex = textBox.Text.Length;
                        e.Handled = true;
                        return;
                    }
                    return; // Permite a vírgula
                }

                // Verifica se é número
                if (!char.IsDigit(e.Text, 0))
                {
                    e.Handled = true;
                    return;
                }

                // Valida formato decimal
                if (decimal.TryParse(newText.Replace(",", "."), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out decimal result))
                {
                    // Permite no máximo 2 casas decimais
                    var parts = newText.Split(',');
                    if (parts.Length > 1 && parts[1].Length > 2)
                    {
                        e.Handled = true;
                    }
                }
                else
                {
                    e.Handled = true;
                }
            }
        }

        private void BtnRegistrar_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidarFormulario())
                return;

            try
            {
                var venda = CriarVenda();

                _vendaService.RegistrarVenda(venda);

                MostrarMensagemSucesso(venda);
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Erro ao registrar venda: {ex.Message}", "Erro",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private bool ValidarFormulario()
        {
            // Validações
            if (cbVeiculos.SelectedItem == null)
            {
                MostrarErro("Selecione um veículo para a venda!");
                cbVeiculos.Focus();
                return false;
            }

            if (cbClientes.SelectedItem == null)
            {
                MostrarErro("Selecione um cliente para a venda!");
                cbClientes.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtValorVenda.Text) || !decimal.TryParse(txtValorVenda.Text, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out decimal valorVenda))
            {
                MostrarErro("Valor da venda deve ser um número válido!");
                txtValorVenda.Focus();
                return false;
            }

            if (valorVenda <= 0)
            {
                MostrarErro("Valor da venda deve ser maior que zero!");
                txtValorVenda.Focus();
                return false;
            }

            if (cbFormaPagamento.SelectedItem == null)
            {
                MostrarErro("Selecione uma forma de pagamento!");
                cbFormaPagamento.Focus();
                return false;
            }

            return true;
        }

        private Venda CriarVenda()
        {
            return new Venda
            {
                VeiculoId = ((Veiculo)cbVeiculos.SelectedItem).Id,
                ClienteId = ((Cliente)cbClientes.SelectedItem).Id,
                DataVenda = DateTime.Now,
                ValorVenda = decimal.Parse(txtValorVenda.Text, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture),
                FormaPagamento = ((ComboBoxItem)cbFormaPagamento.SelectedItem).Content.ToString(),
                Observacoes = txtObservacoes.Text
            };
        }

        private void MostrarErro(string mensagem)
        {
            MessageBox.Show($"⚠️ {mensagem}", "Validação",
                          MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        private void MostrarMensagemSucesso(Venda venda)
        {
            string mensagem = $"✅ VENDA REGISTRADA COM SUCESSO!\n\n" +
                            $"💰 Valor: R$ {venda.ValorVenda:N2}\n" +
                            $"📅 Data: {venda.DataVenda:dd/MM/yyyy HH:mm}\n" +
                            $"💳 Pagamento: {venda.FormaPagamento}\n\n" +
                            $"A venda foi registrada no sistema e o veículo foi marcado como vendido.";

            MessageBox.Show(mensagem, "Venda Concluída",
                          MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnCancelar_Click(object sender, RoutedEventArgs e)
        {
            var resultado = MessageBox.Show("Tem certeza que deseja cancelar o registro desta venda?",
                                          "Confirmar Cancelamento",
                                          MessageBoxButton.YesNo,
                                          MessageBoxImage.Question);

            if (resultado == MessageBoxResult.Yes)
            {
                DialogResult = false;
                Close();
            }
        }
    }
}