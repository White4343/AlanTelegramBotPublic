using AlanTelegramBotV2.Infrastructure.Domain;
using AlanTelegramBotV2.Infrastructure.Domain.Patients;
using MediatR;

namespace AlanTelegramBotV2.Patients.GetPatient;

public record GetPatientCommand(Guid Id, string UserId) : IRequest<Result<Patient>>;