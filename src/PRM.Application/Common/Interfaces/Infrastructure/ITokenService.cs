using PRM.Domain.Entities;

namespace PRM.Application.Common.Interfaces.Infrastructure;

public interface ITokenService
{
    string GenerateToken(User user);
}
