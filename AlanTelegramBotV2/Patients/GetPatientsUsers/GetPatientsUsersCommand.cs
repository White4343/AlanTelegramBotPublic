using AlanTelegramBotV2.Infrastructure.Domain;
using MediatR;

namespace AlanTelegramBotV2.Patients.GetPatientsUsers;

public record GetPatientsUsersCommand(string UserId) : IRequest<Result<GetPatientsUsersReply>>;