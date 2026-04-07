using AlanTelegramBotV2.Infrastructure.Domain.Patients;

namespace AlanTelegramBotV2.Patients;

public interface IPatientRepository
{
    void Add(Patient patient);
    void Update(Patient patient);
    Task<Patient?> GetById(Guid id, CancellationToken cancellationToken);
    Task<IEnumerable<Patient>?> GetByUserId(string userId, CancellationToken cancellationToken);
    Task<IEnumerable<Patient>?> GetAll(CancellationToken cancellationToken);
}