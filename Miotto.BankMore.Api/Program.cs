using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Miotto.BankMore.Api.Behaviors;
using Miotto.BankMore.Api.Configurations;
using Miotto.BankMore.Application.Validators;
using Miotto.BankMore.Domain.Interfaces;
using Miotto.BankMore.Domain.Interfaces.Repositories;
using Miotto.BankMore.Domain.Services;
using Miotto.BankMore.Infra;
using Miotto.BankMore.Infra.Repositories;
using System.Reflection;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddHttpContextAccessor();

#region Swagger
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Version = "v1",
        Title = "Conta Corrente API"
    });

    var xmlFilename = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    options.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, xmlFilename));

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description =
                        "JWT Authorization Header - utilizado com Bearer Authentication.\r\n\r\n" +
                        "Digite 'Bearer' [espaço] e então seu token no campo abaixo.\r\n\r\n" +
                        "Exemplo (informar sem as aspas): 'Bearer 12345abcdef'",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer",
        BearerFormat = "JWT",
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

#endregion

#region FluentValidation + Behavior
builder.Services.AddValidatorsFromAssemblyContaining<CreateContaValidator>();
builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
#endregion

builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));

#region Services

builder.Services.AddScoped<ContextMiddleware>();

builder.Services.AddScoped<IContaRepository, ContaRepository>();
builder.Services.AddScoped<IMovimentoRepository, MovimentoRepository>();
builder.Services.AddScoped<ITransferenciaRepository, TransferenciaRepository>();
builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();
builder.Services.AddScoped<IIdempotenciaRepository, IdempotenciaRepository>();

builder.Services.AddScoped<ITokenService, TokenService>();

#endregion

builder.Services.AddDbContext<BankMoreContext>(opt => opt.UseSqlServer(builder.Configuration.GetConnectionString("BankMoreContextConnection")));

#region AuthorizationConfigs

var jwtSettings = builder.Configuration.GetSection("JwtSettings");
var secretKey = jwtSettings.GetValue<string>("Key");

if (string.IsNullOrEmpty(secretKey))
{
    throw new Exception(jwtSettings.Value);
}

builder.Services.AddScoped<ITokenService, TokenService>();

builder.Services.AddAuthorization();

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(x =>
    {
        x.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtSettings["Issuer"],
            ValidateAudience = true,
            ValidAudience = jwtSettings["Audience"],
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            RefreshBeforeValidation = true,
            SaveSigninToken = false,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey))
        };

        x.Events = new JwtBearerEvents
        {
            OnTokenValidated = async context =>
            {
                var userId = context.Principal?.FindFirst("userId")?.Value;
                var contaId = context.Principal?.FindFirst("contaId")?.Value;

                if (string.IsNullOrEmpty(userId))
                {
                    context.Fail("User ID could not be validated.");
                    return;
                }
                if (string.IsNullOrEmpty(contaId))
                {
                    context.Fail("Account ID could not be validated.");
                    return;
                }

                var serviceProvider = context.HttpContext.RequestServices;

                var contaRepository = serviceProvider.GetRequiredService<IContaRepository>();
                var conta = await contaRepository.GetAsync(Guid.Parse(contaId));

                if (conta is null)
                {
                    throw new SecurityTokenException("INVALID_ACCOUNT");
                }

                if (!conta.IsActive)
                {
                    throw new SecurityTokenException("INACTIVE_ACCOUNT");
                }
            }
        };
    });

#endregion

var app = builder.Build();

#region Handle Exception

app.UseExceptionHandler(exceptionApp =>
{
    exceptionApp.Run(async context =>
    {
        context.Response.ContentType = "application/json";

        var exception = context.Features.Get<IExceptionHandlerFeature>()?.Error;

        if (exception is SecurityTokenException validationEx)
        {
            var problem = new
            {
                Status = 401,
                Title = "Não autorizado",
                Detail = "Token inválido"
            };

            context.Response.StatusCode = ((dynamic)problem).Status;
            await context.Response.WriteAsJsonAsync(problem);
        }
    });
});

#endregion

#region Database Migrations

using var provider = app.Services.CreateScope();
var context = provider.ServiceProvider.GetRequiredService<BankMoreContext>();
context.Database.Migrate();

#endregion

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

#region Authorization Configs

app.UseAuthentication();
app.UseAuthorization();

#endregion

app.UseMiddleware<ContextMiddleware>();

app.MapControllers();

app.Run();
