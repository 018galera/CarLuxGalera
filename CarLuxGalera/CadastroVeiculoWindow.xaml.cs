using System;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using CarLuxGalera.Services;
using CarLuxGalera.Models;

namespace CarLuxGalera
{
    public partial class CadastroVeiculoWindow : Window
    {
        public ObservableCollection<string> ImagensSelecionadas { get; set; }
        private ObservableCollection<byte[]> DadosImagens { get; set; }
        private VeiculoService _veiculoService;
        private Veiculo _veiculo;
        private bool _editando = false;

        public CadastroVeiculoWindow()
        {
            InitializeComponent();
            ImagensSelecionadas = new ObservableCollection<string>();
            DadosImagens = new ObservableCollection<byte[]>();
            _veiculoService = new VeiculoService();
            lstImagens.ItemsSource = ImagensSelecionadas;
        }

        // CONSTRUTOR PARA EDIÇÃO
        public CadastroVeiculoWindow(Veiculo veiculoParaEditar) : this()
        {
            _veiculo = veiculoParaEditar;
            _editando = true;

            // Preenche os campos com os dados do veículo
            PreencherCamposComDadosVeiculo();
            Title = $"Editar Veículo - {veiculoParaEditar.Marca} {veiculoParaEditar.Modelo}";
        }

        private void PreencherCamposComDadosVeiculo()
        {
            if (_veiculo == null) return;

            // Preenche os campos do formulário
            cbMarca.SelectedItem = cbMarca.Items.Cast<ComboBoxItem>()
                .FirstOrDefault(item => item.Content.ToString() == _veiculo.Marca);
            txtModelo.Text = _veiculo.Modelo;
            txtAno.Text = _veiculo.Ano.ToString();
            txtCor.Text = _veiculo.Cor;
            txtPlaca.Text = _veiculo.Placa;
            txtChassi.Text = _veiculo.Chassi;

            if (_veiculo.Portas.HasValue)
            {
                cbPortas.SelectedItem = cbPortas.Items.Cast<ComboBoxItem>()
                    .FirstOrDefault(item => item.Content.ToString() == _veiculo.Portas.Value.ToString());
            }

            txtMotor.Text = _veiculo.Motor;

            cbCambio.SelectedItem = cbCambio.Items.Cast<ComboBoxItem>()
                .FirstOrDefault(item => item.Content.ToString() == _veiculo.Cambio);

            cbCombustivel.SelectedItem = cbCombustivel.Items.Cast<ComboBoxItem>()
                .FirstOrDefault(item => item.Content.ToString() == _veiculo.Combustivel);

            if (_veiculo.Km.HasValue)
                txtKm.Text = _veiculo.Km.Value.ToString();

            txtPrecoVenda.Text = _veiculo.PrecoVenda.ToString("F2");

            if (_veiculo.PrecoCusto.HasValue)
                txtPrecoCusto.Text = _veiculo.PrecoCusto.Value.ToString("F2");

            cbStatus.SelectedItem = cbStatus.Items.Cast<ComboBoxItem>()
                .FirstOrDefault(item => item.Content.ToString() == _veiculo.Status);

            txtObservacoes.Text = _veiculo.Observacoes;

            // Preenche os opcionais
            PreencherOpcionais(_veiculo.Opcionais);

            // Carrega as imagens existentes
            CarregarImagensExistentes();
        }

        private void PreencherOpcionais(string opcionais)
        {
            if (string.IsNullOrEmpty(opcionais)) return;

            var opcionaisArray = opcionais.Split(new[] { ", " }, StringSplitOptions.RemoveEmptyEntries);

            foreach (var opcional in opcionaisArray)
            {
                switch (opcional.Trim())
                {
                    case "Ar Condicionado": chkArCondicionado.IsChecked = true; break;
                    case "Direção Hidráulica": chkDirecaoHidraulica.IsChecked = true; break;
                    case "Vidro Elétrico": chkVidroEletrico.IsChecked = true; break;
                    case "Trava Elétrica": chkTravaEletrica.IsChecked = true; break;
                    case "Airbag": chkAirbag.IsChecked = true; break;
                    case "ABS": chkAbs.IsChecked = true; break;
                    case "Alarme": chkAlarme.IsChecked = true; break;
                    case "Sistema de Som": chkSom.IsChecked = true; break;
                    case "GPS": chkGPS.IsChecked = true; break;
                    case "Câmera de Ré": chkCameraRe.IsChecked = true; break;
                }
            }
        }

