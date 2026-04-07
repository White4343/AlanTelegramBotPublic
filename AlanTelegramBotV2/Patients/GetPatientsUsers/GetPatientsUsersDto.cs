using AlanTelegramBotV2.Infrastructure.Domain.Patients;
using AlanTelegramBotV2.Infrastructure.Domain.Users;

namespace AlanTelegramBotV2.Patients.GetPatientsUsers;

public class GetPatientsUsersDto
{
    public string UserId { get; set; }

    public string UserFullName { get; set; }

    public string UserPhoneNumber { get; set; }

    public Guid PatientId { get; set;}

    public string PatientFullName { get; set; }

    public string PatientDiagnosis { get; set; }

    public DateOnly? PatientBirthDate { get; set; }

    public string PatientLocation { get; set; }

    public GetPatientsUsersDto(User user, Patient patient)
    {
        UserId = user.Id;
        UserFullName = user.Fullname;
        UserPhoneNumber = user.PhoneNumber;
        PatientId = patient.Id;
        PatientFullName = patient.FullName;
        PatientDiagnosis = patient.Diagnosis;
        PatientBirthDate = patient.DateOfBirth;
        PatientLocation = patient.Location;
    }
}