
using CP.Core.Contracts.Core;
using CP.Portal.Users.Module.Data.Domain;

using Microsoft.AspNetCore.Identity;

namespace CP.Portal.Users.Module.Endpoints.CreateUser;

public sealed class CreateUserRequestValidator : IValidator<CreateUserRequest>
{
    public IEnumerable<ValidationError> Validate(CreateUserRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Email))
        {
            yield return new ValidationError(
                nameof(request.Email),
                "Email is required."
            );
        }

        if (string.IsNullOrWhiteSpace(request.Password))
        {
            yield return new ValidationError(
                nameof(request.Password),
                "Password is required."
            );
        }
    }
}
internal class CreateUserEndpoint(UserManager<AppUser> userManager) : ValidatedEndpoint<CreateUserRequest>
{
    private readonly UserManager<AppUser> UserManager = userManager;
    public override void Configure()
    {
        Post("/api/users");
        AllowAnonymous();
    }

    protected override async Task OnValidatedAsync(CreateUserRequest req, CancellationToken ct)
    {
        var newUser = new AppUser
        {
            Email = req.Email,
            UserName = req.Email,
            FullName = req.FullName
        };

        await UserManager.CreateAsync(newUser, req.Password);

        await Send.OkAsync();
    }
}
