using AlanTelegramBotV2.Infrastructure.Domain.Patients;

namespace AlanTelegramBotV2.Infrastructure.Domain.Users;

public class User
{
    public string Id { get; set; }

    public string Fullname { get; set; }

    public string PhoneNumber { get; set; }

    public UserRole Role { get; set; }

    public ICollection<Patient> Patients { get; private set; } = new List<Patient>();

    public User(string id, string fullname, string phoneNumber)
    {
        Id = id;
        Fullname = fullname;
        PhoneNumber = phoneNumber;
        Role = UserRole.Regular;
    }

    public void Update(string? fullname, string? phoneNumber)
    {
        if (fullname is not null)
        {
            Fullname = fullname;
        }

        if (phoneNumber is not null)
        {
            PhoneNumber = phoneNumber;
        }
    }
}