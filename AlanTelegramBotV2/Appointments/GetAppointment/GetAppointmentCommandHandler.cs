using AlanTelegramBotV2.Infrastructure.Domain;
using AlanTelegramBotV2.Infrastructure.Domain.Users;
using AlanTelegramBotV2.Patients;
using AlanTelegramBotV2.Users;
using MediatR;

namespace AlanTelegramBotV2.Appointments.GetAppointment;

public class GetAppointmentCommandHandler(IAppointmentRepository appointmentRepository, IPatientRepository patientRepository, 
    IUserRepository userRepository)
    : IRequestHandler<GetAppointmentCommand, Result<GetAppointmentReply>>
{
    public async Task<Result<GetAppointmentReply>> Handle(GetAppointmentCommand command,
        CancellationToken cancellationToken)
    {
        if (command is null)
            return ResultBuilder.Failure<GetAppointmentReply>(new ArgumentNullException(nameof(command)));

        var user = await userRepository.GetById(command.UserId).ConfigureAwait(false);

        if (user is null)
            return ResultBuilder.Failure<GetAppointmentReply>(new ArgumentException(nameof(user)));

        var appointment = await appointmentRepository.GetById(command.Id, cancellationToken).ConfigureAwait(false);

        if (appointment is null)
            return ResultBuilder.Failure<GetAppointmentReply>(new ArgumentException(nameof(appointment)));

        var patient = await patientRepository.GetById(appointment.PatientId, cancellationToken).ConfigureAwait(false);

        if (patient is null)
            return ResultBuilder.Failure<GetAppointmentReply>(new ArgumentException(nameof(patient)));

        if (patient.UserId != user.Id && user.Role != UserRole.Admin)
            return ResultBuilder.Failure<GetAppointmentReply>(new ArgumentException("Patient not found!"));

        var reply = new GetAppointmentReply(appointment, patient);

        return ResultBuilder.Success(reply);
    }
}