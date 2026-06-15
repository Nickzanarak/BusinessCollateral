using BusinessCollateral.Api.Domain.Entities;

namespace BusinessCollateral.Api.Domain.Interfaces;

public interface ITokenService
{
    string CreateToken(User user);
}