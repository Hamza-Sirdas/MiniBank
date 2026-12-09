
using MiniBank.Domain.Entities;

namespace MiniBank.Application.Interface;

public interface IAccountRepository
{
    Task AddAsync(Account account);

    Task<List<Account>> GetByUserIdAsync(string userId);
}