        private void CarregarImagensExistentes()
        {
            var imagens = _veiculoService.ObterImagensPorVeiculo(_veiculo.Id);
            foreach (var imagem in imagens)
            {
                ImagensSelecionadas.Add(imagem.NomeArquivo);
                DadosImagens.Add(imagem.DadosImagem);
            }
        }

        private void BtnVoltar_Click(object sender, RoutedEventArgs e)
        {
            VeiculosDisponiveisWindow veiculosWindow = new VeiculosDisponiveisWindow();
            veiculosWindow.Show();
            this.Close();
        }

        private void BtnUploadImagem_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var openFileDialog = new OpenFileDialog
                {
                    Filter = "Arquivos de Imagem|*.jpg;*.jpeg;*.png;*.bmp;*.gif;*.jfif",
                    Title = "Selecionar Imagens do Veículo",
                    Multiselect = true,
                    CheckFileExists = true,
                    CheckPathExists = true
                };

                if (openFileDialog.ShowDialog() == true)
                {
                    foreach (string filePath in openFileDialog.FileNames)
                    {
                        if (ImagensSelecionadas.Count >= 10)
                        {
                            MessageBox.Show("Limite máximo de 10 imagens atingido!", "Aviso",
                                          MessageBoxButton.OK, MessageBoxImage.Warning);
                            break;
                        }

                        if (ProcessarImagem(filePath, out string nomeArquivo, out byte[] dadosImagem))
                        {
                            ImagensSelecionadas.Add(nomeArquivo);
                            DadosImagens.Add(dadosImagem);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar imagens: {ex.Message}\n\nCertifique-se de que o arquivo não está corrompido e é um formato de imagem válido.",
                              "Erro no Upload",
                              MessageBoxButton.OK,
                              MessageBoxImage.Error);
            }
        }

        private bool ProcessarImagem(string filePath, out string nomeArquivo, out byte[] dadosImagem)
        {
            nomeArquivo = Path.GetFileName(filePath);
            dadosImagem = null;

            try
            {
                // Verifica se o arquivo existe e é acessível
                if (!File.Exists(filePath))
                {
                    MessageBox.Show($"Arquivo não encontrado: {filePath}", "Erro",
                                  MessageBoxButton.OK, MessageBoxImage.Error);
                    return false;
                }

                // Verifica o tamanho do arquivo (máximo 10MB)
                FileInfo fileInfo = new FileInfo(filePath);
                if (fileInfo.Length > 10 * 1024 * 1024) // 10MB
                {
                    MessageBox.Show($"A imagem {nomeArquivo} é muito grande. Tamanho máximo: 10MB",
                                  "Arquivo Muito Grande",
                                  MessageBoxButton.OK, MessageBoxImage.Warning);
                    return false;
                }

                // Lê o arquivo diretamente para bytes
                dadosImagem = File.ReadAllBytes(filePath);

                // Valida se é realmente uma imagem tentando carregar
                try
                {
                    using (var memoryStream = new MemoryStream(dadosImagem))
                    {
                        var bitmapImage = new BitmapImage();
                        bitmapImage.BeginInit();
                        bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
                        bitmapImage.StreamSource = memoryStream;
                        bitmapImage.EndInit();
                        bitmapImage.Freeze();
                    }
                }
                catch
                {
                    MessageBox.Show($"O arquivo {nomeArquivo} não é uma imagem válida ou está corrompido.",
                                  "Imagem Inválida",
                                  MessageBoxButton.OK, MessageBoxImage.Error);
                    return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao processar a imagem {nomeArquivo}: {ex.Message}",
                              "Erro no Processamento",
                              MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
        }

        private void BtnRemoverImagem_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is string imagem)
            {
                int index = ImagensSelecionadas.IndexOf(imagem);
                if (index >= 0)
                {
                    ImagensSelecionadas.RemoveAt(index);
                    DadosImagens.RemoveAt(index);
                }
            }
        }

        // Upload via Drag & Drop
        protected override void OnDrop(DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);

