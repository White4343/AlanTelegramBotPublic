using AlanTelegramBotV2.Extensions;
using MediatR;

namespace AlanTelegramBotV2.Users.RegisterUser;

public sealed class RegisterUserEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("users/register",
                async (HttpContext httpContext, RegisterUserCommand command, IMediator mediator) =>
                    await mediator.Send(command, httpContext.RequestAborted).ConfigureAwait(false))
            .WithTags("Users")
            .WithOpenApi();
    }
}