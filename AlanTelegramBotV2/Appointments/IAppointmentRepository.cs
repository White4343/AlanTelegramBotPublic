using AlanTelegramBotV2.Infrastructure.Domain.Appointments;

namespace AlanTelegramBotV2.Appointments;

public interface IAppointmentRepository
{
    void Create(Appointment appointment);
    void Update(Appointment appointment);
    void Delete(Appointment appointment);
    Task<Appointment?> GetById(Guid id, CancellationToken cancellationToken);
    Task<IEnumerable<Appointment>?> GetByPatientId(Guid patientId, CancellationToken cancellationToken);
}