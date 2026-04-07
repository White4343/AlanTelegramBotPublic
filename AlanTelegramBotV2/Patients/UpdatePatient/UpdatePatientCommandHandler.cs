using AlanTelegramBotV2.Data;
using AlanTelegramBotV2.Infrastructure.Domain;
using AlanTelegramBotV2.Users;
using MediatR;

namespace AlanTelegramBotV2.Patients.UpdatePatient;

public class UpdatePatientCommandHandler(IPatientRepository patientRepository, IUserRepository userRepository, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdatePatientCommand, Result<Unit>>
{
    public async Task<Result<Unit>> Handle(UpdatePatientCommand command, CancellationToken cancellationToken)
    {
        if (command is null)
            return ResultBuilder.Failure<Unit>(new ArgumentNullException(nameof(command)));

        if (command.FullName is null && command.Diagnosis is null)
            return ResultBuilder.Failure<Unit>(new ArgumentException("FullName, Diagnosis is null"));

        var patient = await patientRepository.GetById(command.Id, cancellationToken).ConfigureAwait(false);

        if (patient is null)
            return ResultBuilder.Failure<Unit>(new ArgumentException(nameof(patient)));

        var user = await userRepository.GetById(command.UserId).ConfigureAwait(false);

        if (user is null)
            return ResultBuilder.Failure<Unit>(new ArgumentException("User not found!"));

        if (patient.UserId != user.Id)
            return ResultBuilder.Failure<Unit>(new ArgumentException("User not found!"));

        patient.Update(command.FullName, command.Diagnosis, command.DateOfBirth, command.Location);

        patientRepository.Update(patient);

        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        return ResultBuilder.Success(Unit.Value);
    }
}