                foreach (string filePath in files)
                {
                    if (ImagensSelecionadas.Count >= 10)
                    {
                        MessageBox.Show("Limite máximo de 10 imagens atingido!", "Aviso",
                                      MessageBoxButton.OK, MessageBoxImage.Warning);
                        break;
                    }

                    // Verifica se é uma imagem
                    string extension = Path.GetExtension(filePath)?.ToLower();
                    string[] validExtensions = { ".jpg", ".jpeg", ".png", ".bmp", ".gif" };

                    if (validExtensions.Contains(extension))
                    {
                        if (ProcessarImagem(filePath, out string nomeArquivo, out byte[] dadosImagem))
                        {
                            ImagensSelecionadas.Add(nomeArquivo);
                            DadosImagens.Add(dadosImagem);
                        }
                    }
                    else
                    {
                        MessageBox.Show($"O arquivo {Path.GetFileName(filePath)} não é um formato de imagem válido.\n\nFormatos aceitos: JPG, JPEG, PNG, BMP, GIF",
                                      "Formato Inválido",
                                      MessageBoxButton.OK,
                                      MessageBoxImage.Warning);
                    }
                }
            }

            base.OnDrop(e);
        }

        protected override void OnDragEnter(DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
                e.Effects = DragDropEffects.Copy;
            else
                e.Effects = DragDropEffects.None;

            base.OnDragEnter(e);
        }

        private void BtnLimpar_Click(object sender, RoutedEventArgs e)
        {
            // Limpa todos os campos
            cbMarca.SelectedIndex = -1;
            txtModelo.Clear();
            txtAno.Clear();
            txtCor.Clear();
            txtPlaca.Clear();
            txtChassi.Clear();
            cbPortas.SelectedIndex = -1;
            txtMotor.Clear();
            cbCambio.SelectedIndex = -1;
            cbCombustivel.SelectedIndex = -1;
            txtKm.Clear();
            txtPrecoVenda.Clear();
            txtPrecoCusto.Clear();
            cbStatus.SelectedIndex = -1;

            // Limpa checkboxes
            chkArCondicionado.IsChecked = false;
            chkDirecaoHidraulica.IsChecked = false;
            chkVidroEletrico.IsChecked = false;
            chkTravaEletrica.IsChecked = false;
            chkAirbag.IsChecked = false;
            chkAbs.IsChecked = false;
            chkAlarme.IsChecked = false;
            chkSom.IsChecked = false;
            chkGPS.IsChecked = false;
            chkCameraRe.IsChecked = false;

            txtObservacoes.Clear();
            ImagensSelecionadas.Clear();
            DadosImagens.Clear();

            MessageBox.Show("Formulário limpo com sucesso!", "Limpar",
                          MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnSalvar_Click(object sender, RoutedEventArgs e)
        {
            // Validação básica
            if (cbMarca.SelectedItem == null ||
                string.IsNullOrWhiteSpace(txtModelo.Text) ||
                string.IsNullOrWhiteSpace(txtAno.Text) ||
                string.IsNullOrWhiteSpace(txtCor.Text) ||
                string.IsNullOrWhiteSpace(txtPlaca.Text) ||
                string.IsNullOrWhiteSpace(txtMotor.Text) ||
                cbCambio.SelectedItem == null ||
                cbCombustivel.SelectedItem == null ||
                string.IsNullOrWhiteSpace(txtPrecoVenda.Text) ||
                cbStatus.SelectedItem == null)
            {
                MessageBox.Show("Por favor, preencha todos os campos obrigatórios (*)!",
                              "Campos Obrigatórios",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Validação numérica
            if (!int.TryParse(txtAno.Text, out int ano))
            {
                MessageBox.Show("Ano deve ser um número válido!", "Erro de Validação",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!decimal.TryParse(txtPrecoVenda.Text, out decimal precoVenda))
            {
                MessageBox.Show("Preço de venda deve ser um valor válido!", "Erro de Validação",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                // Criar ou atualizar veículo
                Veiculo veiculo;

                if (_editando && _veiculo != null)
                {
                    // Modo edição - usa o veículo existente
                    veiculo = _veiculo;
                }
                else
                {
                    // Modo novo - cria novo veículo
                    veiculo = new Veiculo();
                }

                // Atualiza os dados do veículo
                veiculo.Marca = ((ComboBoxItem)cbMarca.SelectedItem)?.Content.ToString();
                veiculo.Modelo = txtModelo.Text;
                veiculo.Ano = ano;
                veiculo.Cor = txtCor.Text;
                veiculo.Placa = txtPlaca.Text.ToUpper();
                veiculo.Chassi = txtChassi.Text;
                veiculo.Motor = txtMotor.Text;
                veiculo.Cambio = ((ComboBoxItem)cbCambio.SelectedItem)?.Content.ToString();
                veiculo.Combustivel = ((ComboBoxItem)cbCombustivel.SelectedItem)?.Content.ToString();
                veiculo.PrecoVenda = precoVenda;
                veiculo.Status = ((ComboBoxItem)cbStatus.SelectedItem)?.Content.ToString();
                veiculo.Opcionais = ObterOpcionaisSelecionados();
                veiculo.Observacoes = txtObservacoes.Text;

                // Campos opcionais
                if (cbPortas.SelectedItem != null && int.TryParse(((ComboBoxItem)cbPortas.SelectedItem).Content.ToString(), out int portas))
                {
                    veiculo.Portas = portas;
                }

                if (!string.IsNullOrWhiteSpace(txtKm.Text) && decimal.TryParse(txtKm.Text, out decimal km))
                {
                    veiculo.Km = km;
                }

                if (!string.IsNullOrWhiteSpace(txtPrecoCusto.Text) && decimal.TryParse(txtPrecoCusto.Text, out decimal precoCusto))
                {
                    veiculo.PrecoCusto = precoCusto;
                }

                // Salvar veículo
                _veiculoService.SalvarVeiculo(veiculo);

                // Salvar novas imagens (se houver)
                for (int i = 0; i < DadosImagens.Count; i++)
                {
                    try
                    {
                        _veiculoService.AdicionarImagem(veiculo.Id, ImagensSelecionadas[i], DadosImagens[i]);
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"Erro ao salvar imagem {ImagensSelecionadas[i]}: {ex.Message}");
                    }
                }

                string mensagem = _editando ?
                    $"✅ VEÍCULO ATUALIZADO COM SUCESSO!\n\n" +
                    $"🚗 {veiculo.Marca} {veiculo.Modelo}\n" +
                    $"📅 Ano: {veiculo.Ano}\n" +
                    $"🎨 Cor: {veiculo.Cor}\n" +
                    $"🔢 Placa: {veiculo.Placa}\n" +
                    $"💰 Preço: R$ {veiculo.PrecoVenda:N2}\n" +
                    $"📸 Novas Imagens: {DadosImagens.Count}" :

                    $"✅ VEÍCULO CADASTRADO COM SUCESSO!\n\n" +
                    $"🚗 {veiculo.Marca} {veiculo.Modelo}\n" +
                    $"📅 Ano: {veiculo.Ano}\n" +
                    $"🎨 Cor: {veiculo.Cor}\n" +
                    $"🔢 Placa: {veiculo.Placa}\n" +
                    $"💰 Preço: R$ {veiculo.PrecoVenda:N2}\n" +
                    $"📸 Imagens: {DadosImagens.Count}";

                MessageBox.Show(mensagem, _editando ? "ATUALIZAÇÃO CONCLUÍDA" : "CADASTRO CONCLUÍDO",
                              MessageBoxButton.OK, MessageBoxImage.Information);

                // Volta para a tela de veículos disponíveis
                VeiculosDisponiveisWindow veiculosWindow = new VeiculosDisponiveisWindow();
                veiculosWindow.Show();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao salvar veículo: {ex.Message}", "ERRO",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private string ObterOpcionaisSelecionados()
        {
            var opcionais = new System.Text.StringBuilder();

            if (chkArCondicionado.IsChecked == true) opcionais.Append("Ar Condicionado, ");
            if (chkDirecaoHidraulica.IsChecked == true) opcionais.Append("Direção Hidráulica, ");
            if (chkVidroEletrico.IsChecked == true) opcionais.Append("Vidro Elétrico, ");
            if (chkTravaEletrica.IsChecked == true) opcionais.Append("Trava Elétrica, ");
            if (chkAirbag.IsChecked == true) opcionais.Append("Airbag, ");
            if (chkAbs.IsChecked == true) opcionais.Append("ABS, ");
            if (chkAlarme.IsChecked == true) opcionais.Append("Alarme, ");
            if (chkSom.IsChecked == true) opcionais.Append("Sistema de Som, ");
            if (chkGPS.IsChecked == true) opcionais.Append("GPS, ");
            if (chkCameraRe.IsChecked == true) opcionais.Append("Câmera de Ré, ");

            if (opcionais.Length > 0)
            {
                opcionais.Length -= 2; // Remove a última vírgula e espaço
            }

            return opcionais.ToString();
        }
    }
}