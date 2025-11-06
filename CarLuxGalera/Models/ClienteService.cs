using System;
using System.Collections.Generic;
using System.Linq;
using CarLuxGalera.Models;

namespace CarLuxGalera.Services
{
    public class ClienteService
    {
        private static List<Cliente> _clientes = new List<Cliente>();
        private static int _proximoId = 1;

        static ClienteService()
        {
            InicializarDadosExemplo();
        }

        private static void InicializarDadosExemplo()
        {
            if (_clientes.Any()) return;

            _clientes.Add(new Cliente
            {
                Id = _proximoId++,
                Nome = "João Silva",
                CPF = "123.456.789-00",
                Telefone = "(11) 99999-9999",
                Email = "joao.silva@email.com",
                Endereco = "Rua das Flores, 123 - São Paulo/SP"
            });

            _clientes.Add(new Cliente
            {
                Id = _proximoId++,
                Nome = "Maria Santos",
                CPF = "987.654.321-00",
                Telefone = "(11) 98888-8888",
                Email = "maria.santos@email.com",
                Endereco = "Av. Paulista, 1000 - São Paulo/SP"
            });
        }

        public List<Cliente> ObterTodosClientes()
        {
            return _clientes.OrderBy(c => c.Nome).ToList();
        }

        public void SalvarCliente(Cliente cliente)
        {
            if (cliente.Id == 0)
            {
                cliente.Id = _proximoId++;
                _clientes.Add(cliente);
            }
            else
            {
                var existente = _clientes.FirstOrDefault(c => c.Id == cliente.Id);
                if (existente != null)
                {
                    _clientes.Remove(existente);
                    _clientes.Add(cliente);
                }
            }
        }

        public bool ExcluirCliente(int clienteId)
        {
            var cliente = _clientes.FirstOrDefault(c => c.Id == clienteId);
            if (cliente != null)
            {
                _clientes.Remove(cliente);
                return true;
            }
            return false;
        }

        public Cliente ObterClientePorId(int clienteId)
        {
            return _clientes.FirstOrDefault(c => c.Id == clienteId);
        }
    }
}