using AlanTelegramBotV2.Data;
using AlanTelegramBotV2.Infrastructure.Domain.Patients;
using Microsoft.EntityFrameworkCore;

namespace AlanTelegramBotV2.Patients;

public class PatientRepository(ApplicationDbContext context)
    : IPatientRepository
{
    public void Add(Patient patient)
    {
        context.Patients!.Add(patient);
    }

    public void Update(Patient patient)
    {
        context.Patients!.Update(patient);
    }

    public async Task<Patient?> GetById(Guid id, CancellationToken cancellationToken)
    {
        return await context.Patients!.FirstOrDefaultAsync(p => p.Id == id, cancellationToken).ConfigureAwait(false);
    }

    public async Task<IEnumerable<Patient>?> GetByUserId(string userId, CancellationToken cancellationToken)
    {
        return await context.Patients!.Where(x => x.UserId == userId).ToListAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task<IEnumerable<Patient>?> GetAll(CancellationToken cancellationToken)
    {
        return await context.Patients!.ToListAsync(cancellationToken).ConfigureAwait(false);
    }
}