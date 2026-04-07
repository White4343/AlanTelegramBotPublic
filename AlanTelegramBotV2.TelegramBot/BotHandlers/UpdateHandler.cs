using System.ComponentModel;
using System.Globalization;
using AlanTelegramBotV2.Appointments.CreateAppointment;
using AlanTelegramBotV2.Appointments.GetAppointmentsByUserId;
using AlanTelegramBotV2.Infrastructure.Domain.Users;
using AlanTelegramBotV2.Patients.CreatePatient;
using AlanTelegramBotV2.Patients.GetPatientsByUserId;
using AlanTelegramBotV2.Patients.GetPatientsUsers;
using AlanTelegramBotV2.Patients.UpdatePatient;
using AlanTelegramBotV2.Users.GetUser;
using AlanTelegramBotV2.Users.RegisterUser;
using AlanTelegramBotV2.Users.UpdateUser;
using MediatR;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using User = AlanTelegramBotV2.Infrastructure.Domain.Users.User;
using OfficeOpenXml;
using LicenseContext = OfficeOpenXml.LicenseContext;

namespace AlanTelegramBotV2.TelegramBot.BotHandlers;

public class UpdateHandler
{
    private readonly IMediator _mediator;

    public UpdateHandler(IMediator mediator)
    {
        _mediator = mediator;
    }

    private static readonly Dictionary<long, List<string>> userResponses = new();

    private static readonly Dictionary<long, UserRegistrationState> userRegistrationStates = new();

    private static readonly Dictionary<long, UserUpdateState> userUpdateStates = new();

    private static readonly Dictionary<long, PatientRegistrationState> patientRegistrationStates = new();

    private static readonly Dictionary<long, PatientUpdateState> patientUpdateStates = new();

    private static readonly Dictionary<long, AppointmentState> appointmentStates = new();

    private class UserRegistrationState
    {
        public string FullName { get; set; }
        public string Phone { get; set; }
        public int Step { get; set; } // To track the registration step
    }

    private class UserUpdateState
    {
        public string UserId { get; set; }
        public string FullName { get; set; }
        public string Phone { get; set; }
        public int Step { get; set; } // To track the update step
    }

    private class PatientRegistrationState
    {
        public string FullName { get; set; }
        public string Diagnosis { get; set; }
        public string BirthDate { get; set; }
        public string Location { get; set; }
        public int Step { get; set; } // To track the registration step
    }

    private class PatientUpdateState
    {
        public Guid PatiendId { get; set; }
        public string FullName { get; set; }
        public string Diagnosis { get; set; }
        public string BirthDate { get; set; }
        public string Location { get; set; }
        public int Step { get; set; } // To track the registration step
    }

    private class AppointmentState
    {
        public Guid Id { get; set; }
        public Guid PatientId { get; set; }
        public string Date { get; set; }
        public string Location { get; set; }
        public int Step { get; set; } // To track the step
    }

