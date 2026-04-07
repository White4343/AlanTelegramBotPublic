using AlanTelegramBotV2.Infrastructure.Domain;
using AlanTelegramBotV2.Infrastructure.Domain.Patients;
using AlanTelegramBotV2.Users;
using MediatR;

namespace AlanTelegramBotV2.Patients.GetPatient;

public class GetPatientCommandHandler(IPatientRepository patientRepository, IUserRepository userRepository)
    : IRequestHandler<GetPatientCommand, Result<Patient>>
{
    public async Task<Result<Patient>> Handle(GetPatientCommand command, CancellationToken cancellationToken)
    {
        if (command is null)
            return ResultBuilder.Failure<Patient>(new ArgumentNullException(nameof(command)));

        var user = await userRepository.GetById(command.UserId).ConfigureAwait(false);

        if (user is null)
            return ResultBuilder.Failure<Patient>(new ArgumentException("User not found!"));

        var patient = await patientRepository.GetById(command.Id, cancellationToken).ConfigureAwait(false);

        if (patient is null)
            return ResultBuilder.Failure<Patient>(new ArgumentException(nameof(patient)));

        if (patient.UserId != user.Id)
            return ResultBuilder.Failure<Patient>(new ArgumentException("User not found!"));

        return ResultBuilder.Success(patient);
    }
}