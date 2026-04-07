using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Telegram.Bot;
using MediatR;
using AlanTelegramBotV2.Users.GetUser;
using AlanTelegramBotV2.Appointments;
using AlanTelegramBotV2.Appointments.CreateAppointment;
using AlanTelegramBotV2.Appointments.GetAppointment;
using AlanTelegramBotV2.Appointments.GetAppointmentsByPatientId;
using AlanTelegramBotV2.Appointments.GetAppointmentsByUserId;
using AlanTelegramBotV2.Appointments.UpdateAppointment;
using AlanTelegramBotV2.Infrastructure.Domain;
using AlanTelegramBotV2.Infrastructure.Domain.Patients;
using AlanTelegramBotV2.Patients;
using AlanTelegramBotV2.Patients.CreatePatient;
using AlanTelegramBotV2.Patients.GetPatient;
using AlanTelegramBotV2.Patients.GetPatientsByUserId;
using AlanTelegramBotV2.Patients.UpdatePatient;
using AlanTelegramBotV2.Users;
using AlanTelegramBotV2.Users.RegisterUser;
using AlanTelegramBotV2.Users.UpdateUser;
using User = AlanTelegramBotV2.Infrastructure.Domain.Users.User;
using AlanTelegramBotV2.Data;
using AlanTelegramBotV2.TelegramBot.BotHandlers;
using Microsoft.EntityFrameworkCore;
using AlanTelegramBotV2.Patients.GetPatientsUsers;

namespace AlanTelegramBotV2.TelegramBot;

public class Program
{
    static async Task Main(string[] args)
    {
        IConfiguration configuration = new ConfigurationBuilder()
            .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
            .AddEnvironmentVariables()
            .AddCommandLine(args)
            .Build();

        var services = new ServiceCollection();
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(Program).Assembly));
        services.AddSingleton<ITelegramBotClient>(new TelegramBotClient(configuration["Telegram:BotToken"]!));

        services.AddTransient<IRequestHandler<GetUserCommand, Result<User>>, GetUserCommandHandler>();
        services.AddTransient<IRequestHandler<RegisterUserCommand, Result<Unit>>, RegisterUserCommandHandler>();
        services.AddTransient<IRequestHandler<UpdateUserCommand, Result<Unit>>, UpdateUserCommandHandler>();

        services.AddTransient<IRequestHandler<CreatePatientCommand, Result<Unit>>, CreatePatientCommandHandler>();
        services.AddTransient<IRequestHandler<UpdatePatientCommand, Result<Unit>>, UpdatePatientCommandHandler>();
        services.AddTransient<IRequestHandler<GetPatientCommand, Result<Patient>>, GetPatientCommandHandler>();
        services.AddTransient<IRequestHandler<GetPatientsCommand, Result<IEnumerable<Patient>>>, GetPatientsByUserIdCommandHandler>();

        services.AddTransient<IRequestHandler<CreateAppointmentCommand, Result<Unit>>, CreateAppointmentCommandHandler>();
        services.AddTransient<IRequestHandler<UpdateAppointmentCommand, Result<Unit>>, UpdateAppointmentCommandHandler>();
        services.AddTransient<IRequestHandler<GetAppointmentCommand, Result<GetAppointmentReply>>, GetAppointmentCommandHandler>();
        services.AddTransient<IRequestHandler<GetAppointmentsByPatientIdCommand, Result<IEnumerable<GetAppointmentReply>>>, GetAppointmentsByPatientIdCommandHandler>();
        services.AddTransient<IRequestHandler<GetAppointmentsByUserIdCommand, Result<IEnumerable<GetAppointmentReply>>>, GetAppointmentsByUserIdCommandHandler>();
        services.AddTransient<IRequestHandler<GetPatientsUsersCommand, Result<GetPatientsUsersReply>>, GetPatientsUsersCommandHandler>();

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IPatientRepository, PatientRepository>();
        services.AddScoped<IAppointmentRepository, AppointmentRepository>();
        services.AddScoped<UpdateHandler>();
        services.AddScoped<RunHandler>();

        services.AddDbContext<ApplicationDbContext>(options =>
        {
            options.UseNpgsql(configuration.GetConnectionString("DockerConnectionString"));
            options.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
        });

        services.AddScoped<IUnitOfWork, ApplicationDbContext>();
        services.AddScoped<IUnitOfWork>(provider =>
            provider.GetService<ApplicationDbContext>()!);

        var serviceProvider = services.BuildServiceProvider();
        var botClient = serviceProvider.GetRequiredService<ITelegramBotClient>();
        var updateHandler = serviceProvider.GetRequiredService<UpdateHandler>();

        var runHandler = new RunHandler(botClient, updateHandler);

        var cts = new CancellationTokenSource();

        await runHandler.RunAsync(cts.Token);
    }
}