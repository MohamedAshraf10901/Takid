using Takid.Core.Entities.Identity;

namespace Takid.Core.Services.Interfaces;

public interface ITokenService
{
    Task<string> CreateTokenAsync(AppUser user, string role);
}
