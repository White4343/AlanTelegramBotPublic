using AlanTelegramBotV2.Data;
using AlanTelegramBotV2.Infrastructure.Domain.Users;
using Microsoft.EntityFrameworkCore;

namespace AlanTelegramBotV2.Users;

public class UserRepository(ApplicationDbContext dbContext)
    : IUserRepository
{
    public void Add(User user)
    {
        dbContext.Users!.Add(user);
    }

    public void Update(User user)
    {
        dbContext.Users!.Update(user);
    }

    public async Task<User?> GetById(string id)
    {
        return await dbContext.Users!.FirstOrDefaultAsync(x => x.Id == id).ConfigureAwait(false);
    }
}