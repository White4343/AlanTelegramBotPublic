using AlanTelegramBotV2.Infrastructure.Domain;
using AlanTelegramBotV2.Infrastructure.Domain.Patients;
using AlanTelegramBotV2.Users;
using MediatR;

namespace AlanTelegramBotV2.Patients.GetPatientsByUserId;

public class GetPatientsByUserIdCommandHandler(IPatientRepository patientRepository, IUserRepository userRepository)
    : IRequestHandler<GetPatientsCommand, Result<IEnumerable<Patient>>>
{
    public async Task<Result<IEnumerable<Patient>>> Handle(GetPatientsCommand command,
        CancellationToken cancellationToken)
    {
        if (command is null)
            return ResultBuilder.Failure<IEnumerable<Patient>>(new ArgumentNullException(nameof(command)));

        var user = await userRepository.GetById(command.UserId).ConfigureAwait(false);

        if (user is null)
            return ResultBuilder.Failure<IEnumerable<Patient>>(new ArgumentException("User not found!"));

        var patients = await patientRepository.GetByUserId(command.UserId, cancellationToken).ConfigureAwait(false);

        if (patients is null)
            return ResultBuilder.Failure<IEnumerable<Patient>>(new ArgumentException(nameof(patients)));

        return ResultBuilder.Success(patients);
    }
}