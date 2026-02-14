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
    public class ClientesService (IClientesRepository repo, IMapper map) : IClientesService
    {
        private readonly IClientesRepository _repo = repo;
        private readonly IMapper _mapper = map;
        public async Task AdicionarClientes(CadastrarClientesDTO dados)
        {
            try
            {
                dados.NomeCliente = dados.NomeCliente?.Trim();
                if(dados.Telefone is not null) dados.Telefone = StringHelpers.SomenteNumeros(dados.Telefone);
                var request = _mapper.Map<Clientes>(dados);
                request.DT_Cadastro = DateTime.Now;
                await _repo.Add(request);
            }
            catch (Exception ex)
            {
                throw new Exception($"Erro ao adicionar cliente: {ex.Message}");
            }
        }
    }
}
