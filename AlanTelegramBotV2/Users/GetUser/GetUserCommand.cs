using AlanTelegramBotV2.Infrastructure.Domain;
using AlanTelegramBotV2.Infrastructure.Domain.Users;
using MediatR;

namespace AlanTelegramBotV2.Users.GetUser;

public record GetUserCommand(string Id) : IRequest<Result<User>>;