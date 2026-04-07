using AlanTelegramBotV2.Appointments.GetAppointment;
using AlanTelegramBotV2.Infrastructure.Domain;
using AlanTelegramBotV2.Infrastructure.Domain.Users;
using AlanTelegramBotV2.Patients;
using AlanTelegramBotV2.Users;
using MediatR;

namespace AlanTelegramBotV2.Appointments.GetAppointmentsByPatientId;

public class GetAppointmentsByPatientIdCommandHandler(IAppointmentRepository appointmentRepository, IPatientRepository patientRepository,
    IUserRepository userRepository)
    : IRequestHandler<GetAppointmentsByPatientIdCommand, Result<IEnumerable<GetAppointmentReply>>>
{
    public async Task<Result<IEnumerable<GetAppointmentReply>>> Handle(
        GetAppointmentsByPatientIdCommand command,
        CancellationToken cancellationToken)
    {
        if (command is null)
            return ResultBuilder.Failure<IEnumerable<GetAppointmentReply>>(new ArgumentNullException(nameof(command)));

        var user = await userRepository.GetById(command.UserId).ConfigureAwait(false);

        if (user is null)
            return ResultBuilder.Failure<IEnumerable<GetAppointmentReply>>(new ArgumentException(nameof(user)));

        var patient = await patientRepository.GetById(command.PatientId, cancellationToken).ConfigureAwait(false);

        if (patient is null)
            return ResultBuilder.Failure<IEnumerable<GetAppointmentReply>>(new ArgumentException(nameof(patient)));

        if (patient.UserId != user.Id && user.Role != UserRole.Admin)
            return ResultBuilder.Failure<IEnumerable<GetAppointmentReply>>(new ArgumentException("Patient not found!"));

        var appointments = await appointmentRepository.GetByPatientId(command.PatientId, cancellationToken).ConfigureAwait(false);

        if (appointments is null)
            return ResultBuilder.Failure<IEnumerable<GetAppointmentReply>>(new ArgumentException(nameof(appointments)));

        var replies = appointments.Select(appointment => new GetAppointmentReply(appointment, patient));

        return ResultBuilder.Success(replies);
    }
}