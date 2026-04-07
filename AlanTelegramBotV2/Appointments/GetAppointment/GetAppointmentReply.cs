using AlanTelegramBotV2.Infrastructure.Domain.Appointments;
using AlanTelegramBotV2.Infrastructure.Domain.Patients;

namespace AlanTelegramBotV2.Appointments.GetAppointment;

public record GetAppointmentReply(Appointment Appointment, Patient Patient);