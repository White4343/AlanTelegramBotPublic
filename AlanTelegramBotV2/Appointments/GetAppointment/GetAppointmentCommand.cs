using AlanTelegramBotV2.Infrastructure.Domain;
using MediatR;

namespace AlanTelegramBotV2.Appointments.GetAppointment;

public record GetAppointmentCommand(Guid Id, string UserId) : IRequest<Result<GetAppointmentReply>>;