    public async Task HandleUpdateAsync(ITelegramBotClient botClient, Update update,
        CancellationToken cancellationToken)
    {
        try
        {
            if (update.Type != UpdateType.Message) return;

            var message = update.Message;

            if (message is null || message.Type != MessageType.Text) return;

            var chatId = message.Chat.Id;
            var userId = message.From!.Id;
            var userIdStr = userId.ToString();
            var text = message.Text!.ToLower(CultureInfo.InvariantCulture);

            if (text is null) return;

            var command = new GetUserCommand(userIdStr);
            var result = await _mediator.Send(command, cancellationToken).ConfigureAwait(false);
            User? user = null;

            if (result.IsSuccess) user = result.Value;

            if (!userRegistrationStates.TryGetValue(chatId, out var registrationState))
            {
                registrationState = new UserRegistrationState();
                userRegistrationStates[chatId] = registrationState;
            }

            if (!userUpdateStates.TryGetValue(chatId, out var updateState))
            {
                updateState = new UserUpdateState();
                userUpdateStates[chatId] = updateState;
            }

            if (!patientRegistrationStates.TryGetValue(chatId, out var patientRegistrationState))
            {
                patientRegistrationState = new PatientRegistrationState();
                patientRegistrationStates[chatId] = patientRegistrationState;
            }

            if (!patientUpdateStates.TryGetValue(chatId, out var patientUpdateState))
            {
                patientUpdateState = new PatientUpdateState();
                patientUpdateStates[chatId] = patientUpdateState;
            }

            if (!appointmentStates.TryGetValue(chatId, out var appointmentState))
            {
                appointmentState = new AppointmentState();
                appointmentStates[chatId] = appointmentState;
            }

            switch (text)
            {
                case "/start":
                    await StartCommandAsync(botClient, user, chatId);

                    break;
                case "/регистрация":
                    await RegistrationsUserCommandAsync(botClient, registrationState, user, chatId);

                    break;
                case var _ when registrationState.Step == 1:
                    registrationState.FullName = message.Text; // Store full name
                    registrationState.Step = 2; // Move to next step
                    await botClient.SendTextMessageAsync(chatId, "Введите ваш номер телефона:").ConfigureAwait(false);
                    break;
                case var _ when registrationState.Step == 2:
                    registrationState.Phone = message.Text; // Store phone number
                    registrationState.Step = 0; // Reset step for future registrations

                    var registerUserCommand =
                        new RegisterUserCommand(userIdStr, registrationState.FullName, registrationState.Phone);
                    var registerUseResult =
                        await _mediator.Send(registerUserCommand, cancellationToken).ConfigureAwait(false);

                    if (registerUseResult.IsSuccess)
                    {
                        await botClient.SendTextMessageAsync(chatId, "Регистрация успешна!").ConfigureAwait(false);
                        result = await _mediator.Send(command, cancellationToken).ConfigureAwait(false);
                        user = result.Value;
                        await SendCommandsAsync(botClient, chatId).ConfigureAwait(false);
                    }
                    else
                    {
                        await botClient.SendTextMessageAsync(chatId,
                                "Ошибка регистрации. Пожалуйста, попробуйте еще раз.")
                            .ConfigureAwait(false);
                    }

                    userRegistrationStates.Remove(chatId);
                    break;
                case "/обнинфо":
                    updateState.UserId = userIdStr;
                    if (updateState.UserId == null)
                    {
                        await botClient.SendTextMessageAsync(chatId, "Вы не зарегистрированы!").ConfigureAwait(false);
                        return;
                    }

                    updateState.Step = 1; // Start update process
                    await botClient.SendTextMessageAsync(chatId, "Введите ваше новое ФИО:").ConfigureAwait(false);
                    break;
                case var _ when updateState.Step == 1:
                    updateState.FullName = message.Text; // Store full name
                    updateState.Step = 2; // Move to next step
                    await botClient.SendTextMessageAsync(chatId, "Введите ваш новый номер телефона:")
                        .ConfigureAwait(false);
                    break;
                case var _ when updateState.Step == 2:
                    updateState.Phone = message.Text; // Store phone number
                    updateState.Step = 0; // Reset step for future updates

                    // Send update command using MediatR
                    var updateUserCommand =
                        new UpdateUserCommand(updateState.UserId, updateState.FullName, updateState.Phone);
                    var updateUserResult =
                        await _mediator.Send(updateUserCommand, cancellationToken).ConfigureAwait(false);

                    if (updateUserResult.IsSuccess)
                    {
                        await botClient.SendTextMessageAsync(chatId, "Обновление успешно!").ConfigureAwait(false);
                        await SendCommandsAsync(botClient, chatId).ConfigureAwait(false);
                    }
                    else
                    {
                        await botClient
                            .SendTextMessageAsync(chatId, "Ошибка обновления. Пожалуйста, попробуйте еще раз.")
                            .ConfigureAwait(false);
                    }

                    // Optionally remove user update state after completion
                    userUpdateStates.Remove(chatId);
                    break;
                case "/инфо":
                {
                    if (user is null)
                    {
                        await botClient.SendTextMessageAsync(chatId, "Вы не зарегистрированы!").ConfigureAwait(false);
                        return;
                    }

                    await botClient.SendTextMessageAsync(chatId, $"Ваше ФИО: {user.Fullname}").ConfigureAwait(false);
                    await botClient.SendTextMessageAsync(chatId, $"Ваш номер телефона: {user.PhoneNumber}")
                        .ConfigureAwait(false);

                    await SendCommandsAsync(botClient, chatId).ConfigureAwait(false);

                    break;
                }
                case "/запись":
                {
                    var getPatientsCommand = new GetPatientsCommand(userIdStr);
                    var getPatientsResult =
                        await _mediator.Send(getPatientsCommand, cancellationToken).ConfigureAwait(false);

                    if (getPatientsResult.IsSuccess)
                    {
                        var patients = getPatientsResult.Value;
                        if (patients.Any())

                            if (user is null)
                            {
                                await botClient.SendTextMessageAsync(chatId, "Вы не можете записаться ещё раз!")
                                    .ConfigureAwait(false);
                                break;
                            }
                    }

                    var patientCommand = new GetPatientsUsersCommand(userIdStr);

                    var patientResult = await _mediator.Send(patientCommand, cancellationToken).ConfigureAwait(false);

                    if (patientResult.IsSuccess)
                    {
                        await botClient.SendTextMessageAsync(chatId, "Вы не можете добавить несколько пациентов!").ConfigureAwait(false);
                        break;
                    }
                        
                    patientRegistrationState.Step = 1; // Start registration process

                    await botClient.SendTextMessageAsync(chatId, "Введите ФИО пациента:").ConfigureAwait(false);

                    break;
                }
                case var _ when patientRegistrationState.Step == 1:
                    patientRegistrationState.FullName = message.Text; // Store full name
                    patientRegistrationState.Step = 2; // Move to next step
                    await botClient.SendTextMessageAsync(chatId, "Введите диагноз:").ConfigureAwait(false);
                    break;
                case var _ when patientRegistrationState.Step == 2:
                    patientRegistrationState.Diagnosis = message.Text; // Store full name
                    patientRegistrationState.Step = 3; // Move to next step
                    await botClient.SendTextMessageAsync(chatId, "Введите город:").ConfigureAwait(false);
                    break;
                case var _ when patientRegistrationState.Step == 3:
                    patientRegistrationState.Location = message.Text;
                    patientRegistrationState.Step = 4; // Move to next step
                    await botClient.SendTextMessageAsync(chatId,
                            "Введите дату рождения пациента в формате ДД/MM/ГОД (Например - 10.03.2003):")
                        .ConfigureAwait(false);
                    break;
                case var _ when patientRegistrationState.Step == 4:
                    patientRegistrationState.BirthDate = message.Text;

                    if (!DateOnly.TryParseExact(patientRegistrationState.BirthDate, "dd.MM.yyyy",
                            CultureInfo.InvariantCulture, DateTimeStyles.None, out var birthDate))
                    {
                        await botClient.SendTextMessageAsync(chatId, "Неверный формат даты!").ConfigureAwait(false);
                        patientRegistrationState.Step = 3;
                        await botClient.SendTextMessageAsync(chatId,
                                "Введите дату рождения пациента в формате ДД/MM/ГОД (Например - 10.03.2003):")
                            .ConfigureAwait(false);
                        break;
                    }

                    var createPatientCommand = new CreatePatientCommand(patientRegistrationState.FullName,
                        patientRegistrationState.Diagnosis, birthDate, userIdStr, patientRegistrationState.Location);

                    var createPatientResult =
                        await _mediator.Send(createPatientCommand, cancellationToken).ConfigureAwait(false);

                    if (createPatientResult.IsSuccess)
                    {
                        await botClient.SendTextMessageAsync(chatId, "Пациент успешно добавлен!").ConfigureAwait(false);
                        await SendCommandsAsync(botClient, chatId).ConfigureAwait(false);
                    }
                    else
                    {
                        await botClient
                            .SendTextMessageAsync(chatId, "Ошибка добавления пациента. Пожалуйста, попробуйте еще раз.")
                            .ConfigureAwait(false);
                    }

                    patientRegistrationState.Step = 0;

                    patientRegistrationStates.Remove(chatId);
                    break;
                case var _ when text.StartsWith("/обнзапись"):
                {
                    await UpdatePatientCommandAsync(botClient, cancellationToken, user, chatId, userIdStr, message,
                        patientUpdateState);

                    return;
                }
                case var _ when patientUpdateState.Step == 1:
                    patientUpdateState.FullName = message.Text; // Store full name
                    patientUpdateState.Step = 2; // Move to next step
                    await botClient.SendTextMessageAsync(chatId, "Введите новый диагноз:").ConfigureAwait(false);
                    break;
                case var _ when patientUpdateState.Step == 2:
                    patientUpdateState.Diagnosis = message.Text; // Store Diagnosis
                    patientUpdateState.Step = 3; // Move to next step
                    await botClient.SendTextMessageAsync(chatId, "Введите новый город:").ConfigureAwait(false);
                    break;
                case var _ when patientUpdateState.Step == 3:
                    patientUpdateState.Location = message.Text;
                    patientUpdateState.Step = 4; // Move to next step
                    await botClient.SendTextMessageAsync(chatId,
                            "Введите новою дату рождения пациента в формате ДД/MM/ГОД (Например - 10.03.2003):")
                        .ConfigureAwait(false);
                    break;
                case var _ when patientUpdateState.Step == 4:
                    patientUpdateState.BirthDate = message.Text;

                    if (!DateOnly.TryParseExact(patientUpdateState.BirthDate, "dd.MM.yyyy",
                            CultureInfo.InvariantCulture, DateTimeStyles.None, out var updateBirthDate))
                    {
                        await botClient.SendTextMessageAsync(chatId, "Неверный формат даты!").ConfigureAwait(false);
                        patientUpdateState.Step = 3;
                        await botClient.SendTextMessageAsync(chatId,
                                "Введите дату рождения пациента в формате ДД/MM/ГОД (Например - 10.03.2003):")
                            .ConfigureAwait(false);
                        break;
                    }

                    var updatePatientCommand = new UpdatePatientCommand(patientUpdateState.PatiendId,
                        patientUpdateState.FullName, patientUpdateState.Diagnosis, updateBirthDate, userIdStr, patientUpdateState.Location);

                    var updatePatientResult =
                        await _mediator.Send(updatePatientCommand, cancellationToken).ConfigureAwait(false);

                    if (updatePatientResult.IsSuccess)
                    {
                        await botClient.SendTextMessageAsync(chatId, "Пациент обновлен добавлен!")
                            .ConfigureAwait(false);
                        await SendCommandsAsync(botClient, chatId);
                    }
                    else
                    {
                        await botClient
                            .SendTextMessageAsync(chatId, "Ошибка добавления пациента. Пожалуйста, попробуйте еще раз.")
                            .ConfigureAwait(false);
                    }

                    patientUpdateState.Step = 0;

                    patientUpdateStates.Remove(chatId);
                    break;
                case "/инфозапись":
                {
                    if (user is null )
                    {
                        await botClient.SendTextMessageAsync(chatId, "Вы не зарегистрированы!").ConfigureAwait(false);
                        return;
                    }

                    var getPatientsCommand = new GetPatientsCommand(userIdStr);
                    var getPatientsResult =
                        await _mediator.Send(getPatientsCommand, cancellationToken).ConfigureAwait(false);

                    if (getPatientsResult.IsSuccess)
                    {
                        var patients = getPatientsResult.Value;
                        if (patients.Any())
                        {
                            var patientNumber = 1;
                            foreach (var patient in patients)
                            {
                                await botClient.SendTextMessageAsync(chatId, $"Запись №{patientNumber++}")
                                    .ConfigureAwait(false);
                                await botClient.SendTextMessageAsync(chatId, $"Пациент: {patient.FullName}")
                                    .ConfigureAwait(false);
                                await botClient.SendTextMessageAsync(chatId, $"Диагноз: {patient.Diagnosis}")
                                    .ConfigureAwait(false);
                                await botClient.SendTextMessageAsync(chatId, $"Дата рождения: {patient.DateOfBirth}")
                                    .ConfigureAwait(false);
                                await botClient.SendTextMessageAsync(chatId, $"Город: {patient.Location}")
                                    .ConfigureAwait(false);
                                    await botClient.SendTextMessageAsync(chatId, "--------------------------------")
                                    .ConfigureAwait(false);
                            }
                        }
                        else
                        {
                            await botClient.SendTextMessageAsync(chatId, "У вас нет записей!").ConfigureAwait(false);
                        }
                    }
                    else
                    {
                        await botClient.SendTextMessageAsync(chatId,
                                "Ошибка получения информации о пациентах. Пожалуйста, попробуйте еще раз.")
                            .ConfigureAwait(false);
                    }

                    break;
                }
                case "/прием":
                {
                    if (user is null)
                    {
                        await botClient.SendTextMessageAsync(chatId, "Вы не зарегистрированы!").ConfigureAwait(false);
                        break;
                    }

                    var getAppointmentsByUserIdCommand = new GetAppointmentsByUserIdCommand(userIdStr);

                    var getAppointmentsByUserIdResult =
                        await _mediator.Send(getAppointmentsByUserIdCommand, cancellationToken).ConfigureAwait(false);

                    if (getAppointmentsByUserIdResult.IsSuccess)
                        foreach (var value in getAppointmentsByUserIdResult.Value)
                        {
                            await botClient.SendTextMessageAsync(chatId, $"Пациент: {value.Patient.FullName}")
                                .ConfigureAwait(false);
                            await botClient.SendTextMessageAsync(chatId, $"Дата приема: {value.Appointment.Date}")
                                .ConfigureAwait(false);
                            await botClient.SendTextMessageAsync(chatId, $"Место приема: {value.Appointment.Location}")
                                .ConfigureAwait(false);
                            await botClient.SendTextMessageAsync(chatId, "--------------------------------")
                                .ConfigureAwait(false);
                        }
                    else
                        await botClient.SendTextMessageAsync(chatId,
                                "Ошибка получения информации о приемах. Пожалуйста, попробуйте еще раз.")
                            .ConfigureAwait(false);

                    break;
                }
                case "/таблица":
                {
                    if (user != null && user.Role == UserRole.Admin)
                        {
                            var getPatientsUsersCommand = new GetPatientsUsersCommand(userIdStr);
                            var getPatientsUsersResult =
                                await _mediator.Send(getPatientsUsersCommand, cancellationToken).ConfigureAwait(false);

                            if (getPatientsUsersResult.IsSuccess)
                            {
                                var patientsUsers = getPatientsUsersResult.Value.PatientsUsers;

                                ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
                                using (var package = new ExcelPackage())
                                {
                                    var worksheet = package.Workbook.Worksheets.Add("Patients Users");

                                    // Add headers
                                    worksheet.Cells[1, 1].Value = "User ID";
                                    worksheet.Cells[1, 2].Value = "User Full Name";
                                    worksheet.Cells[1, 3].Value = "User Phone Number";
                                    worksheet.Cells[1, 4].Value = "Patient ID";
                                    worksheet.Cells[1, 5].Value = "Patient Full Name";
                                    worksheet.Cells[1, 6].Value = "Patient Diagnosis";
                                    worksheet.Cells[1, 7].Value = "Patient Birth Date";
                                    worksheet.Cells[1, 8].Value = "Patient Location";

                                    // Add data
                                    var getPatientsUsersDtos = patientsUsers.ToList();
                                    for (int i = 0; i < getPatientsUsersDtos.Count; i++)
                                    {
                                        var patientUser = getPatientsUsersDtos[i];
                                        worksheet.Cells[i + 2, 1].Value = patientUser.UserId;
                                        worksheet.Cells[i + 2, 2].Value = patientUser.UserFullName;
                                        worksheet.Cells[i + 2, 3].Value = patientUser.UserPhoneNumber;
                                        worksheet.Cells[i + 2, 4].Value = patientUser.PatientId;
                                        worksheet.Cells[i + 2, 5].Value = patientUser.PatientFullName;
                                        worksheet.Cells[i + 2, 6].Value = patientUser.PatientDiagnosis;
                                        worksheet.Cells[i + 2, 7].Value = patientUser.PatientBirthDate?.ToString("yyyy-MM-dd"); // Format if needed
                                        worksheet.Cells[i + 2, 8].Value = patientUser.PatientLocation;
                                    }

                                    // Auto-fit columns
                                    worksheet.Cells.AutoFitColumns();

                                    using (var stream = new MemoryStream())
                                    {
                                        // Save the package to the stream
                                        package.SaveAs(stream);
                                        stream.Position = 0; // Reset the stream position

                                        // Create InputFileStream with the appropriate file name and content type
                                        var fileName = "PatientsUsers.xlsx";
                                        var inputFile = new InputFileStream(stream, fileName);

                                        // Send the Excel file to the user
                                        await botClient.SendDocumentAsync(message.Chat.Id, inputFile)
                                            .ConfigureAwait(false);
                                    }
                                }
                            }
                            else
                            {
                                await botClient.SendTextMessageAsync(chatId, "Нет информации для создания таблицы")
                                    .ConfigureAwait(false);
                            }
                        }

                    break;
                }
                case "/сздприем":
                    if (user != null && user.Role == UserRole.Admin)
                    {
                        appointmentState.Step = 1;
                        await botClient.SendTextMessageAsync(chatId, "Введите ID пациента:").ConfigureAwait(false);
                    }

                    break;
                case var _ when appointmentState.Step == 1:
                    appointmentState.PatientId = Guid.Parse(message.Text);
                    appointmentState.Step = 2;
                    await botClient.SendTextMessageAsync(chatId, "Введите место приема:").ConfigureAwait(false);
                    break;
                case var _ when appointmentState.Step == 2:
                    appointmentState.Location = message.Text;
                    appointmentState.Step = 3;
                    await botClient.SendTextMessageAsync(chatId,
                        "Введите дату и время приема в формате ДД/MM/ГОД ЧАС:МИН (Например - " +
                        "10.03.2024 12:10").ConfigureAwait(false);
                    break;
                case var _ when appointmentState.Step == 3:
                    appointmentState.Date = message.Text;

                    if (!DateTime.TryParseExact(appointmentState.Date, "dd.MM.yyyy HH:mm",
                            CultureInfo.InvariantCulture, DateTimeStyles.None, out var appointmentDate))
                    {
                        await botClient.SendTextMessageAsync(chatId, "Неверный формат даты!").ConfigureAwait(false);
                        appointmentState.Step = 3;
                        await botClient.SendTextMessageAsync(chatId,
                            "Введите дату и время приема в формате ДД/MM/ГОД ЧАС:МИН (Например - " +
                            "10.03.2024 12:10").ConfigureAwait(false);
                        return;
                    }

                    var date = appointmentDate.ToUniversalTime();

                    var createAppointmentCommand = new CreateAppointmentCommand(user.Id, appointmentState.PatientId,
                        date, appointmentState.Location);

                    var createAppointmentResult =
                        await _mediator.Send(createAppointmentCommand, cancellationToken).ConfigureAwait(false);

                    if (createAppointmentResult.IsSuccess)
                        await botClient.SendTextMessageAsync(chatId, "Прием успешно добавлен!").ConfigureAwait(false);
                    else
                        await botClient
                            .SendTextMessageAsync(chatId, "Ошибка добавления приема. Пожалуйста, попробуйте еще раз.")
                            .ConfigureAwait(false);

                    appointmentState.Step = 0;
                    break;
                default:
                {
                    await botClient.SendTextMessageAsync(chatId, "Неизвестная команда! Напишите /start")
                        .ConfigureAwait(false);
                    break;
                }
            }
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
        }
    }

