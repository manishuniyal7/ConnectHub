using ConnectHub.API.Data;
using ConnectHub.API.DTOs;
using Microsoft.EntityFrameworkCore;
using ConnectHub.API.Models;

namespace ConnectHub.API.Services;

public class AuthService : IAuthService
{
    private readonly AppDbContext _context;

    public AuthService(AppDbContext context)
    {
        _context = context;
    }

    public async Task RegisterAsync(RegisterRequest request)
    {
        // Business logic will come here
    }
}