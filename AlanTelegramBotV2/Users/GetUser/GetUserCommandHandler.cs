using AlanTelegramBotV2.Infrastructure.Domain;
using AlanTelegramBotV2.Infrastructure.Domain.Users;
using MediatR;

namespace AlanTelegramBotV2.Users.GetUser;

public class GetUserCommandHandler(IUserRepository userRepository)
    : IRequestHandler<GetUserCommand, Result<User>>
{
    public async Task<Result<User>> Handle(GetUserCommand command, CancellationToken cancellationToken)
    {
        if (command is null || command.Id is null)
            return ResultBuilder.Failure<User>(new ArgumentNullException(nameof(command)));

        var user = await userRepository.GetById(command.Id).ConfigureAwait(false);

        if (user is null)
            return ResultBuilder.Failure<User>(new ArgumentException(nameof(user)));

        return ResultBuilder.Success(user);
    }
}