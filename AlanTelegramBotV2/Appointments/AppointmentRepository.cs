using AlanTelegramBotV2.Data;
using AlanTelegramBotV2.Infrastructure.Domain.Appointments;
using Microsoft.EntityFrameworkCore;

namespace AlanTelegramBotV2.Appointments;

public class AppointmentRepository(ApplicationDbContext context) : IAppointmentRepository
{
    public void Create(Appointment appointment)
    {
        context.Appointments!.Add(appointment);
    }

    public void Update(Appointment appointment)
    {
        context.Appointments!.Update(appointment);
    }

    public void Delete(Appointment appointment)
    {
        context.Appointments!.Remove(appointment);
    }

    public async Task<Appointment?> GetById(Guid id, CancellationToken cancellationToken)
    {
        return await context.Appointments!.FirstOrDefaultAsync(a => a.Id == id, cancellationToken).ConfigureAwait(false);
    }

    public async Task<IEnumerable<Appointment>?> GetByPatientId(Guid patientId, CancellationToken cancellationToken)
    {
        return await context.Appointments!.Where(a => a.PatientId == patientId).ToListAsync(cancellationToken).ConfigureAwait(false);
    }
}