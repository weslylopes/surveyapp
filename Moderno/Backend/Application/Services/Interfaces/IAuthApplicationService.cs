using Moderno.Backend.Application.DTOs;

namespace Moderno.Backend.Application.Services.Interfaces;

public interface IAuthApplicationService
{
    Task<LoginResultDto?> LoginAsync(LoginRequestDto request, CancellationToken cancellationToken = default);
}
