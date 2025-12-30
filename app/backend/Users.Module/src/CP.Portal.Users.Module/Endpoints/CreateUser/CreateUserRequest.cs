namespace CP.Portal.Users.Module.Endpoints.CreateUser;

public sealed record CreateUserRequest(string FullName, string Email, string Password);