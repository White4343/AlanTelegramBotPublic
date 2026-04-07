using AlanTelegramBotV2.Infrastructure.Domain.Patients;
using AlanTelegramBotV2.Infrastructure.Domain;
using MediatR;

namespace AlanTelegramBotV2.Patients.GetPatientsByUserId;

public record GetPatientsCommand(string UserId) : IRequest<Result<IEnumerable<Patient>>>;