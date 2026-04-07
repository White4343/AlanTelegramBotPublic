using AlanTelegramBotV2.Appointments.GetAppointment;
using AlanTelegramBotV2.Infrastructure.Domain;
using MediatR;

namespace AlanTelegramBotV2.Appointments.GetAppointmentsByUserId;

public record GetAppointmentsByUserIdCommand(string UserId) : IRequest<Result<IEnumerable<GetAppointmentReply>>>;