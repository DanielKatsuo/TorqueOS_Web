using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using TorqueOS_Domain.DTOs.Clientes;
using TorqueOS_Domain.Entities;
using TorqueOS_Domain.Interfaces.Infra;
using TorqueOS_Domain.Interfaces.Services;
using TorqueOS_Domain.Helpers;

namespace TorqueOS_Services.Services
{
    public class ClientesService(IClientesRepository repo, IMapper map) : IClientesService
    {
        private readonly IClientesRepository _repo = repo;
        private readonly IMapper _mapper = map;
        public async Task<int> AdicionarClientes(CadastrarClientesDTO dados)
        {
            try
            {
                dados.NomeCliente = dados.NomeCliente?.Trim();
                if (dados.Telefone is not null) dados.Telefone = StringHelpers.SomenteNumeros(dados.Telefone);

                var existe = await _repo.ClienteExiste(dados.NomeCliente, dados.Telefone);
                if (existe)
                {
                    throw new Exception("Já existe um cliente cadastrado com este Nome e Contato.");
                }

                var request = _mapper.Map<Clientes>(dados);
                request.DT_Cadastro = DateTime.Now;
                await _repo.Add(request);
                return request.ID_Cliente;
            }
            catch (Exception ex)
            {
                throw new Exception($"Erro ao adicionar cliente: {ex.Message}");
            }
        }

        public async Task<IEnumerable<VisualizarClientesDTO>> ObterClientesParaGrid(int pagina, int tamanhoPagina, string? termoPesquisa)
        {
            try
            {
                var consulta = await _repo.GetClientesForGrid(pagina, tamanhoPagina, termoPesquisa);
                return _mapper.Map<IEnumerable<VisualizarClientesDTO>>(consulta);
            }
            catch (Exception ex)
            {
                throw new Exception($"Erro ao obter clientes para grid: {ex.Message}");
            }
        }

        public async Task<int> GetTotalClientes(string? termoPesquisa)
        {
            try
            {
                return await _repo.GetTotalClientes(termoPesquisa);
            }
            catch (Exception ex)
            {
                throw new Exception($"Erro ao obter total de clientes: {ex.Message}");
            }

        }

        public Task<VisualizarClientesDTO> ObterClienteUnico(int id)
        {
            try
            {
                var consulta = _repo.GetById(id);
                return Task.FromResult(_mapper.Map<VisualizarClientesDTO>(consulta.Result));
            }
            catch (Exception ex)
            {
                throw new Exception($"Erro ao obter cliente: {ex.Message}");
            }
        }

        public Task<bool> AtualizarCliente(CadastrarClientesDTO request)
        {
            request.NomeCliente = request.NomeCliente?.Trim();
            if (request.Telefone is not null) request.Telefone = StringHelpers.SomenteNumeros(request.Telefone);
            var updateRequest = _mapper.Map<Clientes>(request);
            updateRequest.DT_Cadastro = DateTime.Now;
            try
            {
                var retorno = _repo.UpdateCliente(updateRequest);
                return Task.FromResult(retorno.Result);
            }
            catch (Exception ex)
            {
                throw new Exception($"Erro ao atualizar cliente: {ex.Message}");
            }
        }

        public async Task<(int veiculosCount, int servicosCount)> ObterContagemParaExclusao(int id)
        {
            try
            {
                return await _repo.ObterContagemParaExclusao(id);
            }
            catch (Exception ex)
            {
                throw new Exception($"Erro ao obter contagem: {ex.Message}");
            }
        }

        public async Task ExcluirCliente(int id)
        {
            try
            {
                await _repo.ExcluirCliente(id);
            }
            catch (Exception ex)
            {
                throw new Exception($"Erro ao excluir cliente: {ex.Message}");
            }
        }
    }
}
