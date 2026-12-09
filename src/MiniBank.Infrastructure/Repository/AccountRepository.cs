using Microsoft.EntityFrameworkCore;
using MiniBank.Application.Interface;
using MiniBank.Domain.Entities;
using MiniBank.Infrastructure.Persistence;


namespace MiniBank.Infrastructure.Repositories;

public class AccountRepository : IAccountRepository
{
    private readonly AppDbContext _context;

    public AccountRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Account account)
    {
        await _context.Accounts.AddAsync(account);
        await _context.SaveChangesAsync();

    }

    public async Task<List<Account>> GetByUserIdAsync(string userId)
    {
        return await _context.Accounts
            .AsNoTracking()
            .Where(a=> a.UserId == userId)
            .ToListAsync();
            
    }

}
