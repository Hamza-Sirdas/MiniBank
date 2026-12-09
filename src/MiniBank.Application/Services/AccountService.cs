
using MiniBank.Application.Interface;
using MiniBank.Domain.Entities;
using MiniBank.Domain.Enums;

namespace MiniBank.Application.Services;

public class AccountService : IAccountService
{
    private readonly IAccountRepository _accountRepository;

    public AccountService(IAccountRepository accountRepository)
    {
        _accountRepository = accountRepository;
    }

    public async Task<Guid> CreateAccountAsync(
        string userId,
        Currency currency)
    {
        if (string.IsNullOrWhiteSpace(userId))
            throw new ArgumentNullException(
                nameof(userId),
                "Kullanıcı kimliği boş olamaz.");

        if (!Enum.IsDefined(currency))
            throw new ArgumentOutOfRangeException(
                nameof(currency),
                "Geçersiz para birimi.");

        var account = new Account
        {
            UserId = userId,
            Currency = currency,
            AccountNumber = "TR" + Guid.NewGuid().ToString("N")[..24]
        };

        await _accountRepository.AddAsync(account);

        return account.Id;
    }

    public async Task<List<Account>> GetAccountsAsync(string userId)
    {
        if (string.IsNullOrWhiteSpace(userId))
            throw new ArgumentNullException(
                nameof(userId),
                "Kullanıcı kimliği boş olamaz.");

        return await _accountRepository.GetByUserIdAsync(userId);
    }
}
