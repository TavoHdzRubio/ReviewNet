using System.Net;
using Mantenimiento.Application.Auth.DTOs;
using Mantenimiento.Application.Common.Exceptions;
using Mantenimiento.Application.Common.Interfaces;
using Mantenimiento.Application.Interfaces;
using Mantenimiento.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Mantenimiento.Application.Auth.UseCases;

public sealed class LoginUseCase : IRequestHandler<LoginCommand, LoginResponse>
{
    private readonly IAppDbContext _context;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtProvider _jwtProvider;
    public LoginUseCase(IAppDbContext context, IPasswordHasher passwordHasher, IJwtProvider jwtProvider)
    {
        _context = context;
        _passwordHasher = passwordHasher;
        _jwtProvider = jwtProvider;
    }

    public async Task<LoginResponse> Handle(LoginCommand request, CancellationToken ct = default)
    {
        User? user = await _context.User.AsNoTracking().Include(u => u.Profile).SingleOrDefaultAsync(u => u.Email == request.Email && u.DeletedAt == null && u.Active, ct);
        if (user == null)
        {
            throw new UnauthorizedAccessException("Credenciales invalidas");
        }
        if (!_passwordHasher.Verify(user.Password, request.Password))
        {
            throw new UnauthorizedAccessException("Credenciales invalidas");
        }
        string token = _jwtProvider.Generate(user);
        return new LoginResponse(
            token,
            request.Email,
            user.Profile?.Name ?? string.Empty
        );
    }
}