using AlanTelegramBotV2.Infrastructure.Domain;
using MediatR;

namespace AlanTelegramBotV2.Users.RegisterUser;

public record RegisterUserCommand(string Id, string FullName, string PhoneNumber) : IRequest<Result<Unit>>;