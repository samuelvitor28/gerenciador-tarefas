using System.Text.Json.Serialization;
using GerenciadorTarefas.Api.Data;
using GerenciadorTarefas.Api.DTOs;
using GerenciadorTarefas.Api.Repositories;
using GerenciadorTarefas.Api.Services;
using GerenciadorTarefas.Api.Services.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers(options =>
{
    options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
})
.AddJsonOptions(options =>
{
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.InvalidModelStateResponseFactory = context =>
    {
        var detalhes = context.ModelState.Values
            .SelectMany(v => v.Errors)
            .Select(e => string.IsNullOrWhiteSpace(e.ErrorMessage)
                ? "Valor informado em formato inválido."
                : e.ErrorMessage)
            .ToList();

        var erro = new ErrorResponseDto
        {
            StatusCode = StatusCodes.Status400BadRequest,
            Erro = "Dados inválidos",
            Mensagem = detalhes.FirstOrDefault() ?? "Os dados enviados na requisição são inválidos.",
            Detalhes = detalhes
        };

        return new BadRequestObjectResult(erro);
    };
});

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? "Data Source=gerenciador_tarefas.db";

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(connectionString));

builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();
builder.Services.AddScoped<ICategoriaRepository, CategoriaRepository>();
builder.Services.AddScoped<ITarefaRepository, TarefaRepository>();

builder.Services.AddScoped<IUsuarioService, UsuarioService>();
builder.Services.AddScoped<ICategoriaService, CategoriaService>();
builder.Services.AddScoped<ITarefaService, TarefaService>();

builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Gerenciador de Tarefas API",
        Version = "v1",
        Description = "API REST para gerenciamento de usuários, categorias e tarefas."
    });
});

var app = builder.Build();

app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        var exception = context.Features.Get<IExceptionHandlerFeature>()?.Error;

        var (statusCode, erro, mensagem, detalhes) = exception switch
        {
            ValidacaoException ex => (
                StatusCodes.Status400BadRequest,
                "Dados inválidos",
                ex.Message,
                ex.Detalhes),
            NaoEncontradoException ex => (
                StatusCodes.Status404NotFound,
                "Recurso não encontrado",
                ex.Message,
                (List<string>?)null),
            ConflitoException ex => (
                StatusCodes.Status409Conflict,
                "Conflito de regra de negócio",
                ex.Message,
                (List<string>?)null),
            _ => (
                StatusCodes.Status500InternalServerError,
                "Erro interno do servidor",
                "Ocorreu um erro inesperado ao processar a requisição.",
                (List<string>?)null)
        };

        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/json";

        await context.Response.WriteAsJsonAsync(new ErrorResponseDto
        {
            StatusCode = statusCode,
            Erro = erro,
            Mensagem = mensagem,
            Detalhes = detalhes
        });
    });
});

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    dbContext.Database.Migrate();
}

app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "Gerenciador de Tarefas API v1");
});

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
