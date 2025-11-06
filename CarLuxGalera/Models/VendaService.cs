using System;
using System.Collections.Generic;
using System.Linq;
using CarLuxGalera.Models;

namespace CarLuxGalera.Services
{
    public class VendaService
    {
        private static List<Venda> _vendas = new List<Venda>();
        private static int _proximoId = 1;
        private readonly VeiculoService _veiculoService;
        private readonly ClienteService _clienteService;

        public VendaService()
        {
            _veiculoService = new VeiculoService();
            _clienteService = new ClienteService();
            InicializarDadosExemplo();
        }

        private void InicializarDadosExemplo()
        {
            if (_vendas.Any()) return;

            // Venda de exemplo
            _vendas.Add(new Venda
            {
                Id = _proximoId++,
                VeiculoId = 1, // Golf GTI
                ClienteId = 1, // João Silva
                DataVenda = DateTime.Now.AddDays(-15),
                ValorVenda = 140000,
                FormaPagamento = "Financiamento",
                Observacoes = "Entrada de 30%, parcelas em 48x"
            });
        }

        // MÉTODO ADICIONADO: Obter veículos disponíveis para venda
        public List<Veiculo> ObterVeiculosDisponiveisParaVenda()
        {
            return _veiculoService.ObterTodosVeiculos()
                .Where(v => v.Status == "Disponível")
                .ToList();
        }

        // MÉTODO ADICIONADO: Obter veículo por ID
        public Veiculo ObterVeiculoPorId(int veiculoId)
        {
            return _veiculoService.ObterTodosVeiculos()
                .FirstOrDefault(v => v.Id == veiculoId);
        }

        // MÉTODO ADICIONADO: Obter cliente por ID
        public Cliente ObterClientePorId(int clienteId)
        {
            return _clienteService.ObterClientePorId(clienteId);
        }

        public List<Venda> ObterTodasVendas()
        {
            return _vendas.OrderByDescending(v => v.DataVenda).ToList();
        }

        public List<Venda> ObterVendasMes()
        {
            var inicioMes = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            var fimMes = inicioMes.AddMonths(1).AddDays(-1);

            return _vendas
                .Where(v => v.DataVenda >= inicioMes && v.DataVenda <= fimMes)
                .OrderByDescending(v => v.DataVenda)
                .ToList();
        }

        public List<Venda> ObterVendasMes(int mes, int ano)
        {
            var inicioMes = new DateTime(ano, mes, 1);
            var fimMes = inicioMes.AddMonths(1).AddDays(-1);

            return _vendas
                .Where(v => v.DataVenda >= inicioMes && v.DataVenda <= fimMes)
                .OrderByDescending(v => v.DataVenda)
                .ToList();
        }

        public void RegistrarVenda(Venda venda)
        {
            venda.Id = _proximoId++;
            _vendas.Add(venda);

            // Atualiza o status do veículo para Vendido
            var veiculo = _veiculoService.ObterTodosVeiculos().FirstOrDefault(v => v.Id == venda.VeiculoId);
            if (veiculo != null)
            {
                veiculo.Status = "Vendido";
                _veiculoService.SalvarVeiculo(veiculo);
            }
        }

        public decimal ObterTotalVendasMes()
        {
            var inicioMes = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            return _vendas.Where(v => v.DataVenda >= inicioMes).Sum(v => v.ValorVenda);
        }

        public int ObterTotalVendasMesCount()
        {
            var inicioMes = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            return _vendas.Count(v => v.DataVenda >= inicioMes);
        }

        public List<object> ObterRelatorioVendas()
        {
            return _vendas.Select(v => new
            {
                v.Id,
                Veiculo = _veiculoService.ObterTodosVeiculos().FirstOrDefault(car => car.Id == v.VeiculoId)?.Modelo ?? "N/A",
                Cliente = _clienteService.ObterClientePorId(v.ClienteId)?.Nome ?? "N/A",
                v.DataVenda,
                v.ValorVenda,
                v.FormaPagamento
            }).ToList<object>();
        }
    }
}