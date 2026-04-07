using AlanTelegramBotV2.Infrastructure.Domain.Appointments;
using AlanTelegramBotV2.Infrastructure.Domain.Users;

namespace AlanTelegramBotV2.Infrastructure.Domain.Patients;

public class Patient
{
    public Guid Id { get; set; }

    public string FullName { get; set; }

    public string Diagnosis { get; set; }

    public DateOnly? DateOfBirth { get; set; }

    public string Location { get; set; }

    public string UserId { get; private set; }

    public User? User { get; private set; }

    public ICollection<Appointment> Appointments { get; private set; } = new List<Appointment>();

    public Patient(string fullName, string diagnosis, DateOnly? dateOfBirth, string userId, string location)
    {
        Id = Guid.NewGuid();
        FullName = fullName;
        Diagnosis = diagnosis;
        DateOfBirth = dateOfBirth;
        UserId = userId;
        Location = location;
    }

    public void Update(string? fullName, string? diagnosis, DateOnly? dateOfBirth, string? location)
    {
        if (fullName is not null)
        {
            FullName = fullName;
        }

        if (diagnosis is not null)
        {
            Diagnosis = diagnosis;
        }

        if (dateOfBirth is not null)
        {
            DateOfBirth = dateOfBirth;
        }

        if (location is not null)
        {
            Location = location;
        }
    }
}