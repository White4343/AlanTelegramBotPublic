using AlanTelegramBotV2.Data;
using AlanTelegramBotV2.Infrastructure.Domain;
using MediatR;

namespace AlanTelegramBotV2.Appointments.UpdateAppointment;

public class UpdateAppointmentCommandHandler(IAppointmentRepository appointmentRepository, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateAppointmentCommand, Result<Unit>>
{
    public async Task<Result<Unit>> Handle(UpdateAppointmentCommand command, CancellationToken cancellationToken)
    {
        if (command is null)
            return ResultBuilder.Failure<Unit>(new ArgumentNullException(nameof(command)));

        var appointment = await appointmentRepository.GetById(command.Id, cancellationToken).ConfigureAwait(false);

        if (appointment is null)
            return ResultBuilder.Failure<Unit>(new ArgumentException(nameof(appointment)));


        appointment.Update(command.Date, command.Location, command.Status);

        appointmentRepository.Update(appointment);

        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        return ResultBuilder.Success(Unit.Value);
    }
}