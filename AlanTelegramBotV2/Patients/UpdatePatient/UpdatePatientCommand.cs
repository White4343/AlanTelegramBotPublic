using AlanTelegramBotV2.Infrastructure.Domain;
using MediatR;

namespace AlanTelegramBotV2.Patients.UpdatePatient;

public record UpdatePatientCommand(Guid Id, string? FullName, string? Diagnosis, DateOnly DateOfBirth, string UserId, string Location) : IRequest<Result<Unit>>;