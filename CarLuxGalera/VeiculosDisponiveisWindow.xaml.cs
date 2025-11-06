using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using System.IO;
using CarLuxGalera.Services;
using CarLuxGalera.Models;

namespace CarLuxGalera
{
    public partial class VeiculosDisponiveisWindow : Window
    {
        private VeiculoService _veiculoService;

        public VeiculosDisponiveisWindow()
        {
            InitializeComponent();
            _veiculoService = new VeiculoService();
            Loaded += VeiculosDisponiveisWindow_Loaded;
        }

        private void VeiculosDisponiveisWindow_Loaded(object sender, RoutedEventArgs e)
        {
            CarregarVeiculos();
        }

        private void CarregarVeiculos()
        {
            try
            {
                loadingIndicator.Visibility = Visibility.Visible;

                var veiculos = _veiculoService.ObterTodosVeiculos();
                var veiculosView = new List<VeiculoViewModel>();

                foreach (var veiculo in veiculos)
                {
                    var primeiraImagem = _veiculoService.ObterPrimeiraImagem(veiculo.Id);

                    // CORREÇÃO: Substituído switch expression por switch tradicional
                    string statusColor;
                    switch (veiculo.Status)
                    {
                        case "Disponível":
                            statusColor = "#28a745"; // Verde
                            break;
                        case "Vendido":
                            statusColor = "#dc3545"; // Vermelho
                            break;
                        case "Em Manutenção":
                            statusColor = "#ffc107"; // Amarelo
                            break;
                        case "Reservado":
                            statusColor = "#17a2b8"; // Azul
                            break;
                        case "Em Mecânica":
                            statusColor = "#ffc107"; // Amarelo
                            break;
                        default:
                            statusColor = "#6c757d"; // Cinza
                            break;
                    }

                    var viewModel = new VeiculoViewModel
                    {
                        Id = veiculo.Id,
                        Titulo = $"{veiculo.Marca} {veiculo.Modelo}",
                        Ano = veiculo.Ano.ToString(),
                        Cor = veiculo.Cor,
                        Cambio = veiculo.Cambio,
                        Combustivel = veiculo.Combustivel,
                        Motor = veiculo.Motor,
                        Km = veiculo.Km.HasValue ? $"{veiculo.Km:N0} km" : "Novo",
                        Opcionais = string.IsNullOrEmpty(veiculo.Opcionais) ? "Nenhum opcional" : veiculo.Opcionais,
                        PrecoVenda = $"R$ {veiculo.PrecoVenda:N2}",
                        Status = veiculo.Status,
                        StatusColor = statusColor,
                        Placa = veiculo.Placa,
                        Portas = veiculo.Portas.HasValue ? $"{veiculo.Portas} portas" : "N/A",
                        ImagemPrincipal = CarregarImagem(primeiraImagem),
                        Veiculo = veiculo
                    };
                    veiculosView.Add(viewModel);
                }

                itemsVeiculos.ItemsSource = veiculosView;
                txtContadorVeiculos.Text = $"{veiculosView.Count} veículos no total";

                if (!veiculosView.Any())
                {
                    txtContadorVeiculos.Text = "Nenhum veículo cadastrado";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar veículos: {ex.Message}", "Erro",
                              MessageBoxButton.OK, MessageBoxImage.Error);
                txtContadorVeiculos.Text = "Erro ao carregar veículos";
            }
            finally
            {
                loadingIndicator.Visibility = Visibility.Collapsed;
            }
        }

        private BitmapImage CarregarImagem(VeiculoImagem imagem)
        {
            if (imagem == null || imagem.DadosImagem == null || imagem.DadosImagem.Length == 0)
            {
                return CriarImagemPadrao();
            }

            try
            {
                using (var memoryStream = new MemoryStream(imagem.DadosImagem))
                {
                    var bitmapImage = new BitmapImage();
                    bitmapImage.BeginInit();
                    bitmapImage.StreamSource = memoryStream;
                    bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
                    bitmapImage.EndInit();
                    bitmapImage.Freeze();
                    return bitmapImage;
                }
            }
            catch
            {
                return CriarImagemPadrao();
            }
        }

