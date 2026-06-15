using BusinessCollateral.Api.Application.DTOs;
using BusinessCollateral.Api.Domain.Interfaces;

namespace BusinessCollateral.Api.Application.UseCases;

public class AuthUseCases
{
    private readonly IAuthRepository _authRepository;
    private readonly ITokenService _tokenService;

    public AuthUseCases(IAuthRepository authRepository, ITokenService tokenService)
    {
        _authRepository = authRepository;
        _tokenService = tokenService;
    }

    public async Task<LoginResponse?> LoginAsync(LoginRequest request)
    {
        // 1. หา user จาก username
        var user = await _authRepository.GetByUsernameAsync(request.Username);

        // 2. ไม่เจอ user → login ไม่ผ่าน
        if (user == null)
            return null;

        // 3. เทียบ password กับ hash ใน DB
        bool passwordOk = BCrypt.Net.BCrypt.Verify(request.Password, user.Password);
        if (!passwordOk)
            return null;

        // 4. ผ่านแล้ว → สร้าง token
        var token = _tokenService.CreateToken(user);

        // 5. ประกอบ response
        return new LoginResponse
        {
            Token = token,
            UserId = user.Id,
            Username = user.Username,
            FullName = $"{user.First_Name} {user.Last_Name}".Trim()
        };
    }
}