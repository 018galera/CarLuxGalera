using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using CarLuxGalera.Services;
using CarLuxGalera.Models;

namespace CarLuxGalera
{
    public partial class RelatoriosWindow : Window
    {
        private VendaService _vendaService;
        private VeiculoService _veiculoService;
        private ClienteService _clienteService;

        public RelatoriosWindow()
        {
            InitializeComponent();
            _vendaService = new VendaService();
            _veiculoService = new VeiculoService();
            _clienteService = new ClienteService();

            txtDataAtual.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm");
            CarregarRelatorios();
        }

        private void CarregarRelatorios()
        {
            try
            {
                var todosVeiculos = _veiculoService.ObterTodosVeiculos();
                var todasVendas = _vendaService.ObterTodasVendas();
                var vendasMes = _vendaService.ObterVendasMes();
                var todosClientes = _clienteService.ObterTodosClientes();

                txtTotalVeiculos.Text = todosVeiculos.Count.ToString();
                txtVeiculosStatus.Text = $"{todosVeiculos.Count(v => v.Status == "Disponível")} disponíveis";
                txtVendasMes.Text = $"R$ {vendasMes.Sum(v => v.ValorVenda):N2}";
                txtVendasCount.Text = $"{vendasMes.Count} vendas";
                txtTotalClientes.Text = todosClientes.Count.ToString();
                txtTotalVendas.Text = todasVendas.Count.ToString();

                CarregarStatusVeiculos(todosVeiculos);

                var ultimasVendas = todasVendas
                    .OrderByDescending(v => v.DataVenda)
                    .Take(10)
                    .Select(v => new
                    {
                        v.Id,
                        DataVenda = v.DataVenda.ToString("dd/MM/yyyy"),
                        Veiculo = ObterNomeVeiculo(v.VeiculoId),
                        Cliente = ObterNomeCliente(v.ClienteId),
                        ValorVenda = $"R$ {v.ValorVenda:N2}",
                        v.FormaPagamento,
                        Vendedor = "Administrador"
                    }).ToList();

                gridUltimasVendas.ItemsSource = ultimasVendas;

                gridTodasVendas.ItemsSource = todasVendas.Select(v => new
                {
                    v.Id,
                    DataVenda = v.DataVenda.ToString("dd/MM/yyyy"),
                    Veiculo = ObterNomeVeiculo(v.VeiculoId),
                    Cliente = ObterNomeCliente(v.ClienteId),
                    ValorVenda = $"R$ {v.ValorVenda:N2}",
                    v.FormaPagamento,
                    Vendedor = "Administrador"
                }).ToList();

                CarregarAnaliseFinanceira(todasVendas);
                CarregarInventario(todosVeiculos);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar relatórios: {ex.Message}", "Erro",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private string ObterNomeVeiculo(int veiculoId)
        {
            var veiculo = _veiculoService.ObterTodosVeiculos().FirstOrDefault(v => v.Id == veiculoId);
            return veiculo != null ? $"{veiculo.Marca} {veiculo.Modelo}" : "N/A";
        }

        private string ObterNomeCliente(int clienteId)
        {
            var cliente = _clienteService.ObterClientePorId(clienteId);
            return cliente != null ? cliente.Nome : "N/A";
        }

        private void CarregarStatusVeiculos(List<Veiculo> veiculos)
        {
            panelStatusVeiculos.Children.Clear();

            var statusGroups = veiculos
                .GroupBy(v => v.Status)
                .Select(g => new { Status = g.Key, Count = g.Count() })
                .OrderByDescending(g => g.Count);

            foreach (var group in statusGroups)
            {
                // CORREÇÃO: Substituído switch expression por switch tradicional
                string statusColor;
                switch (group.Status)
                {
                    case "Disponível":
                        statusColor = "#28a745";
                        break;
                    case "Vendido":
                        statusColor = "#dc3545";
                        break;
                    case "Em Manutenção":
                        statusColor = "#ffc107";
                        break;
                    case "Reservado":
                        statusColor = "#17a2b8";
                        break;
                    case "Em Mecânica":
                        statusColor = "#ffc107";
                        break;
                    default:
                        statusColor = "#6c757d";
                        break;
                }

                var statusCard = new Border
                {
                    Background = new System.Windows.Media.SolidColorBrush(
                        (System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(statusColor)),
                    Margin = new Thickness(5),
                    Padding = new Thickness(10),
                    CornerRadius = new CornerRadius(5)
                };

                var stackPanel = new StackPanel();
                stackPanel.Children.Add(new TextBlock
                {
                    Text = group.Status,
                    FontSize = 12,
                    FontWeight = FontWeights.Bold,
                    Foreground = System.Windows.Media.Brushes.White,
                    HorizontalAlignment = HorizontalAlignment.Center
                });
                stackPanel.Children.Add(new TextBlock
                {
                    Text = group.Count.ToString(),
                    FontSize = 18,
                    FontWeight = FontWeights.Bold,
                    Foreground = System.Windows.Media.Brushes.White,
                    HorizontalAlignment = HorizontalAlignment.Center
                });

                statusCard.Child = stackPanel;
                panelStatusVeiculos.Children.Add(statusCard);
            }
        }

        private void CarregarAnaliseFinanceira(List<Venda> vendas)
        {
            if (!vendas.Any())
            {
                txtFaturamentoTotal.Text = "R$ 0,00";
                txtTicketMedio.Text = "R$ 0,00";
                txtMelhorVenda.Text = "R$ 0,00";
                gridFormasPagamento.ItemsSource = new List<object>();
                return;
            }

            decimal faturamentoTotal = vendas.Sum(v => v.ValorVenda);
            txtFaturamentoTotal.Text = $"R$ {faturamentoTotal:N2}";

            decimal ticketMedio = faturamentoTotal / vendas.Count;
            txtTicketMedio.Text = $"R$ {ticketMedio:N2}";

            decimal melhorVenda = vendas.Max(v => v.ValorVenda);
            txtMelhorVenda.Text = $"R$ {melhorVenda:N2}";

            var formasPagamento = vendas
                .GroupBy(v => v.FormaPagamento)
                .Select(g => new
                {
                    FormaPagamento = g.Key,
                    Quantidade = g.Count(),
                    ValorTotal = g.Sum(v => v.ValorVenda)
                })
                .OrderByDescending(g => g.ValorTotal)
                .ToList();

            gridFormasPagamento.ItemsSource = formasPagamento;
        }

        private void CarregarInventario(List<Veiculo> veiculos)
        {
            var inventario = veiculos.Select(v => new
            {
                v.Marca,
                v.Modelo,
                v.Ano,
                v.Cor,
                PrecoVenda = $"R$ {v.PrecoVenda:N2}",
                v.Status,
                DiasEstoque = (DateTime.Now - DateTime.Now.AddDays(-new Random().Next(1, 365))).Days
            }).ToList();

            gridInventario.ItemsSource = inventario;

            var resumoMarca = veiculos
                .GroupBy(v => v.Marca)
                .Select(g => new
                {
                    Marca = g.Key,
                    Quantidade = g.Count(),
                    ValorTotal = $"R$ {g.Sum(v => v.PrecoVenda):N2}"
                })
                .OrderByDescending(g => g.Quantidade)
                .ToList();

            gridResumoMarca.ItemsSource = resumoMarca;
        }

        private void BtnAtualizar_Click(object sender, RoutedEventArgs e)
        {
            CarregarRelatorios();
            MessageBox.Show("✅ Relatórios atualizados com sucesso!", "Atualização",
                          MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnExportar_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("📊 Funcionalidade de exportação em desenvolvimento!\n\nEm breve você poderá exportar relatórios em PDF e Excel.",
                          "Exportar Relatórios",
                          MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnVoltar_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = new MainWindow();
            mainWindow.Show();
            this.Close();
        }
    }
}