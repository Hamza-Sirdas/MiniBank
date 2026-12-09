
using MiniBank.Domain.Entities;
using MiniBank.Domain.Enums;

namespace MiniBank.Application.Interface;

public interface IAccountService
{
    Task<Guid> CreateAccountAsync(
        string userId,
        Currency currency);

    Task<List<Account>> GetAccountsAsync(string userId);
}
