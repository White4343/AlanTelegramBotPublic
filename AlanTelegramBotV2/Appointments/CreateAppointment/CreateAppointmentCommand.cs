using AlanTelegramBotV2.Infrastructure.Domain;
using MediatR;

namespace AlanTelegramBotV2.Appointments.CreateAppointment;

public record CreateAppointmentCommand(string UserId, Guid PatientId, DateTime Date, string Location) : IRequest<Result<Unit>>;