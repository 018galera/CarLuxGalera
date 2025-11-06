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
    public partial class DetalhesVeiculoWindow : Window
    {
        private VeiculoService _veiculoService;
        private Veiculo _veiculo;
        private List<VeiculoImagem> _imagens;

        public DetalhesVeiculoWindow(int veiculoId)
        {
            InitializeComponent();
            _veiculoService = new VeiculoService();
            CarregarDetalhesVeiculo(veiculoId);
        }

        private void CarregarDetalhesVeiculo(int veiculoId)
        {
            try
            {
                _veiculo = _veiculoService.ObterTodosVeiculos()
                    .FirstOrDefault(v => v.Id == veiculoId);

                if (_veiculo == null)
                {
                    MessageBox.Show("Veículo não encontrado!", "Erro",
                                  MessageBoxButton.OK, MessageBoxImage.Error);
                    this.Close();
                    return;
                }

                // Carrega as imagens do veículo
                _imagens = _veiculoService.ObterImagensPorVeiculo(veiculoId);

                // Preenche os dados na interface
                PreencherDadosVeiculo();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar detalhes: {ex.Message}", "Erro",
                              MessageBoxButton.OK, MessageBoxImage.Error);
                this.Close();
            }
        }

        private void PreencherDadosVeiculo()
        {
            if (_veiculo == null) return;

            // Título
            txtTitulo.Text = $"{_veiculo.Marca} {_veiculo.Modelo}";

            // Informações básicas
            txtMarca.Text = _veiculo.Marca ?? "N/A";
            txtModelo.Text = _veiculo.Modelo ?? "N/A";
            txtAno.Text = _veiculo.Ano.ToString();
            txtCor.Text = _veiculo.Cor ?? "N/A";
            txtPlaca.Text = _veiculo.Placa ?? "N/A";
            txtPortas.Text = _veiculo.Portas.HasValue ? $"{_veiculo.Portas} portas" : "N/A";

            // Especificações técnicas
            txtMotor.Text = _veiculo.Motor ?? "N/A";
            txtCambio.Text = _veiculo.Cambio ?? "N/A";
            txtCombustivel.Text = _veiculo.Combustivel ?? "N/A";
            txtKm.Text = _veiculo.Km.HasValue ? $"{_veiculo.Km:N0} km" : "Novo";
            txtChassi.Text = !string.IsNullOrEmpty(_veiculo.Chassi) ? _veiculo.Chassi : "N/A";
            txtPrecoCusto.Text = _veiculo.PrecoCusto.HasValue ? $"R$ {_veiculo.PrecoCusto:N2}" : "N/A";

            // Preço e status
            txtPreco.Text = $"R$ {_veiculo.PrecoVenda:N2}";
            txtStatus.Text = _veiculo.Status ?? "N/A";

            // Opcionais e observações
            txtOpcionais.Text = !string.IsNullOrEmpty(_veiculo.Opcionais) ? _veiculo.Opcionais : "Nenhum opcional informado";
            txtObservacoes.Text = !string.IsNullOrEmpty(_veiculo.Observacoes) ? _veiculo.Observacoes : "Nenhuma observação informada";

            // Carrega as imagens
            CarregarImagens();
        }

        private void CarregarImagens()
        {
            var imagensBitmap = new List<BitmapImage>();

            // Converte todas as imagens para BitmapImage
            foreach (var imagem in _imagens)
            {
                var bitmap = CarregarImagem(imagem);
                if (bitmap != null)
                    imagensBitmap.Add(bitmap);
            }

            // Se não há imagens, usa a imagem padrão
            if (!imagensBitmap.Any())
            {
                imagensBitmap.Add(CriarImagemPadrao());
            }

            lstGaleria.ItemsSource = imagensBitmap;

            // Define a primeira imagem como principal
            if (imagensBitmap.Any())
            {
                imgPrincipal.Source = imagensBitmap.First();
            }
        }

        private BitmapImage CarregarImagem(VeiculoImagem imagem)
        {
            if (imagem == null || imagem.DadosImagem == null || imagem.DadosImagem.Length == 0)
            {
                return null;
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
                return null;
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

        private void LstGaleria_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lstGaleria.SelectedItem is BitmapImage imagemSelecionada)
            {
                imgPrincipal.Source = imagemSelecionada;
            }
        }

        private void BtnFechar_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        // Permite arrastar a janela
        protected override void OnMouseLeftButtonDown(System.Windows.Input.MouseButtonEventArgs e)
        {
            base.OnMouseLeftButtonDown(e);
            this.DragMove();
        }
    }
}