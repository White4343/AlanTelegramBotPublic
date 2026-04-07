using AlanTelegramBotV2.Appointments.GetAppointment;
using AlanTelegramBotV2.Infrastructure.Domain;
using MediatR;

namespace AlanTelegramBotV2.Appointments.GetAppointmentsByPatientId;

public record GetAppointmentsByPatientIdCommand(Guid PatientId, string UserId) : IRequest<Result<IEnumerable<GetAppointmentReply>>>;