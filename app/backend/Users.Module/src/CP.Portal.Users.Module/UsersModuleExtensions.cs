using CP.Core.Contracts;
using CP.Portal.Users.Module.Data;
using CP.Portal.Users.Module.Data.Domain;

using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CP.Portal.Users.Module
{
    public static class UsersModuleExtensions
    {
        public static IServiceCollection AddUserModuleServices(
            this IServiceCollection services,
            ConfigurationManager config
            )
        {
            services.AddModuleValidators(typeof(UsersModuleExtensions).Assembly);

            string? connectionString = config.GetConnectionString("UsersConnectionString");

            services.AddDbContext<UserDbContext>(opt => {
                opt
                .UseNpgsql(connectionString)
                .UseSnakeCaseNamingConvention()
                .UseAsyncSeeding(async (db, isFirstRun, ct) => {
                    var ctx = (UserDbContext)db;

                    if (!await ctx.AppUsers.AnyAsync(ct))
                    {
                        var user1 = new AppUser
                        {
                            UserName = "cgarcia",
                            Email = "cristobal.garcia@gmail.com",
                            FullName = "Cristobal Garcia",
                            NormalizedEmail = "CRISTOBAL.GARCIA@GMAIL.COM",
                            NormalizedUserName = "CGARCIA",
                            SecurityStamp = Guid.NewGuid().ToString(),
                            ConcurrencyStamp = Guid.NewGuid().ToString()
                        };

                        var password = "NetUniversity@90";
                        var hasher = new PasswordHasher<AppUser>();
                        user1.PasswordHash = hasher.HashPassword(user1, password);

                        var user2 = new AppUser
                        {
                            UserName = "jperez",
                            Email = "juan.perez@gmail.com",
                            FullName = "Juan Perez",
                            NormalizedEmail = "JUAN.PEREZ@GMAIL.COM",
                            NormalizedUserName = "JPEREZ",
                            SecurityStamp = Guid.NewGuid().ToString(),
                            ConcurrencyStamp = Guid.NewGuid().ToString()
                        };

                        user2.PasswordHash = hasher.HashPassword(user1, password);

                        await ctx.AppUsers.AddRangeAsync([ user1, user2 ], ct);
                        await ctx.SaveChangesAsync(ct);
                    }
                });
            });

            services.AddIdentityCore<AppUser>().AddEntityFrameworkStores<UserDbContext>();

            return services;
        }
    }
}
