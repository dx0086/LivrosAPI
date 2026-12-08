using System.Text;
using LivrosAPI.Contexts;
using LivrosAPI.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.OpenApi;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

string conexao = builder.Configuration.GetConnectionString("Chapter") ?? "";

builder.Services.AddDbContext<ChapterContext>(opcoes =>
    opcoes.UseMySQL(conexao));

builder.Services.AddScoped<UsuarioRepository>();
builder.Services.AddScoped<LivroRepository>();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(opcoes =>
    {
        opcoes.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Emissor"],
            ValidAudience = builder.Configuration["Jwt:Audiencia"],
            IssuerSigningKey = new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(
                System.Text.Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Chave"]!))
        };
    });

builder.Services.AddControllers();
builder.Services.AddOpenApi(opcoes =>
{
    opcoes.AddDocumentTransformer((documento, contexto, cancelar) =>
    {
        documento.Info = new OpenApiInfo
        {
            Title = "LivrosAPI - Sistema Chapter",
            Version = "v1",
            Description = "API RESTful para gerenciamento de acervo de livros e autenticação de usuários via JWT."
        };

        documento.Components ??= new OpenApiComponents();
        documento.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();
        documento.Components.SecuritySchemes["Bearer"] =  new OpenApiSecurityScheme
        {
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",
            Description = "Insira o token JWT gerado no POST /api/login."
        };
        documento.Security ??= new List<OpenApiSecurityRequirement>();
        documento.Security.Add(new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference("Bearer", documento)] = new List<string>()         
        });
        return Task.CompletedTask;
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(opcoes =>
        opcoes.SwaggerEndpoint("/openapi/v1.json", "LivrosAPI"));
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();