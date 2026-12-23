using SmartCampus.Core.DTOs;
using SmartCampus.Core.Entities;

namespace SmartCampus.Core.Interfaces;

public interface ITokenService
{
    TokenResult CreateToken(User user);
}
