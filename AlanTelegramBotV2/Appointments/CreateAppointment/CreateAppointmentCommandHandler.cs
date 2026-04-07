using AlanTelegramBotV2.Data;
using AlanTelegramBotV2.Infrastructure.Domain;
using AlanTelegramBotV2.Infrastructure.Domain.Appointments;
using AlanTelegramBotV2.Patients;
using MediatR;

namespace AlanTelegramBotV2.Appointments.CreateAppointment;

public class CreateAppointmentCommandHandler(IAppointmentRepository appointmentRepository, IPatientRepository patientRepository, IUnitOfWork unitOfWork)
    : IRequestHandler<CreateAppointmentCommand, Result<Unit>>
{
    public async Task<Result<Unit>> Handle(CreateAppointmentCommand command, CancellationToken cancellationToken)
    {
        if (command is null)
            return ResultBuilder.Failure<Unit>(new ArgumentNullException(nameof(command)));

        var patient = await patientRepository.GetById(command.PatientId, cancellationToken).ConfigureAwait(false);

        if (patient is null)
            return ResultBuilder.Failure<Unit>(new ArgumentException(nameof(patient)));

        var appointment = new Appointment(command.Date, command.Location, command.PatientId);

        appointmentRepository.Create(appointment);

        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        return ResultBuilder.Success(Unit.Value);
    }
}