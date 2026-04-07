using AlanTelegramBotV2.Data;
using AlanTelegramBotV2.Infrastructure.Domain;
using MediatR;

namespace AlanTelegramBotV2.Users.UpdateUser;

public class UpdateUserCommandHandler(IUserRepository userRepository, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateUserCommand, Result<Unit>>
{
    public async Task<Result<Unit>> Handle(UpdateUserCommand command, CancellationToken cancellationToken)
    {
        if (command is null || command.Id is null)
            return ResultBuilder.Failure<Unit>(new ArgumentNullException(nameof(command)));

        if (command.FullName is null && command.PhoneNumber is null)
            return ResultBuilder.Failure<Unit>(new ArgumentException("FullName and PhoneNumber is null"));

        var user = await userRepository.GetById(command.Id).ConfigureAwait(false);

        if (user is null)
            return ResultBuilder.Failure<Unit>(new ArgumentException(nameof(user)));

        user.Update(command.FullName, command.PhoneNumber);

        userRepository.Update(user);

        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        return ResultBuilder.Success(Unit.Value);
    }
}