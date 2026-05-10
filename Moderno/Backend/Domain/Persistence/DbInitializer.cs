using Moderno.Backend.Domain.Entities;

namespace Moderno.Backend.Domain.Persistence;

public static class DbInitializer
{
    public static void Initialize(AppDbContext context)
    {
        SeedTipoSteps(context);

        if (context.Clientes.Any())
        {
            return;
        }

        var cliente = new Cliente
        {
            RazaoSocial = "ALMEIDA&ALMEIDA LTDA",
            NomeFantasia = "LOJAO DO QUEIMA",
            RamoAtividade = "CONFECCOES",
            Endereco = "RUA SERGIPE",
            Bairro = "SETOR 1",
            Cidade = "ARIQUEMES",
            Login = "12",
            Senha = "RO",
            Rg = "123",
            CpfCnpj = "835.195.722-49",
            DataCadastro = new DateTime(2015, 4, 16),
            Status = "ATIVO",
            Foto = string.Empty,
            IpServidor = "192.168.1.50",
            Porta = "5555"
        };

        context.Clientes.Add(cliente);
        context.SaveChanges();
                

        var filial = new Filial
        {
            IdCliente = cliente.IdCliente,
            RazaoSocial = "ALMEIDA&ALMEIDA LTDA",
            NomeFantasia = "LOJAO DO QUEIMA ARIQUEMES - RO",
            RamoAtividade = "CONFECCOES",
            Endereco = "AV: JAMARI",
            Bairro = "SETOR 1",
            Cidade = "V1100023",
            Rg = "123",
            CpfCnpj = "835.195.722-49",
            DataCadastro = new DateTime(2015, 4, 16),
            Terminal = "1",
            Numero = "2323",
            Status = "ATIVO",
            Estado = "RO",
            Fonte = "h2",
            LoopImport = "true",
            LoopExport = "true",
            TimeImport = "30",
            TimeExport = "15"
        };

        context.Filiais.Add(filial);
        context.SaveChanges();

        var funcao = new Funcao
        {
            IdCliente = cliente.IdCliente,
            IdFilial = filial.IdFilial,
            Nome = "ATENDENTE",
            Contexto = "Pessoa",
            Ativo = true
        };

        context.Funcoes.Add(funcao);
        context.SaveChanges();

        var funcionario = new Funcionario
        {
            IdCliente = cliente.IdCliente,
            IdFilial = filial.IdFilial,
            IdTipo = funcao.Id,
            Nome = "JOAO",
            Sobrenome = "SILVA",
            Profissao = "ATENDENTE",
            Endereco = "RUA EXEMPLO",
            Bairro = "CENTRO",
            Cidade = "ARIQUEMES",
            Login = "joao",
            Senha = "123",
            Rg = "000000",
            Cpf = "000.000.000-00",
            DataNascimento = new DateTime(1990, 1, 1),
            Foto = string.Empty,
            Estado = "RO",
            HoraEntrada = "08:00",
            HoraSaida = "18:00",
            Deletado = false,
            ImgText = string.Empty,
            Status = "ATIVO"
        };

        var pergunta = new Pergunta
        {
            IdFilial = filial.IdFilial,
            IdTipoStep = 3,
            Html = string.Empty,
            Descricao = "Por qual de nossos funcionarios voce foi atendido?"
        };

        context.Funcionarios.Add(funcionario);
        context.Perguntas.Add(pergunta);
        context.SaveChanges();

        var ordem = new Ordem
        {
            Definicao = "Selecionar Funcionario",
            Sequencia = 2,
            IdFilial = filial.IdFilial,
            IdPergunta = pergunta.IdPergunta,
            TipoAvalia = "SimNao",
            Objeto = "Atendente"
        };

        var login = new MLogin
        {
            LoginNome = "lojaomatriz",
            Senha = "123",
            TipoAcesso = "MATRIZ",
            IdAvalia = 0,
            IdFilial = null,
            IdCliente = cliente.IdCliente
        };

        var principal = new Principal
        {
            IdCliente = cliente.IdCliente,
            IdFilial = filial.IdFilial,
            IdObjeto = funcionario.IdFuncionario,
            Data = new DateTime(2015, 3, 24, 16, 42, 36),
            Objeto = "Atendente",
            TipoPesquisa = "Humor",
            Nota = "4",
            Indicacao = "2"
        };

        var promocao = new Promocao
        {
            Telefone = "(69) 9208-0444",
            Data = new DateTime(2015, 3, 18, 18, 51, 28),
            IdFilial = filial.IdFilial,
            IdCliente = cliente.IdCliente
        };

        context.Ordens.Add(ordem);
        context.Logins.Add(login);
        context.Principais.Add(principal);
        context.Promocoes.Add(promocao);

        context.SaveChanges();
    }

    private static void SeedTipoSteps(AppDbContext context)
    {
        if (context.TipoSteps.Any())
        {
            return;
        }

        var items = new[]
        {
            new TipoStep { Codigo = "SelecaoPessoa", Label = "Selecionar Pessoa", RequereAvaliacao = true, RequereConfig = false, Ordem = 1, Ativo = true, Icone = "pi pi-user" },
            new TipoStep { Codigo = "SelecaoProduto", Label = "Selecionar Produto", RequereAvaliacao = true, RequereConfig = false, Ordem = 2, Ativo = true, Icone = "pi pi-box" },
            new TipoStep { Codigo = "SimNao", Label = "Pergunta Sim/Nao", RequereAvaliacao = false, RequereConfig = true, Ordem = 3, Ativo = true, Icone = "pi pi-check-circle" },
            new TipoStep { Codigo = "Humor", Label = "Avaliacao de Humor", RequereAvaliacao = false, RequereConfig = true, Ordem = 4, Ativo = true, Icone = "pi pi-face-smile" },
            new TipoStep { Codigo = "Estrelas", Label = "Avaliacao por Estrelas", RequereAvaliacao = false, RequereConfig = true, Ordem = 5, Ativo = true, Icone = "pi pi-star" },
            new TipoStep { Codigo = "Indicacao", Label = "Campo de Indicacao", RequereAvaliacao = false, RequereConfig = false, Ordem = 6, Ativo = true, Icone = "pi pi-comment" },
            new TipoStep { Codigo = "Sorteio", Label = "Sorteio/Promocao", RequereAvaliacao = false, RequereConfig = true, Ordem = 7, Ativo = true, Icone = "pi pi-ticket" }
        };

        context.TipoSteps.AddRange(items);
        context.SaveChanges();
    }
}
