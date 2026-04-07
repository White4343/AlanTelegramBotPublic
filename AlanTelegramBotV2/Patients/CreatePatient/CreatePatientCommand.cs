using AlanTelegramBotV2.Infrastructure.Domain;
using MediatR;

namespace AlanTelegramBotV2.Patients.CreatePatient;

public record CreatePatientCommand(string FullName, string Diagnosis, DateOnly DateOfBirth, string UserId, string Location) : IRequest<Result<Unit>>;