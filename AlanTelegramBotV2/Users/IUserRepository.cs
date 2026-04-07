using AlanTelegramBotV2.Infrastructure.Domain.Users;

namespace AlanTelegramBotV2.Users;

public interface IUserRepository
{
    void Add(User user);
    void Update(User user);
    Task<User?> GetById(string id);
}