using AlanTelegramBotV2.Infrastructure.Domain;
using AlanTelegramBotV2.Infrastructure.Domain.Users;
using AlanTelegramBotV2.Users;
using MediatR;

namespace AlanTelegramBotV2.Patients.GetPatientsUsers;

public class GetPatientsUsersCommandHandler(IUserRepository userRepository, IPatientRepository patientRepository) 
    : IRequestHandler<GetPatientsUsersCommand, Result<GetPatientsUsersReply>>
{
    public async Task<Result<GetPatientsUsersReply>> Handle(GetPatientsUsersCommand request, CancellationToken cancellationToken)
    {
        if (request is null)
            return ResultBuilder.Failure<GetPatientsUsersReply>(new ArgumentNullException(nameof(request)));

        var user = await userRepository.GetById(request.UserId).ConfigureAwait(false);

        if (user is null || user.Role != UserRole.Admin)
            return ResultBuilder.Failure<GetPatientsUsersReply>(new ArgumentException(nameof(user)));

        var patients = await patientRepository.GetAll(cancellationToken);

        if (patients is null || !patients.Any())
            return ResultBuilder.Failure<GetPatientsUsersReply>(new ArgumentException(nameof(patients)));

        var users = new List<User>();

        foreach (var patient in patients)
        {
            var patientUser = await userRepository.GetById(patient.UserId).ConfigureAwait(false);

            if (patientUser is not null)
                users.Add(patientUser);
        }

        var patientsUsersDto = new List<GetPatientsUsersDto>();

        foreach (var patient in patients)
        {
            var patientUser = users.FirstOrDefault(x => x.Id == patient.UserId);

            if (patientUser is not null)
                patientsUsersDto.Add(new GetPatientsUsersDto(patientUser, patient));
        }

        return ResultBuilder.Success(new GetPatientsUsersReply(patientsUsersDto));
    }
}