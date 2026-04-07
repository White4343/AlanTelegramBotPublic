using AlanTelegramBotV2.Data;
using AlanTelegramBotV2.Infrastructure.Domain;
using AlanTelegramBotV2.Infrastructure.Domain.Patients;
using AlanTelegramBotV2.Users;
using MediatR;

namespace AlanTelegramBotV2.Patients.CreatePatient;

public class CreatePatientCommandHandler(IPatientRepository patientRepository, IUserRepository userRepository, IUnitOfWork unitOfWork)
    : IRequestHandler<CreatePatientCommand, Result<Unit>>
{
    public async Task<Result<Unit>> Handle(CreatePatientCommand command, CancellationToken cancellationToken)
    {
        if (command is null)
            return ResultBuilder.Failure<Unit>(new ArgumentNullException(nameof(command)));

        var user = await userRepository.GetById(command.UserId).ConfigureAwait(false);

        if (user is null)
            return ResultBuilder.Failure<Unit>(new ArgumentException("User not found!"));

        var patient = new Patient(command.FullName, command.Diagnosis, command.DateOfBirth, user.Id, command.Location);

        patientRepository.Add(patient);

        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        return ResultBuilder.Success(Unit.Value);
    }
}