using PropostaService.Adapters.Outbound.Persistence;
using PropostaService.Adapters.Inbound.Api;
using PropostaService.Adapters.Outbound.Messaging;
using PropostaService.Application;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    var scheme = new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Informe o token JWT. Exemplo: Bearer {seu_token}",
        Reference = new OpenApiReference
        {
            Type = ReferenceType.SecurityScheme,
            Id = "Bearer",
        },
    };

    options.AddSecurityDefinition("Bearer", scheme);
    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        [scheme] = Array.Empty<string>()
    });
});

builder.Services.AddPropostaPersistence(builder.Configuration);

builder.Services.AddSingleton<IClock, SystemClock>();
builder.Services.AddScoped<CriarPropostaUseCase>();
builder.Services.AddScoped<ListarPropostasUseCase>();
builder.Services.AddScoped<ObterPropostaPorIdUseCase>();
builder.Services.AddScoped<AlterarStatusPropostaUseCase>();

builder.Services.AddSingleton<IEventPublisher, RabbitMqPublisher>();
builder.Services.AddHostedService<OutboxPublisherWorker>();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        var issuer = builder.Configuration["JWT:Issuer"];
        var audience = builder.Configuration["JWT:Audience"];
        var signingKey = builder.Configuration["JWT:SigningKey"];

        if (string.IsNullOrWhiteSpace(signingKey))
        {
            throw new InvalidOperationException("JWT:SigningKey não configurado");
        }

        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = !string.IsNullOrWhiteSpace(issuer),
            ValidIssuer = issuer,
            ValidateAudience = !string.IsNullOrWhiteSpace(audience),
            ValidAudience = audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(signingKey)),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromMinutes(2),
        };
    });

builder.Services.AddAuthorization();

var app = builder.Build();

var runMigrations = string.Equals(builder.Configuration["RUN_MIGRATIONS"], "true", StringComparison.OrdinalIgnoreCase);
if (runMigrations)
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<PropostaDbContext>();
    db.Database.Migrate();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthentication();
app.UseAuthorization();

app.MapGet("/health", () => Results.Ok(new { status = "ok" }))
    .WithName("Health")
    .WithOpenApi();

app.MapGet("/", () => app.Environment.IsDevelopment()
    ? Results.Redirect("/swagger")
    : Results.Redirect("/health"));

app.MapPost("/auth/token", (TokenRequest request) =>
{
    var configuredUser = builder.Configuration["Auth:Username"];
    var configuredPass = builder.Configuration["Auth:Password"];

    if (string.IsNullOrWhiteSpace(configuredUser) || string.IsNullOrWhiteSpace(configuredPass))
    {
        return Results.Problem("Auth:Username/Auth:Password não configurados", statusCode: StatusCodes.Status500InternalServerError);
    }

    if (!string.Equals(request.Username, configuredUser, StringComparison.Ordinal) ||
        !string.Equals(request.Password, configuredPass, StringComparison.Ordinal))
    {
        return Results.Unauthorized();
    }

    var issuer = builder.Configuration["JWT:Issuer"];
    var audience = builder.Configuration["JWT:Audience"];
    var signingKey = builder.Configuration["JWT:SigningKey"];

    if (string.IsNullOrWhiteSpace(signingKey))
    {
        return Results.Problem("JWT:SigningKey não configurado", statusCode: StatusCodes.Status500InternalServerError);
    }

    var now = DateTimeOffset.UtcNow;
    var claims = new List<Claim>
    {
        new(JwtRegisteredClaimNames.Sub, request.Username),
        new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString("N")),
    };

    var token = new JwtSecurityToken(
        issuer: string.IsNullOrWhiteSpace(issuer) ? null : issuer,
        audience: string.IsNullOrWhiteSpace(audience) ? null : audience,
        claims: claims,
        notBefore: now.UtcDateTime,
        expires: now.AddHours(2).UtcDateTime,
        signingCredentials: new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(signingKey)),
            SecurityAlgorithms.HmacSha256));

    var jwt = new JwtSecurityTokenHandler().WriteToken(token);
    return Results.Ok(new { access_token = jwt, token_type = "Bearer", expires_in = 7200 });
})
.WithName("AuthToken")
.WithOpenApi();

var propostas = app.MapGroup("/propostas").RequireAuthorization();

propostas.MapPost("", async (CriarPropostaRequest request, CriarPropostaUseCase useCase, CancellationToken ct) =>
{
    var result = await useCase.ExecuteAsync(request, ct);
    return Results.Created($"/propostas/{result.Id}", result);
})
.WithName("CriarProposta")
.WithOpenApi();

propostas.MapGet("", async (int? skip, int? take, ListarPropostasUseCase useCase, CancellationToken ct) =>
{
    var result = await useCase.ExecuteAsync(skip ?? 0, take ?? 10, ct);
    return Results.Ok(result);
})
.WithName("ListarPropostas")
.WithOpenApi();

propostas.MapGet("/{id:guid}", async (Guid id, ObterPropostaPorIdUseCase useCase, CancellationToken ct) =>
{
    var result = await useCase.ExecuteAsync(id, ct);
    return result is null ? Results.NotFound() : Results.Ok(result);
})
.WithName("ObterPropostaPorId")
.WithOpenApi();

propostas.MapPut("/{id:guid}/status", async (Guid id, AlterarStatusPropostaRequest request, AlterarStatusPropostaUseCase useCase, CancellationToken ct) =>
{
    var result = await useCase.ExecuteAsync(id, request, ct);
    return Results.Ok(result);
})
.WithName("AlterarStatusProposta")
.WithOpenApi();

app.Run();

record TokenRequest(string Username, string Password);