    private static async Task<bool> RegistrationsUserCommandAsync(ITelegramBotClient botClient,
        UserRegistrationState registrationState, User? user, long chatId)
    {
        if (registrationState.FullName != null || user is not null)
        {
            await botClient.SendTextMessageAsync(chatId, "Вы уже зарегистрированы!").ConfigureAwait(false);
            return true;
        }

        registrationState.Step = 1; // Start registration process
        await botClient.SendTextMessageAsync(chatId, "Введите ваше ФИО:").ConfigureAwait(false);
        return false;
    }

    private async Task<bool> UpdatePatientCommandAsync(ITelegramBotClient botClient,
        CancellationToken cancellationToken, User? user,
        long chatId, string userIdStr, Message message, PatientUpdateState patientUpdateState)
    {
        if (user is null)
        {
            await botClient.SendTextMessageAsync(chatId, "Вы не зарегистрированы!").ConfigureAwait(false);
            return true;
        }

        var getPatientsCommand = new GetPatientsCommand(userIdStr);
        var getPatientsResult =
            await _mediator.Send(getPatientsCommand, cancellationToken).ConfigureAwait(false);

        if (!getPatientsResult.IsSuccess)
        {
            await botClient.SendTextMessageAsync(chatId,
                    "Ошибка получения информации о пациентах. Пожалуйста, попробуйте еще раз.")
                .ConfigureAwait(false);
            return true;
        }

        var patients = getPatientsResult.Value.ToList();
        if (!patients.Any())
        {
            await botClient.SendTextMessageAsync(chatId, "У вас нет записей для обновления!")
                .ConfigureAwait(false);
            return true;
        }

        // Parse the input for patient selection
        var inputParts = message.Text.Split(' ');
        var patientNumber = -1;

        if (inputParts.Length < 2 || !int.TryParse(inputParts[1], out patientNumber) || patientNumber < 1 ||
            patientNumber > patients.Count)
        {
            await botClient.SendTextMessageAsync(chatId,
                    "Неправильный номер записи. Пожалуйста, выберите корректный номер. Чтобы узнать нужный номер напишите /инфозапись")
                .ConfigureAwait(false);
            return true;
        }

        if (patientNumber == -1)
        {
            await botClient
                .SendTextMessageAsync(chatId,
                    "Неправильный номер записи. Пожалуйста, выберите корректный номер.")
                .ConfigureAwait(false);
            return true;
        }

        var selectedPatient = patients[patientNumber - 1];

        patientUpdateState.PatiendId = selectedPatient.Id;

        // Logic for updating the selected patient
        await botClient
            .SendTextMessageAsync(chatId, $"Вы выбрали для обновления пациента: {selectedPatient.FullName}")
            .ConfigureAwait(false);

        patientUpdateState.Step = 1;

        await botClient.SendTextMessageAsync(chatId, "Введите новое ФИО пациента:").ConfigureAwait(false);
        return false;
    }