        private BitmapImage CriarImagemPadrao()
        {
            var drawingVisual = new System.Windows.Media.DrawingVisual();
            using (var drawingContext = drawingVisual.RenderOpen())
            {
                drawingContext.DrawRectangle(
                    System.Windows.Media.Brushes.LightGray,
                    null,
                    new System.Windows.Rect(0, 0, 200, 150));

                var text = new System.Windows.Media.FormattedText(
                    "🚗",
                    System.Globalization.CultureInfo.CurrentCulture,
                    System.Windows.FlowDirection.LeftToRight,
                    new System.Windows.Media.Typeface("Segoe UI Emoji"),
                    48,
                    System.Windows.Media.Brushes.Gray,
                    1.0);

                drawingContext.DrawText(text, new System.Windows.Point(70, 40));
            }

            var renderTarget = new System.Windows.Media.Imaging.RenderTargetBitmap(
                200, 150, 96, 96, System.Windows.Media.PixelFormats.Pbgra32);
            renderTarget.Render(drawingVisual);

            var bitmapImage = new BitmapImage();
            var bitmapEncoder = new System.Windows.Media.Imaging.PngBitmapEncoder();
            bitmapEncoder.Frames.Add(System.Windows.Media.Imaging.BitmapFrame.Create(renderTarget));

            using (var stream = new MemoryStream())
            {
                bitmapEncoder.Save(stream);
                stream.Seek(0, SeekOrigin.Begin);

                bitmapImage.BeginInit();
                bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
                bitmapImage.StreamSource = stream;
                bitmapImage.EndInit();
            }

            return bitmapImage;
        }

        private void BtnCadastrarVeiculo_Click(object sender, RoutedEventArgs e)
        {
            CadastroVeiculoWindow cadastroWindow = new CadastroVeiculoWindow();
            cadastroWindow.Show();
            this.Close();
        }

        private void BtnVoltarDashboard_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = new MainWindow();
            mainWindow.Show();
            this.Close();
        }

        private void BtnVerDetalhes_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is int veiculoId)
            {
                MostrarDetalhesVeiculo(veiculoId);
            }
        }

        private void BtnEditarVeiculo_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is int veiculoId)
            {
                EditarVeiculo(veiculoId);
            }
        }

        private void BtnExcluirVeiculo_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is int veiculoId)
            {
                var veiculo = _veiculoService.ObterTodosVeiculos()
                    .FirstOrDefault(v => v.Id == veiculoId);

                if (veiculo != null)
                {
                    var resultado = MessageBox.Show(
                        $"Tem certeza que deseja EXCLUIR o veículo?\n\n" +
                        $"🚗 {veiculo.Marca} {veiculo.Modelo}\n" +
                        $"📅 Ano: {veiculo.Ano}\n" +
                        $"🔢 Placa: {veiculo.Placa}\n\n" +
                        $"⚠️ ESTA AÇÃO NÃO PODE SER DESFEITA!",
                        "CONFIRMAR EXCLUSÃO",
                        MessageBoxButton.YesNo,
                        MessageBoxImage.Warning);

                    if (resultado == MessageBoxResult.Yes)
                    {
                        bool sucesso = _veiculoService.ExcluirVeiculo(veiculoId);

                        if (sucesso)
                        {
                            MessageBox.Show("✅ Veículo excluído com sucesso!", "Exclusão Concluída",
                                          MessageBoxButton.OK, MessageBoxImage.Information);
                            CarregarVeiculos();
                        }
                        else
                        {
                            MessageBox.Show("❌ Erro ao excluir veículo!", "Erro",
                                          MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                    }
                }
            }
        }

        private void MostrarDetalhesVeiculo(int veiculoId)
        {
            try
            {
                DetalhesVeiculoWindow detalhesWindow = new DetalhesVeiculoWindow(veiculoId);
                detalhesWindow.Owner = this;
                detalhesWindow.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar detalhes: {ex.Message}", "Erro",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void EditarVeiculo(int veiculoId)
        {
            try
            {
                var veiculo = _veiculoService.ObterTodosVeiculos()
                    .FirstOrDefault(v => v.Id == veiculoId);

                if (veiculo != null)
                {
                    CadastroVeiculoWindow edicaoWindow = new CadastroVeiculoWindow(veiculo);
                    edicaoWindow.Show();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Veículo não encontrado!", "Erro",
                                  MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao abrir edição: {ex.Message}", "Erro",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnAtualizar_Click(object sender, RoutedEventArgs e)
        {
            CarregarVeiculos();
        }
    }
}