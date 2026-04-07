using AlanTelegramBotV2.Infrastructure.Domain;
using AlanTelegramBotV2.Infrastructure.Domain.Appointments;
using MediatR;

namespace AlanTelegramBotV2.Appointments.UpdateAppointment;

public record UpdateAppointmentCommand(Guid Id, DateTime? Date, string? Location, AppointmentStatus? Status) : IRequest<Result<Unit>>;