    private static async Task<bool> StartCommandAsync(ITelegramBotClient botClient, User? user, long chatId)
    {
        if (user is null)
        {
            userResponses[chatId] = new List<string>();
            await botClient.SendTextMessageAsync(chatId, "Здравствуйте!").ConfigureAwait(false);
            await botClient.SendTextMessageAsync(chatId, "Вы не зарегистрированы!").ConfigureAwait(false);
            await botClient.SendTextMessageAsync(chatId, "Для регистрации введите /регистрация")
                .ConfigureAwait(false);
            return true;
        }

        await botClient.SendTextMessageAsync(chatId, $"Здравствуйте, {user.Fullname}!")
            .ConfigureAwait(false);
        await SendCommandsAsync(botClient, chatId).ConfigureAwait(false);
        if (user.Role == UserRole.Admin)
        {
            await botClient.SendTextMessageAsync(chatId, "/таблица").ConfigureAwait(false);
            await botClient.SendTextMessageAsync(chatId, "/сздприем").ConfigureAwait(false);
        }

        return false;
    }

    private static async Task SendCommandsAsync(ITelegramBotClient botClient, long chatId)
    {
        await botClient.SendTextMessageAsync(chatId, "Доступные комманды:").ConfigureAwait(false);
        await botClient.SendTextMessageAsync(chatId, "/запись - записаться на прием")
            .ConfigureAwait(false);
        await botClient.SendTextMessageAsync(chatId, "/прием - активные приемы").ConfigureAwait(false);
        await botClient.SendTextMessageAsync(chatId, "/инфо - информация о Вас").ConfigureAwait(false);
        await botClient.SendTextMessageAsync(chatId, "/обнинфо - обновить информацию о Вас")
            .ConfigureAwait(false);
        await botClient.SendTextMessageAsync(chatId, "/обнзапись - обновить информацию о записях")
            .ConfigureAwait(false);
        await botClient.SendTextMessageAsync(chatId, "/инфозапись - информация о Ваших записях")
            .ConfigureAwait(false);
    }
}