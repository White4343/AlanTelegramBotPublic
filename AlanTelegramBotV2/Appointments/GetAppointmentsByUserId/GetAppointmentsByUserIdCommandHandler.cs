using AlanTelegramBotV2.Appointments.GetAppointment;
using AlanTelegramBotV2.Infrastructure.Domain;
using AlanTelegramBotV2.Infrastructure.Domain.Appointments;
using AlanTelegramBotV2.Patients;
using AlanTelegramBotV2.Users;
using MediatR;

namespace AlanTelegramBotV2.Appointments.GetAppointmentsByUserId;

public class GetAppointmentsByUserIdCommandHandler(IUserRepository userRepository,
    IAppointmentRepository appointmentRepository, IPatientRepository patientRepository)
    : IRequestHandler<GetAppointmentsByUserIdCommand, Result<IEnumerable<GetAppointmentReply>>>
{
    public async Task<Result<IEnumerable<GetAppointmentReply>>> Handle(GetAppointmentsByUserIdCommand request, CancellationToken cancellationToken)
    {
        if (request is null)
            return ResultBuilder.Failure<IEnumerable<GetAppointmentReply>>(new ArgumentException(nameof(request)));

        var user = await userRepository.GetById(request.UserId).ConfigureAwait(false);

        if (user is null)
            return ResultBuilder.Failure<IEnumerable<GetAppointmentReply>>(new ArgumentException(nameof(user)));

        var patients = await patientRepository.GetByUserId(user.Id, cancellationToken).ConfigureAwait(false);

        if (patients is null)
            return ResultBuilder.Failure<IEnumerable<GetAppointmentReply>>(new ArgumentException(nameof(patients)));

        IEnumerable<Appointment> appointments = new List<Appointment>();

        foreach (var patient in patients)
        {
            var patientAppointments = await appointmentRepository.GetByPatientId(patient.Id, cancellationToken).ConfigureAwait(false);

            if (patientAppointments is not null)
                appointments = appointments.Concat(patientAppointments);
        }

        var replies = appointments.Select(appointment => new GetAppointmentReply(appointment, patients.First(patient => patient.Id == appointment.PatientId)));

        return ResultBuilder.Success(replies);
    }
}