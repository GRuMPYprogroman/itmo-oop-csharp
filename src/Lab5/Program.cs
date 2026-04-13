using Itmo.ObjectOrientedProgramming.Lab5;
using Itmo.ObjectOrientedProgramming.Lab5.Src.Core.Repositories.AccountOperations;
using Itmo.ObjectOrientedProgramming.Lab5.Src.Core.Repositories.AccountRepository;
using Itmo.ObjectOrientedProgramming.Lab5.Src.Core.Repositories.SessionRepository;
using Itmo.ObjectOrientedProgramming.Lab5.Src.Core.Repositories.UserRepository;
using Itmo.ObjectOrientedProgramming.Lab5.Src.Core.Services.AccountServices;
using Itmo.ObjectOrientedProgramming.Lab5.Src.Core.Services.SessionServices;
using Itmo.ObjectOrientedProgramming.Lab5.Src.Core.Services.UserServices;
using Itmo.ObjectOrientedProgramming.Lab5.Src.Infrastructure.Db.PostgreSql;
using Microsoft.Extensions.Options;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

// Файл конфигурации обеспечивает условие, что "системный пароль должен быть параметризуем"
builder.Services.Configure<AuthenticationOptions>(authOptions =>
{
    authOptions.AdminPassword = builder.Configuration["AdminPassword"] ?? string.Empty;
    authOptions.AdminId = int.TryParse(builder.Configuration["AdminId"], out int id) ? id : 0;
});

string? connectionString = builder.Configuration.GetSection("PostgresConnectionString").Value;
if (connectionString is null)
    throw new ArgumentNullException(connectionString);

builder.Services.AddScoped<ISessionRepository>(provider =>
{
    IOptions<AuthenticationOptions> options = provider.GetRequiredService<IOptions<AuthenticationOptions>>();
    return new PostgresSessionRepository(connectionString, options);
});
builder.Services.AddScoped<IAccountOperationsRepository>(_ => new PostgresAccountOperationsRepository(connectionString));
builder.Services.AddScoped<IAccountRepository>(_ => new PostgresAccountRepository(connectionString));
builder.Services.AddScoped<IUserRepository>(_ => new PostgresUserRepository(connectionString));

builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<ISessionService, SessionService>();
builder.Services.AddScoped<IAccountService, AccountService>();

builder.Services.AddHostedService<TimeHostedService>();

WebApplication app = builder.Build();

app.UseHttpsRedirection();

app.MapControllers();

app.Run();
