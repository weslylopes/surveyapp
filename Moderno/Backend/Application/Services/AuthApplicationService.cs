using Microsoft.EntityFrameworkCore;
using Moderno.Backend.Application.DTOs;
using Moderno.Backend.Application.Services.Interfaces;
using Moderno.Backend.Domain.Persistence;

namespace Moderno.Backend.Application.Services;

public class AuthApplicationService(AppDbContext context) : IAuthApplicationService
{
    public async Task<LoginResultDto?> LoginAsync(LoginRequestDto request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Login))
        {
            throw new Exception("INFORME O NOME DE LOGIN!");
        }

        if (string.IsNullOrWhiteSpace(request.Senha))
        {
            throw new Exception("INFORME A SENHA!");
        }

        var login = await context.Logins
            .AsNoTracking()
            .FirstOrDefaultAsync(
                x => x.LoginNome == request.Login && x.Senha == request.Senha,
                cancellationToken);

        return login is null
            ? null
            : new LoginResultDto(login.IdLogin, login.TipoAcesso, login.IdFilial, login.IdCliente);
    }
}
