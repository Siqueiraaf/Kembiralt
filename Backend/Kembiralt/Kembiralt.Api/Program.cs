using Kembiralt.Application.DTOs;
using Kembiralt.Api.Middlewares;
using Kembiralt.Application.Services;
using Kembiralt.Infrastructure;
using Kembiralt.Infrastructure.Data;
using System.Reflection;
using System.Text.Json.Serialization;
using Serilog;
using Serilog.Formatting.Json;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSerilog(config => config
    .MinimumLevel.Information()
    .MinimumLevel.Override("Microsoft.AspNetCore", Serilog.Events.LogEventLevel.Warning)
    .MinimumLevel.Override("Microsoft.EntityFrameworkCore", Serilog.Events.LogEventLevel.Warning)
    .Enrich.FromLogContext()
    .Enrich.WithProperty("Aplicacao", "Kembiralt.Api")
    .WriteTo.Console(new JsonFormatter()));

builder.Services
    .AddControllers()
    .AddJsonOptions(options =>
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Kembiralt API",
        Version = "v1",
        Description = "Contratação de pacotes de serviços de experiência do cliente, " +
            "com checkout em duas etapas e pagamento via Pix, cartão de crédito " +
            "(em até 3x sem juros), cartão de débito ou boleto. O preço mora no " +
            "backend, a criação é idempotente e o pagamento padrão é uma simulação " +
            "identificada (gateway mock), com adapter Pagsmile sandbox atrás da " +
            "mesma interface."
    });

    var xml = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var caminhoXml = Path.Combine(AppContext.BaseDirectory, xml);
    if (File.Exists(caminhoXml))
        options.IncludeXmlComments(caminhoXml);
});

var connectionString = builder.Configuration.GetConnectionString("Default") ?? "Data Source=kembiralt.db";
builder.Services.AddInfrastructure(connectionString);
builder.Services.AddScoped<PacoteService>();
builder.Services.AddScoped<ContratacaoService>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("frontend", policy =>
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod());
});

var app = builder.Build();

app.UseSerilogRequestLogging(options =>
{
    options.EnrichDiagnosticContext = (diagnostico, http) =>
        diagnostico.Set("TraceId", http.TraceIdentifier);
});

app.UseMiddleware<TratamentoErrosMiddleware>();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<KembiraltDbContext>();
    db.Database.EnsureCreated();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("frontend");
app.MapControllers();
app.Run();
