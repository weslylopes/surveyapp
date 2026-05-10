using System.Globalization;
using Microsoft.EntityFrameworkCore;
using Moderno.Backend.Application.DTOs;
using Moderno.Backend.Application.Services.Interfaces;
using Moderno.Backend.Domain.Entities;
using Moderno.Backend.Domain.Persistence;

namespace Moderno.Backend.Application.Services;

public class ManagementApplicationService(AppDbContext context) : IManagementApplicationService
{
    public async Task<ClienteDto?> ObterClientePorIdAsync(int idCliente, CancellationToken cancellationToken = default)
    {
        var entity = await context.Clientes
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.IdCliente == idCliente, cancellationToken);

        return entity is null ? null : MapClienteDto(entity);
    }

    public async Task<List<ClienteDto>> ListarClientesAsync(CancellationToken cancellationToken = default)
    {
        var items = await context.Clientes
            .AsNoTracking()
            .OrderBy(x => x.NomeFantasia)
            .ToListAsync(cancellationToken);

        return items.Select(MapClienteDto).ToList();
    }

    public async Task<FilialDto?> ObterFilialPorIdAsync(int idFilial, CancellationToken cancellationToken = default)
    {
        var entity = await context.Filiais
            .AsNoTracking()
            .Include(x => x.Cliente)
            .FirstOrDefaultAsync(x => x.IdFilial == idFilial, cancellationToken);

        return entity is null ? null : MapFilialDto(entity);
    }

    public async Task<List<FilialDto>> ListarFiliaisPorClienteAsync(int idCliente, CancellationToken cancellationToken = default)
    {
        var items = await context.Filiais
            .AsNoTracking()
            .Include(x => x.Cliente)
            .Where(x => x.IdCliente == idCliente)
            .OrderBy(x => x.NomeFantasia)
            .ToListAsync(cancellationToken);

        return items.Select(MapFilialDto).ToList();
    }

    public async Task<int> UpsertClienteAsync(ClienteUpsertDto dto, CancellationToken cancellationToken = default)
    {
        ValidateCliente(dto);
        var isUpdate = dto.IdCliente != 0;

        Cliente entity;
        if (isUpdate)
        {
            entity = await context.Clientes.FirstAsync(x => x.IdCliente == dto.IdCliente, cancellationToken);
            MapCliente(dto, entity);
        }
        else
        {
            if (string.IsNullOrWhiteSpace(dto.Senha))
            {
                throw new Exception("CAMPO: SENHA, NÃO PODE SER VAZIO!");
            }

            entity = new Cliente();
            MapCliente(dto, entity);
            await context.Clientes.AddAsync(entity, cancellationToken);
        }

        await context.SaveChangesAsync(cancellationToken);

        await UpsertLoginAsync(
            entity.IdCliente,
            null,
            entity.Login,
            entity.Senha,
            "MATRIZ",
            isUpdate,
            cancellationToken);

        return entity.IdCliente;
    }

    public async Task<int> UpsertFilialAsync(FilialUpsertDto dto, CancellationToken cancellationToken = default)
    {
        ValidateFilial(dto);
        var isUpdate = dto.IdFilial != 0;

        Filial entity;
        if (isUpdate)
        {
            entity = await context.Filiais.FirstAsync(x => x.IdFilial == dto.IdFilial, cancellationToken);
            MapFilial(dto, entity);
        }
        else
        {
            if (string.IsNullOrWhiteSpace(dto.Senha))
            {
                throw new Exception("CAMPO: SENHA, NÃO PODE SER VAZIO!");
            }

            entity = new Filial();
            MapFilial(dto, entity);
            await context.Filiais.AddAsync(entity, cancellationToken);
        }

        await context.SaveChangesAsync(cancellationToken);

        await UpsertLoginAsync(
            entity.IdCliente,
            entity.IdFilial,
            dto.Login,
            dto.Senha,
            "FILIAL",
            isUpdate,
            cancellationToken);

        return entity.IdFilial;
    }

    public async Task AtualizarConfiguracaoMobileFilialAsync(FilialMobileConfigDto dto, CancellationToken cancellationToken = default)
    {
        var entity = await context.Filiais
            .Include(x => x.Cliente)
            .FirstOrDefaultAsync(x => x.IdFilial == dto.IdFilial, cancellationToken)
            ?? throw new Exception("FILIAL NÃO ENCONTRADA!");

        if (entity.Cliente is null || string.IsNullOrWhiteSpace(entity.Cliente.IpServidor))
        {
            throw new Exception("MATRIZ NÃO POSSUI ENDEREÇO IP DA API MOBILE!");
        }

        if (string.IsNullOrWhiteSpace(dto.Fonte))
        {
            throw new Exception("CAMPO: Fonte, NÃO PODE SER VAZIO!");
        }

        entity.Fonte = dto.Fonte;
        entity.LoopImport = dto.LoopImport.ToString().ToLowerInvariant();
        entity.LoopExport = dto.LoopExport.ToString().ToLowerInvariant();
        entity.TimeImport = dto.LoopImport ? dto.TimeImport : "0";
        entity.TimeExport = dto.LoopExport ? dto.TimeExport : "0";

        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task<int> UpsertFuncionarioAsync(FuncionarioUpsertDto dto, CancellationToken cancellationToken = default)
    {
        ValidateFuncionario(dto);
        var entity = dto.IdFuncionario == 0
            ? new Funcionario()
            : await context.Funcionarios.FirstAsync(x => x.IdFuncionario == dto.IdFuncionario, cancellationToken);

        entity.IdCliente = dto.IdCliente;
        entity.IdFilial = dto.IdFilial;
        entity.Nome = dto.Nome;
        entity.Sobrenome = dto.Sobrenome;
        entity.Profissao = dto.Profissao;
        entity.Endereco = dto.Endereco;
        entity.Bairro = dto.Bairro;
        entity.Cidade = dto.Cidade;
        entity.Rg = dto.Rg;
        entity.Cpf = dto.Cpf;
        entity.DataNascimento = dto.DataNascimento;
        entity.Foto = dto.Foto;
        entity.Estado = dto.Estado;
        entity.Funcao = dto.Funcao;
        entity.HoraEntrada = dto.HoraEntrada;
        entity.HoraSaida = dto.HoraSaida;
        entity.Status = dto.Status;
        entity.Deletado = false;
        entity.ImgText = NormalizeImgText(dto.ImgText);

        if (dto.IdFuncionario == 0)
        {
            await context.Funcionarios.AddAsync(entity, cancellationToken);
        }

        await context.SaveChangesAsync(cancellationToken);
        return entity.IdFuncionario;
    }

    public async Task<FuncionarioDto?> ObterFuncionarioPorIdAsync(int idFuncionario, CancellationToken cancellationToken = default)
    {
        var entity = await context.Funcionarios
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.IdFuncionario == idFuncionario, cancellationToken);

        return entity is null ? null : MapFuncionarioDto(entity);
    }

    public async Task<List<FuncionarioDto>> BuscarFuncionariosPorNomeAsync(int idFilial, string? nome, CancellationToken cancellationToken = default)
    {
        var query = context.Funcionarios
            .AsNoTracking()
            .Where(x => x.IdFilial == idFilial && !x.Deletado);

        if (!string.IsNullOrWhiteSpace(nome))
        {
            var termo = $"%{nome.Trim()}%";
            query = query.Where(x => EF.Functions.Like(x.Nome ?? string.Empty, termo));
        }

        var items = await query
            .OrderBy(x => x.Nome)
            .ThenBy(x => x.Sobrenome)
            .ToListAsync(cancellationToken);

        return items.Select(MapFuncionarioDto).ToList();
    }

    public async Task InativarFuncionarioAsync(int idFuncionario, CancellationToken cancellationToken = default)
    {
        var entity = await context.Funcionarios
            .FirstOrDefaultAsync(x => x.IdFuncionario == idFuncionario, cancellationToken)
            ?? throw new Exception("FUNCIONÁRIO NÃO ENCONTRADO!");

        entity.Deletado = true;
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task<int> UpsertPessoaAsync(PessoaUpsertDto dto, CancellationToken cancellationToken = default)
    {
        ValidatePessoa(dto);
        var entity = dto.IdPessoa == 0
            ? new Funcionario()
            : await context.Funcionarios.FirstAsync(x => x.Id == dto.IdPessoa, cancellationToken);

        entity.IdCliente = dto.IdCliente;
        entity.IdFilial = dto.IdFilial;
        entity.Nome = dto.Nome;
        entity.Sobrenome = dto.Sobrenome;
        entity.Profissao = dto.Profissao;
        entity.Endereco = dto.Endereco;
        entity.Bairro = dto.Bairro;
        entity.Cidade = dto.Cidade;
        entity.Rg = dto.Rg;
        entity.Cpf = dto.Cpf;
        entity.DataNascimento = dto.DataNascimento;
        entity.Foto = dto.Foto;
        entity.Estado = dto.Estado;
        entity.IdTipo = dto.IdTipo;
        entity.HoraEntrada = dto.HoraEntrada;
        entity.HoraSaida = dto.HoraSaida;
        entity.Status = dto.Status;
        entity.Deletado = false;
        entity.ImgText = NormalizeImgText(dto.ImgText);

        if (dto.IdPessoa == 0)
        {
            await context.Funcionarios.AddAsync(entity, cancellationToken);
        }

        await context.SaveChangesAsync(cancellationToken);
        return entity.Id;
    }

    public async Task<PessoaDto?> ObterPessoaPorIdAsync(int idPessoa, CancellationToken cancellationToken = default)
    {
        var entity = await context.Funcionarios
            .AsNoTracking()
            .Include(x => x.Tipo)
            .FirstOrDefaultAsync(x => x.Id == idPessoa, cancellationToken);

        return entity is null ? null : MapPessoaDto(entity);
    }

    public async Task<List<PessoaDto>> BuscarPessoasPorNomeAsync(int idFilial, string? nome, CancellationToken cancellationToken = default)
    {
        var query = context.Funcionarios
            .AsNoTracking()
            .Include(x => x.Tipo)
            .Where(x => x.IdFilial == idFilial && !x.Deletado);

        if (!string.IsNullOrWhiteSpace(nome))
        {
            var termo = $"%{nome.Trim()}%";
            query = query.Where(x => EF.Functions.Like(x.Nome ?? string.Empty, termo));
        }

        var items = await query
            .OrderBy(x => x.Nome)
            .ThenBy(x => x.Sobrenome)
            .ToListAsync(cancellationToken);

        return items.Select(MapPessoaDto).ToList();
    }

    public Task InativarPessoaAsync(int idPessoa, CancellationToken cancellationToken = default)
        => InativarFuncionarioAsync(idPessoa, cancellationToken);

    public async Task<int> UpsertFuncaoAsync(FuncaoUpsertDto dto, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(dto.Nome))
        {
            throw new Exception("CAMPO: FUNÇÃO, NÃO PODE SER VAZIO!");
        }

        var entity = dto.IdFuncao == 0
            ? new Funcao()
            : await context.Funcoes.FirstAsync(x => x.IdFuncao == dto.IdFuncao, cancellationToken);

        entity.IdCliente = dto.IdCliente;
        entity.IdFilial = dto.IdFilial;
        entity.Nome = dto.Nome;
        entity.Inativo = dto.Inativo;

        if (dto.IdFuncao == 0)
        {
            await context.Funcoes.AddAsync(entity, cancellationToken);
        }

        await context.SaveChangesAsync(cancellationToken);
        return entity.IdFuncao;
    }

    public async Task<List<FuncaoDto>> ListarFuncoesFilialAsync(int idFilial, bool somenteAtivas, CancellationToken cancellationToken = default)
    {
        var query = context.Funcoes
            .AsNoTracking()
            .Where(x => x.IdFilial == idFilial);

        if (somenteAtivas)
        {
            query = query.Where(x => !x.Inativo);
        }

        var items = await query
            .OrderBy(x => x.Nome)
            .ToListAsync(cancellationToken);

        return items.Select(x => new FuncaoDto(x.IdFuncao, x.IdCliente, x.IdFilial, x.Nome, x.Inativo)).ToList();
    }

    public async Task InativarFuncaoAsync(int idFuncao, CancellationToken cancellationToken = default)
    {
        var entity = await context.Funcoes
            .FirstOrDefaultAsync(x => x.IdFuncao == idFuncao, cancellationToken)
            ?? throw new Exception("FUNÇÃO NÃO ENCONTRADA!");

        entity.Inativo = true;
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task<int> UpsertTipoAsync(TipoUpsertDto dto, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(dto.Nome))
        {
            throw new Exception("CAMPO: TIPO, NÃO PODE SER VAZIO!");
        }

        var entity = dto.IdTipo == 0
            ? new Funcao()
            : await context.Funcoes.FirstAsync(x => x.Id == dto.IdTipo, cancellationToken);

        entity.IdCliente = dto.IdCliente;
        entity.IdFilial = dto.IdFilial;
        entity.Nome = dto.Nome;
        entity.Contexto = string.IsNullOrWhiteSpace(dto.Contexto) ? "Ambos" : dto.Contexto;
        entity.Ativo = dto.Ativo;

        if (dto.IdTipo == 0)
        {
            await context.Funcoes.AddAsync(entity, cancellationToken);
        }

        await context.SaveChangesAsync(cancellationToken);
        return entity.Id;
    }

    public async Task<List<TipoDto>> ListarTiposFilialAsync(int idFilial, string? contexto, bool somenteAtivos, CancellationToken cancellationToken = default)
    {
        var query = context.Funcoes
            .AsNoTracking()
            .Where(x => x.IdFilial == idFilial);

        if (somenteAtivos)
        {
            query = query.Where(x => x.Ativo);
        }

        if (!string.IsNullOrWhiteSpace(contexto))
        {
            query = query.Where(x => x.Contexto == contexto || x.Contexto == "Ambos");
        }

        var items = await query.OrderBy(x => x.Nome).ToListAsync(cancellationToken);

        return items.Select(x => new TipoDto(x.Id, x.IdCliente, x.IdFilial, x.Nome, x.Contexto, x.Ativo)).ToList();
    }

    public async Task InativarTipoAsync(int idTipo, CancellationToken cancellationToken = default)
    {
        var entity = await context.Funcoes
            .FirstOrDefaultAsync(x => x.Id == idTipo, cancellationToken)
            ?? throw new Exception("TIPO NÃO ENCONTRADO!");

        entity.Ativo = false;
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task<int> UpsertPerguntaAsync(PerguntaUpsertDto dto, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(dto.Descricao))
        {
            throw new Exception("CAMPO: DESCRIÇÃO, NÃO PODE SER VAZIO!");
        }

        var entity = dto.IdPergunta == 0
            ? new Pergunta()
            : await context.Perguntas.FirstAsync(x => x.IdPergunta == dto.IdPergunta, cancellationToken);

        entity.IdFilial = dto.IdFilial;
        entity.Html = dto.Html;
        entity.Descricao = dto.Descricao;

        if (dto.IdPergunta == 0)
        {
            await context.Perguntas.AddAsync(entity, cancellationToken);
        }

        await context.SaveChangesAsync(cancellationToken);
        return entity.IdPergunta;
    }

    public async Task<List<PerguntaDto>> ListarPerguntasFilialAsync(int idFilial, CancellationToken cancellationToken = default)
    {
        var items = await context.Perguntas
            .AsNoTracking()
            .Where(x => x.IdFilial == idFilial)
            .OrderBy(x => x.IdPergunta)
            .ToListAsync(cancellationToken);

        return items.Select(x => new PerguntaDto(x.IdPergunta, x.IdFilial, x.Html, x.Descricao)).ToList();
    }

    public async Task RemoverPerguntaAsync(int idPergunta, CancellationToken cancellationToken = default)
    {
        var entity = await context.Perguntas
            .FirstOrDefaultAsync(x => x.IdPergunta == idPergunta, cancellationToken)
            ?? throw new Exception("PERGUNTA NÃO ENCONTRADA!");

        context.Perguntas.Remove(entity);

        try
        {
            await context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            throw new Exception("NÃO FOI POSSIVEL EXCLUIR A PERGUNTA! ERRO: FOREKAY");
        }
    }

    public async Task<int> UpsertOrdemAsync(OrdemUpsertDto dto, CancellationToken cancellationToken = default)
    {
        var entity = dto.IdOrdem == 0
            ? new Ordem()
            : await context.Ordens.FirstAsync(x => x.IdOrdem == dto.IdOrdem, cancellationToken);

        entity.IdFilial = dto.IdFilial;
        entity.IdPergunta = dto.IdPergunta;
        entity.Definicao = dto.Definicao;
        entity.Sequencia = dto.Sequencia;
        entity.TipoAvalia = dto.TipoAvalia;
        entity.Objeto = dto.Objeto;

        if (dto.IdOrdem == 0)
        {
            await context.Ordens.AddAsync(entity, cancellationToken);
        }

        await context.SaveChangesAsync(cancellationToken);
        return entity.IdOrdem;
    }

    public async Task<List<OrdemGridItemDto>> ListarOrdensGridFilialAsync(int idFilial, CancellationToken cancellationToken = default)
    {
        var items = await context.Ordens
            .AsNoTracking()
            .Include(x => x.Pergunta)
            .Where(x => x.IdFilial == idFilial)
            .OrderBy(x => x.Sequencia)
            .ToListAsync(cancellationToken);

        return items.Select(x => new OrdemGridItemDto(
            x.IdOrdem,
            x.IdPergunta,
            x.Sequencia,
            x.Definicao,
            x.Pergunta?.Descricao,
            x.Objeto,
            x.TipoAvalia)).ToList();
    }

    public async Task RemoverOrdemAsync(int idOrdem, CancellationToken cancellationToken = default)
    {
        var entity = await context.Ordens
            .FirstOrDefaultAsync(x => x.IdOrdem == idOrdem, cancellationToken)
            ?? throw new Exception("ORDEM NÃO ENCONTRADA!");

        context.Ordens.Remove(entity);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task<int> CreatePromocaoAsync(PromocaoCreateDto dto, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(dto.Telefone))
        {
            throw new Exception("CAMPO: Telefone, NÃO PODE SER VAZIO!");
        }

        if (!DateTime.TryParse(dto.Data.ToString(CultureInfo.InvariantCulture), out _))
        {
            throw new Exception("CAMPO: DATA É INVÁLIDO!");
        }

        var entity = new Promocao
        {
            IdCliente = dto.IdCliente,
            IdFilial = dto.IdFilial,
            Telefone = dto.Telefone,
            Data = dto.Data
        };

        await context.Promocoes.AddAsync(entity, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
        return entity.IdPromocao;
    }

    public async Task<LoginCreatedDto> CriarLoginAvaliacaoAsync(LoginAvaliacaoCreateDto dto, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(dto.Login))
        {
            throw new Exception("INFORME O NOME DE LOGIN!");
        }

        if (string.IsNullOrWhiteSpace(dto.Senha))
        {
            throw new Exception("INFORME A SENHA!");
        }

        if (!string.Equals(dto.Senha, dto.ConfirmarSenha, StringComparison.Ordinal))
        {
            throw new Exception("SENHA NÃO CONFERE!");
        }

        var loginNormalizado = dto.Login.Trim().ToUpperInvariant();
        var existe = await context.Logins
            .AsNoTracking()
            .AnyAsync(x => x.LoginNome == loginNormalizado, cancellationToken);

        if (existe)
        {
            throw new Exception("ESTE NOME DE USUÁRIO JÁ EXISTE!");
        }

        var entity = new MLogin
        {
            LoginNome = loginNormalizado,
            Senha = dto.Senha,
            TipoAcesso = "AVALIACAO",
            IdFilial = dto.IdFilial,
            IdCliente = dto.IdCliente,
            IdAvalia = 0
        };

        await context.Logins.AddAsync(entity, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);

        return new LoginCreatedDto(entity.IdLogin, entity.LoginNome ?? string.Empty, entity.TipoAcesso ?? "AVALIACAO", entity.IdFilial, entity.IdCliente);
    }

    public async Task<int> UpsertSorteioAsync(SorteioUpsertDto dto, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(dto.Titulo))
        {
            throw new Exception("CAMPO: TITULO, NÃO PODE SER VAZIO!");
        }

        var entity = dto.Id == 0
            ? new Sorteio { DataCriacao = DateTime.UtcNow }
            : await context.Sorteios.FirstAsync(x => x.Id == dto.Id, cancellationToken);

        entity.IdCliente = dto.IdCliente;
        entity.IdFilial = dto.IdFilial;
        entity.Titulo = dto.Titulo;
        entity.Descricao = dto.Descricao;
        entity.Imagem = dto.Imagem;
        entity.LabelCampo = dto.LabelCampo;
        entity.TipoCampo = dto.TipoCampo;
        entity.Ativo = dto.Ativo;

        if (dto.Id == 0)
        {
            await context.Sorteios.AddAsync(entity, cancellationToken);
        }

        await context.SaveChangesAsync(cancellationToken);
        return entity.Id;
    }

    public async Task<SorteioDto?> ObterSorteioPorIdAsync(int idSorteio, CancellationToken cancellationToken = default)
    {
        var item = await context.Sorteios
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == idSorteio, cancellationToken);

        return item is null ? null : new SorteioDto(item.Id, item.IdFilial, item.IdCliente, item.Titulo, item.Descricao, item.Imagem, item.LabelCampo, item.TipoCampo, item.Ativo, item.DataCriacao);
    }

    public async Task<List<SorteioDto>> ListarSorteiosAsync(int idFilial, CancellationToken cancellationToken = default)
    {
        var items = await context.Sorteios
            .AsNoTracking()
            .Where(x => x.IdFilial == idFilial)
            .OrderByDescending(x => x.DataCriacao)
            .ToListAsync(cancellationToken);

        return items.Select(item => new SorteioDto(item.Id, item.IdFilial, item.IdCliente, item.Titulo, item.Descricao, item.Imagem, item.LabelCampo, item.TipoCampo, item.Ativo, item.DataCriacao)).ToList();
    }

    public async Task RemoverSorteioAsync(int idSorteio, CancellationToken cancellationToken = default)
    {
        var entity = await context.Sorteios
            .FirstOrDefaultAsync(x => x.Id == idSorteio, cancellationToken)
            ?? throw new Exception("SORTEIO NÃO ENCONTRADO!");

        context.Sorteios.Remove(entity);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task<List<ParticipanteSorteioDto>> ListarParticipantesSorteioFilialAsync(int idFilial, CancellationToken cancellationToken = default)
    {
        var items = await context.ParticipantesSorteio
            .AsNoTracking()
            .Where(x => x.IdFilial == idFilial)
            .OrderByDescending(x => x.DataParticipacao)
            .ToListAsync(cancellationToken);

        return items.Select(MapParticipanteSorteioDto).ToList();
    }

    public async Task<List<ParticipanteSorteioDto>> ListarParticipantesSorteioClienteAsync(int idCliente, CancellationToken cancellationToken = default)
    {
        var items = await context.ParticipantesSorteio
            .AsNoTracking()
            .Include(x => x.Sorteio)
            .Where(x => x.Sorteio != null && x.Sorteio.IdCliente == idCliente)
            .OrderByDescending(x => x.DataParticipacao)
            .ToListAsync(cancellationToken);

        return items.Select(MapParticipanteSorteioDto).ToList();
    }

    public Task<List<Funcionario>> ListarFuncionariosFilialAsync(int idFilial, CancellationToken cancellationToken = default)
        => context.Funcionarios
            .AsNoTracking()
            .Where(x => x.IdFilial == idFilial && !x.Deletado)
            .ToListAsync(cancellationToken);

    public async Task<List<Funcionario>> ListarFuncionariosFilialHoraAsync(int idFilial, CancellationToken cancellationToken = default)
    {
        var lista = await context.Funcionarios
            .AsNoTracking()
            .Where(x => x.IdFilial == idFilial && !x.Deletado && x.Status == "ATIVO")
            .ToListAsync(cancellationToken);

        return lista.Where(x => IsInsideWorkShift(x.HoraEntrada, x.HoraSaida)).ToList();
    }

    private async Task UpsertLoginAsync(
        int idCliente,
        int? idFilial,
        string? loginNome,
        string? senha,
        string tipoAcesso,
        bool alterar,
        CancellationToken cancellationToken)
    {
        MLogin? existente = null;

        if (alterar)
        {
            if (idFilial.HasValue)
            {
                // 1) Caminho esperado: login da filial (FILIAL) vinculado ao IdFilial.
                existente = await context.Logins
                    .FirstOrDefaultAsync(
                        x => x.IdFilial == idFilial && x.TipoAcesso == tipoAcesso,
                        cancellationToken);

                // 2) Compatibilidade legado: se não achou, tenta qualquer login não-avaliação da filial.
                if (existente is null)
                {
                    existente = await context.Logins
                        .FirstOrDefaultAsync(
                            x => x.IdFilial == idFilial && x.TipoAcesso != "AVALIACAO",
                            cancellationToken);
                }
            }
            else
            {
                existente = await context.Logins.FirstOrDefaultAsync(
                    x => x.TipoAcesso == tipoAcesso && x.IdCliente == idCliente && x.IdFilial == null,
                    cancellationToken);
            }
        }

        var loginEfetivo = string.IsNullOrWhiteSpace(loginNome) ? existente?.LoginNome : loginNome;
        if (string.IsNullOrWhiteSpace(loginEfetivo))
        {
            throw new Exception("CAMPO: lOGIN, NÃO PODE SER VAZIO!");
        }

        var queryDuplicado = context.Logins.Where(x => x.LoginNome == loginEfetivo);

        if (alterar)
        {
            if (existente is not null)
            {
                // Edição com registro encontrado: ignora o próprio login pela PK.
                queryDuplicado = queryDuplicado.Where(x => x.IdLogin != existente.IdLogin);
            }
            else if (idFilial.HasValue)
            {
                // Edição de filial sem login vinculado encontrado: ignora pelo IdFilial.
                queryDuplicado = queryDuplicado.Where(x => x.IdFilial != idFilial);
            }
            else
            {
                // Edição de matriz sem login vinculado encontrado: ignora pelo vínculo de cliente.
                queryDuplicado = queryDuplicado.Where(
                    x => !(x.IdCliente == idCliente && x.IdFilial == null && x.TipoAcesso == tipoAcesso));
            }
        }

        var duplicado = await queryDuplicado.FirstOrDefaultAsync(cancellationToken);
        if (duplicado is not null)
        {
            throw new Exception("ESTE NOME DE USUÁRIO JÁ EXISTE!");
        }

        if (!alterar || existente is null)
        {
            var novo = new MLogin
            {
                IdCliente = idCliente,
                IdFilial = idFilial,
                LoginNome = loginEfetivo,
                Senha = senha,
                TipoAcesso = tipoAcesso,
                IdAvalia = 0
            };

            await context.Logins.AddAsync(novo, cancellationToken);
            await context.SaveChangesAsync(cancellationToken);
            return;
        }

        existente.IdCliente = idCliente;
        existente.IdFilial = idFilial;
        existente.TipoAcesso = tipoAcesso;
        existente.LoginNome = string.IsNullOrWhiteSpace(loginNome) ? existente.LoginNome : loginNome;
        existente.Senha = string.IsNullOrWhiteSpace(senha) ? existente.Senha : senha;
        await context.SaveChangesAsync(cancellationToken);
    }

    private static string? NormalizeImgText(string? imgText)
    {
        if (string.IsNullOrWhiteSpace(imgText))
        {
            return imgText;
        }

        if (!File.Exists(imgText))
        {
            return imgText;
        }

        var bytes = File.ReadAllBytes(imgText);
        return Convert.ToBase64String(bytes);
    }

    private static void ValidateCliente(ClienteUpsertDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.NomeFantasia)) throw new Exception("CAMPO: Nome Fantasia, NÃO PODE SER VAZIO!");
        if (string.IsNullOrWhiteSpace(dto.RazaoSocial)) throw new Exception("CAMPO: Razao Social, NÃO PODE SER VAZIO!");
        if (string.IsNullOrWhiteSpace(dto.RamoAtividade)) throw new Exception("CAMPO: Ramo de Atividade, NÃO PODE SER VAZIO!");
        if (string.IsNullOrWhiteSpace(dto.Rg)) throw new Exception("CAMPO: RG, NÃO PODE SER VAZIO!");
        if (string.IsNullOrWhiteSpace(dto.CpfCnpj)) throw new Exception("CAMPO: Cpf/Cnpj, NÃO PODE SER VAZIO!");
        if (string.IsNullOrWhiteSpace(dto.Endereco)) throw new Exception("CAMPO: ENDEREÇO, NÃO PODE SER VAZIO!");
        if (string.IsNullOrWhiteSpace(dto.Estado)) throw new Exception("CAMPO: ESTADO, NÃO PODE SER VAZIO!");
        if (string.IsNullOrWhiteSpace(dto.Cidade)) throw new Exception("CAMPO: CIDADE, NÃO PODE SER VAZIO!");
        if (string.IsNullOrWhiteSpace(dto.Bairro)) throw new Exception("CAMPO: BAIRRO, NÃO PODE SER VAZIO!");
        if (string.IsNullOrWhiteSpace(dto.Login)) throw new Exception("CAMPO: lOGIN, NÃO PODE SER VAZIO!");
        if (string.IsNullOrWhiteSpace(dto.IpServidor)) throw new Exception("CAMPO: Ip Servidor, NÃO PODE SER VAZIO!");
    }

    private static void ValidateFilial(FilialUpsertDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.NomeFantasia)) throw new Exception("CAMPO: Nome Fantasia, NÃO PODE SER VAZIO!");
        if (string.IsNullOrWhiteSpace(dto.RazaoSocial)) throw new Exception("CAMPO: Razao Social, NÃO PODE SER VAZIO!");
        if (string.IsNullOrWhiteSpace(dto.RamoAtividade)) throw new Exception("CAMPO: Ramo de Atividade, NÃO PODE SER VAZIO!");
        if (string.IsNullOrWhiteSpace(dto.Rg)) throw new Exception("CAMPO: RG, NÃO PODE SER VAZIO!");
        if (string.IsNullOrWhiteSpace(dto.CpfCnpj)) throw new Exception("CAMPO: Cpf/Cnpj, NÃO PODE SER VAZIO!");
        if (string.IsNullOrWhiteSpace(dto.Endereco)) throw new Exception("CAMPO: ENDEREÇO, NÃO PODE SER VAZIO!");
        if (string.IsNullOrWhiteSpace(dto.Estado)) throw new Exception("CAMPO: ESTADO, NÃO PODE SER VAZIO!");
        if (string.IsNullOrWhiteSpace(dto.Cidade)) throw new Exception("CAMPO: CIDADE, NÃO PODE SER VAZIO!");
        if (string.IsNullOrWhiteSpace(dto.Bairro)) throw new Exception("CAMPO: BAIRRO, NÃO PODE SER VAZIO!");
        if (dto.IdFilial == 0 && string.IsNullOrWhiteSpace(dto.Login)) throw new Exception("CAMPO: lOGIN, NÃO PODE SER VAZIO!");
    }

    private static void ValidateFuncionario(FuncionarioUpsertDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Nome)) throw new Exception("CAMPO: NOME, NÃO PODE SER VAZIO!");
        if (string.IsNullOrWhiteSpace(dto.Rg)) throw new Exception("CAMPO: RG, NÃO PODE SER VAZIO!");
        if (string.IsNullOrWhiteSpace(dto.Sobrenome)) throw new Exception("CAMPO: SOBRENOME, NÃO PODE SER VAZIO!");
        if (!DateTime.TryParse(dto.DataNascimento.ToString(CultureInfo.InvariantCulture), out _)) throw new Exception("CAMPO: DATA DE NASCIMENTO, INVÁLIDO!");
        if (string.IsNullOrWhiteSpace(dto.Cpf)) throw new Exception("CAMPO: CPF, NÃO PODE SER VAZIO!");
        if (string.IsNullOrWhiteSpace(dto.Endereco)) throw new Exception("CAMPO: ENDEREÇO, NÃO PODE SER VAZIO!");
        if (string.IsNullOrWhiteSpace(dto.Bairro)) throw new Exception("CAMPO: BAIRRO, NÃO PODE SER VAZIO!");
        if (string.IsNullOrWhiteSpace(dto.Cidade)) throw new Exception("CAMPO: CIDADE, NÃO PODE SER VAZIO!");
        if (string.IsNullOrWhiteSpace(dto.Estado)) throw new Exception("CAMPO: ESTADO, NÃO PODE SER VAZIO!");
        if (string.IsNullOrWhiteSpace(dto.Foto)) throw new Exception("CAMPO: FOTO, NÃO PODE SER VAZIO!");
        if (string.IsNullOrWhiteSpace(dto.Profissao)) throw new Exception("CAMPO: PROFISSÃO, NÃO PODE SER VAZIO!");
        if (string.IsNullOrWhiteSpace(dto.Funcao)) throw new Exception("CAMPO: Função, NÃO PODE SER VAZIO!");
        if (string.IsNullOrWhiteSpace(dto.HoraEntrada)) throw new Exception("CAMPO: HORA DE ENTRADA, NÃO PODE SER VAZIO!");
        if (string.IsNullOrWhiteSpace(dto.HoraSaida)) throw new Exception("CAMPO: HORA DE SAIDA, NÃO PODE SER VAZIO!");
        if (string.IsNullOrWhiteSpace(dto.Status)) throw new Exception("CAMPO: Status, NÃO PODE SER VAZIO!");
    }

    private static void ValidatePessoa(PessoaUpsertDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Nome)) throw new Exception("CAMPO: NOME, NÃO PODE SER VAZIO!");
        if (string.IsNullOrWhiteSpace(dto.Rg)) throw new Exception("CAMPO: RG, NÃO PODE SER VAZIO!");
        if (string.IsNullOrWhiteSpace(dto.Sobrenome)) throw new Exception("CAMPO: SOBRENOME, NÃO PODE SER VAZIO!");
        if (!DateTime.TryParse(dto.DataNascimento.ToString(CultureInfo.InvariantCulture), out _)) throw new Exception("CAMPO: DATA DE NASCIMENTO, INVÁLIDO!");
        if (string.IsNullOrWhiteSpace(dto.Cpf)) throw new Exception("CAMPO: CPF, NÃO PODE SER VAZIO!");
        if (string.IsNullOrWhiteSpace(dto.Endereco)) throw new Exception("CAMPO: ENDEREÇO, NÃO PODE SER VAZIO!");
        if (string.IsNullOrWhiteSpace(dto.Bairro)) throw new Exception("CAMPO: BAIRRO, NÃO PODE SER VAZIO!");
        if (string.IsNullOrWhiteSpace(dto.Cidade)) throw new Exception("CAMPO: CIDADE, NÃO PODE SER VAZIO!");
        if (string.IsNullOrWhiteSpace(dto.Estado)) throw new Exception("CAMPO: ESTADO, NÃO PODE SER VAZIO!");
        if (string.IsNullOrWhiteSpace(dto.Foto)) throw new Exception("CAMPO: FOTO, NÃO PODE SER VAZIO!");
        if (string.IsNullOrWhiteSpace(dto.Profissao)) throw new Exception("CAMPO: PROFISSÃO, NÃO PODE SER VAZIO!");
        if (string.IsNullOrWhiteSpace(dto.HoraEntrada)) throw new Exception("CAMPO: HORA DE ENTRADA, NÃO PODE SER VAZIO!");
        if (string.IsNullOrWhiteSpace(dto.HoraSaida)) throw new Exception("CAMPO: HORA DE SAIDA, NÃO PODE SER VAZIO!");
        if (string.IsNullOrWhiteSpace(dto.Status)) throw new Exception("CAMPO: Status, NÃO PODE SER VAZIO!");
    }

    private static void MapCliente(ClienteUpsertDto dto, Cliente entity)
    {
        entity.RazaoSocial = dto.RazaoSocial;
        entity.NomeFantasia = dto.NomeFantasia;
        entity.RamoAtividade = dto.RamoAtividade;
        entity.Endereco = dto.Endereco;
        entity.Bairro = dto.Bairro;
        entity.Cidade = dto.Cidade;
        entity.Login = dto.Login;
        entity.Senha = dto.Senha;
        entity.Rg = dto.Rg;
        entity.CpfCnpj = dto.CpfCnpj;
        entity.DataCadastro = dto.DataCadastro;
        entity.Status = dto.Status;
        entity.Foto = dto.Foto;
        entity.IpServidor = dto.IpServidor;
        entity.Porta = dto.Porta;
    }

    private static void MapFilial(FilialUpsertDto dto, Filial entity)
    {
        entity.IdCliente = dto.IdCliente;
        entity.RazaoSocial = dto.RazaoSocial;
        entity.NomeFantasia = dto.NomeFantasia;
        entity.RamoAtividade = dto.RamoAtividade;
        entity.Endereco = dto.Endereco;
        entity.Bairro = dto.Bairro;
        entity.Cidade = dto.Cidade;
        entity.Rg = dto.Rg;
        entity.CpfCnpj = dto.CpfCnpj;
        entity.DataCadastro = dto.DataCadastro;
        entity.Status = dto.Status;
        entity.Numero = dto.Numero;
        entity.Estado = dto.Estado;
        entity.Fonte = dto.Fonte;
        entity.LoopImport = dto.LoopImport;
        entity.LoopExport = dto.LoopExport;
        entity.TimeImport = dto.TimeImport;
        entity.TimeExport = dto.TimeExport;
        entity.Terminal = dto.Terminal;
    }

    private static bool IsInsideWorkShift(string? horaEntrada, string? horaSaida)
    {
        if (!TryParseHora(horaEntrada, out var entrada) || !TryParseHora(horaSaida, out var saida))
        {
            return true;
        }

        var agora = int.Parse(DateTime.Now.ToString("HHmm", CultureInfo.InvariantCulture), CultureInfo.InvariantCulture);
        return agora >= entrada && agora <= saida;
    }

    private static bool TryParseHora(string? valor, out int hora)
    {
        hora = 0;
        if (string.IsNullOrWhiteSpace(valor))
        {
            return false;
        }

        var normalizado = valor.Replace(":", string.Empty).Trim();
        return int.TryParse(normalizado, NumberStyles.Integer, CultureInfo.InvariantCulture, out hora);
    }

    private static ClienteDto MapClienteDto(Cliente entity)
        => new(
            entity.IdCliente,
            entity.RazaoSocial,
            entity.NomeFantasia,
            entity.RamoAtividade,
            entity.Endereco,
            entity.Bairro,
            entity.Cidade,
            entity.Login,
            entity.Rg,
            entity.CpfCnpj,
            entity.DataCadastro,
            entity.Status,
            entity.Foto,
            null,
            entity.IpServidor,
            entity.Porta);

    private static FilialDto MapFilialDto(Filial entity)
        => new(
            entity.IdFilial,
            entity.IdCliente,
            entity.RazaoSocial,
            entity.NomeFantasia,
            entity.RamoAtividade,
            entity.Endereco,
            entity.Bairro,
            entity.Cidade,
            entity.Rg,
            entity.CpfCnpj,
            entity.DataCadastro,
            entity.Status,
            entity.Numero,
            entity.Estado,
            entity.Fonte,
            entity.LoopImport,
            entity.LoopExport,
            entity.TimeImport,
            entity.TimeExport,
            entity.Terminal,
            entity.Cliente?.IpServidor,
            entity.Cliente?.Porta);

    private static FuncionarioDto MapFuncionarioDto(Funcionario x)
        => new(
            x.IdFuncionario,
            x.IdCliente,
            x.IdFilial,
            x.Nome,
            x.Sobrenome,
            x.Profissao,
            x.Endereco,
            x.Bairro,
            x.Cidade,
            x.Rg,
            x.Cpf,
            x.DataNascimento,
            x.Foto,
            x.Estado,
            x.Funcao,
            x.HoraEntrada,
            x.HoraSaida,
            x.ImgText,
            x.Status,
            x.Deletado);

    private static PessoaDto MapPessoaDto(Funcionario x)
        => new(
            x.Id,
            x.IdCliente,
            x.IdFilial,
            x.Nome,
            x.Sobrenome,
            x.Profissao,
            x.Endereco,
            x.Bairro,
            x.Cidade,
            x.Rg,
            x.Cpf,
            x.DataNascimento,
            x.Foto,
            x.Estado,
            x.IdTipo,
            x.Tipo?.Nome,
            x.HoraEntrada,
            x.HoraSaida,
            x.ImgText,
            x.Status,
            x.Deletado);

    private static ParticipanteSorteioDto MapParticipanteSorteioDto(ParticipanteSorteio x)
        => new(x.Id, x.IdSorteio, x.IdPesquisa, x.IdFilial, x.IdResultado, x.NumeroContribuinte, x.DataParticipacao);
}
