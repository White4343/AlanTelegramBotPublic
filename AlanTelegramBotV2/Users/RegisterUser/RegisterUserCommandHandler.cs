using AlanTelegramBotV2.Data;
using AlanTelegramBotV2.Infrastructure.Domain;
using AlanTelegramBotV2.Infrastructure.Domain.Users;
using MediatR;

namespace AlanTelegramBotV2.Users.RegisterUser;

public class RegisterUserCommandHandler(IUserRepository userRepository, IUnitOfWork unitOfWork)
    : IRequestHandler<RegisterUserCommand, Result<Unit>>
{
    public async Task<Result<Unit>> Handle(RegisterUserCommand command, CancellationToken cancellationToken)
    {
        if (command is null)
            return ResultBuilder.Failure<Unit>(new ArgumentNullException(nameof(command)));

        var existingUser = await userRepository.GetById(command.Id).ConfigureAwait(false);

        if (existingUser != null)
            return ResultBuilder.Failure<Unit>(new InvalidOperationException("User already exists!"));

        var user = new User(command.Id, command.FullName, command.PhoneNumber);

        userRepository.Add(user);

        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        return ResultBuilder.Success(Unit.Value);
    }
}