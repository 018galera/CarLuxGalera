using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Media.Imaging;
using CarLuxGalera.Models;

namespace CarLuxGalera.Services
{
    public class VeiculoService
    {
        private static List<Veiculo> _veiculos = new List<Veiculo>();
        private static List<VeiculoImagem> _imagens = new List<VeiculoImagem>();
        private static int _proximoId = 1;

        static VeiculoService()
        {
            InicializarDadosExemplo();
        }

        private static void InicializarDadosExemplo()
        {
            if (_veiculos.Any()) return;

            // Dados de exemplo para teste
            _veiculos.Add(new Veiculo
            {
                Id = _proximoId++,
                Marca = "Volkswagen",
                Modelo = "Golf GTI",
                Ano = 2022,
                Cor = "Vermelho",
                Placa = "ABC1D23",
                Motor = "2.0 Turbo",
                Cambio = "Automático",
                Combustivel = "Gasolina",
                Km = 15000,
                PrecoVenda = 145000,
                Status = "Disponível",
                Portas = 4,
                Opcionais = "Ar Condicionado, Direção Hidráulica, Vidro Elétrico, Trava Elétrica, Airbag, ABS, Alarme, Sistema de Som"
            });

            _veiculos.Add(new Veiculo
            {
                Id = _proximoId++,
                Marca = "Honda",
                Modelo = "Civic Touring",
                Ano = 2023,
                Cor = "Prata",
                Placa = "XYZ9W87",
                Motor = "1.5 Turbo",
                Cambio = "CVT",
                Combustivel = "Flex",
                Km = 8000,
                PrecoVenda = 132000,
                Status = "Disponível",
                Portas = 4,
                Opcionais = "GPS, Câmera de Ré, Bancos de Couro, Ar Condicionado Digital, Sensor de Estacionamento"
            });

            _veiculos.Add(new Veiculo
            {
                Id = _proximoId++,
                Marca = "Toyota",
                Modelo = "Corolla XEI",
                Ano = 2024,
                Cor = "Branco",
                Placa = "DEF4G56",
                Motor = "2.0 Flex",
                Cambio = "Automático",
                Combustivel = "Flex",
                Km = 0,
                PrecoVenda = 158000,
                Status = "Disponível",
                Portas = 4,
                Opcionais = "Todos os opcionais de série, Tetro Solar, Multimídia 9\", CarPlay Android Auto"
            });
        }

        public List<Veiculo> ObterVeiculosDisponiveis()
        {
            return _veiculos.Where(v => v.Status == "Disponível").ToList();
        }

        public List<Veiculo> ObterTodosVeiculos()
        {
            return _veiculos.ToList();
        }

        public void SalvarVeiculo(Veiculo veiculo)
        {
            if (veiculo.Id == 0)
            {
                // Novo veículo
                veiculo.Id = _proximoId++;
                _veiculos.Add(veiculo);
            }
            else
            {
                // Atualizar veículo existente
                var existente = _veiculos.FirstOrDefault(v => v.Id == veiculo.Id);
                if (existente != null)
                {
                    _veiculos.Remove(existente);
                    _veiculos.Add(veiculo);
                }
            }
        }

        public bool ExcluirVeiculo(int veiculoId)
        {
            try
            {
                var veiculo = _veiculos.FirstOrDefault(v => v.Id == veiculoId);
                if (veiculo != null)
                {
                    _veiculos.Remove(veiculo);

                    // Remove também as imagens associadas
                    var imagens = _imagens.Where(img => img.VeiculoId == veiculoId).ToList();
                    foreach (var imagem in imagens)
                    {
                        _imagens.Remove(imagem);
                    }

                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erro ao excluir veículo: {ex.Message}");
                return false;
            }
        }

        public void AdicionarImagem(int veiculoId, string nomeArquivo, byte[] dadosImagem)
        {
            var imagem = new VeiculoImagem
            {
                Id = _imagens.Count + 1,
                NomeArquivo = nomeArquivo,
                DadosImagem = dadosImagem,
                VeiculoId = veiculoId
            };
            _imagens.Add(imagem);
        }

        public List<VeiculoImagem> ObterImagensPorVeiculo(int veiculoId)
        {
            return _imagens.Where(img => img.VeiculoId == veiculoId).ToList();
        }

        public VeiculoImagem ObterPrimeiraImagem(int veiculoId)
        {
            return _imagens.FirstOrDefault(img => img.VeiculoId == veiculoId);
        }

        public int ObterTotalVeiculosDisponiveis()
        {
            return _veiculos.Count(v => v.Status == "Disponível");
        }
    }
}