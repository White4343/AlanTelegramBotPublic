using AlanTelegramBotV2.Infrastructure.Domain;
using MediatR;

namespace AlanTelegramBotV2.Users.UpdateUser;

public record UpdateUserCommand(string Id, string? FullName, string? PhoneNumber) : IRequest<Result<Unit>>;