//Where we setup dependency container and DI
using System.Runtime.CompilerServices;
using System.Text;

using CP.Portal.Movies.Module;
using CP.Portal.Movies.Module.Data;
using CP.Portal.Users.Module;
using CP.Portal.Users.Module.Data;

using FastEndpoints;

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddMovieServices(builder.Configuration);
builder.Services.AddUserModuleServices(builder.Configuration);
//Create an instance of the application builder, setup and prepare environment, is the kestrel that is the
//.net core web server and also set up env variables, di, login, etc
builder.Services.AddOpenApi();
//Document or register services to generate the openapi documentation, but by default is Json, you cna use Swagger or Scalar
builder.Services.AddFastEndpoints();

var jwtSecret = builder.Configuration["Auth:JwtSecret"]!;
var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret));

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.RequireHttpsMetadata = false;
        options.SaveToken = true;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = key,
            ClockSkew = TimeSpan.Zero
        };
    });

builder.Services.AddAuthorization();

var app = builder.Build();
app.UseAuthentication();
app.UseAuthorization();
//Prepare the container to be executed or prepare the application to be executed
//app is a class that combines execution and management, and we can modify to add new services configurations
//so is like the middleware, we can add that kind of behavior here

await using (var scope = app.Services.CreateAsyncScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<MovieDbContext>();
    await dbContext.Database.MigrateAsync();

    var userDbContext = scope.ServiceProvider.GetRequiredService<UserDbContext>();
    await userDbContext.Database.MigrateAsync();
}

app.UseFastEndpoints();
app.Run();
//Initialize the container and start listening for requests
