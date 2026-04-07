using AlanTelegramBotV2.Infrastructure.Domain.Patients;

namespace AlanTelegramBotV2.Infrastructure.Domain.Appointments;

public class Appointment
{
    public Guid Id { get; set; }

    public DateTime Date { get; set; }

    public string Location { get; set; }

    public AppointmentStatus? Status { get; set; }

    public Guid PatientId { get; set; }

    public Patient? Patient { get; private set; }

    public Appointment(DateTime date, string location, Guid patientId)
    {
        Id = Guid.NewGuid();
        Date = date;
        Location = location;
        PatientId = patientId;
        Status = AppointmentStatus.Accepted;
    }

    public void Update(DateTime? date, string? location, AppointmentStatus? status)
    {
        if (date is not null)
        {
            Date = date.Value;
        }

        if (location is not null)
        {
            Location = location;
        }

        if (status != Status)
        {
            Status = status;
        }
    }
}