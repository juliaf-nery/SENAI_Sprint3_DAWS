using System.Reflection;
using System.Text;
using System.Text.Json.Serialization;
using desafio_sprint3.Data;
using desafio_sprint3.DTOs;
using desafio_sprint3.Middleware;
using desafio_sprint3.Repositories;
using desafio_sprint3.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddJsonOptions(o =>
    {
        o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    })
    .ConfigureApiBehaviorOptions(o =>
    {
        o.InvalidModelStateResponseFactory = contexto =>
        {
            var erros = contexto.ModelState
                .Where(e => e.Value != null && e.Value.Errors.Count > 0)
                .SelectMany(e => e.Value!.Errors.Select(x =>
                    string.IsNullOrWhiteSpace(x.ErrorMessage)
                        ? $"Valor inválido para o campo '{e.Key}'."
                        : x.ErrorMessage))
                .Distinct()
                .ToList();

            return new BadRequestObjectResult(new ErroResponse(400, "Dados inválidos.", erros));
        };
    });

// Banco de dados
var connectionString = builder.Configuration.GetConnectionString("ConexaoPadrao");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));


builder.Services.AddScoped<ICategoriaRepository, CategoriaRepository>();
builder.Services.AddScoped<IProdutoRepository, ProdutoRepository>();
builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();
builder.Services.AddScoped<IPedidoRepository, PedidoRepository>();

builder.Services.AddScoped<ICategoriaService, CategoriaService>();
builder.Services.AddScoped<IProdutoService, ProdutoService>();
builder.Services.AddScoped<IUsuarioService, UsuarioService>();
builder.Services.AddScoped<IPedidoService, PedidoService>();
builder.Services.AddScoped<ITokenService, TokenService>();

// Autenticação JWT
var jwtKey = builder.Configuration["Jwt:Key"];
if (string.IsNullOrWhiteSpace(jwtKey) || jwtKey.Length < 32)
    throw new InvalidOperationException("Configure 'Jwt:Key' no appsettings.json com pelo menos 32 caracteres.");

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(o =>
    {
        o.MapInboundClaims = false;

        o.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidateAudience = true,
            ValidAudience = builder.Configuration["Jwt:Audience"],
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromMinutes(1),
            NameClaimType = "name",
            RoleClaimType = "role"
        };

        // 401 e 403
        o.Events = new JwtBearerEvents
        {
            OnChallenge = contexto =>
            {
                contexto.HandleResponse();
                return ErroMiddleware.Escrever(contexto.HttpContext, 401,
                    "Não autenticado. Envie um token JWT válido no cabeçalho Authorization.");
            },
            OnForbidden = contexto =>
                ErroMiddleware.Escrever(contexto.HttpContext, 403,
                    "Você não tem permissão para acessar este recurso.")
        };
    });

builder.Services.AddAuthorization();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(o =>
{
    o.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "API Lanchonete EdeDoce",
        Version = "v1",
        Description = "API REST do Sistema de Pedidos de Lanchonete: cardápio, pedidos, autenticação JWT e perfis (Admin/Cliente)."
    });

    var arquivoXml = Path.Combine(AppContext.BaseDirectory, $"{Assembly.GetExecutingAssembly().GetName().Name}.xml");
    if (File.Exists(arquivoXml))
        o.IncludeXmlComments(arquivoXml);

    o.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description = "Cole apenas o token JWT (sem a palavra Bearer). Obtenha-o em POST /api/auth/login."
    });

    o.AddSecurityRequirement(documento => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", documento)] = new List<string>()
    });
});

var app = builder.Build();

// Primeiro da fila: captura qualquer erro e devolve o JSON padronizado
app.UseMiddleware<ErroMiddleware>();

// Dados iniciais (somente se o banco estiver vazio e as migrations já aplicadas)
using (var escopo = app.Services.CreateScope())
{
    await DbSeeder.SemearAsync(escopo.ServiceProvider);
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseDefaultFiles();
app.UseStaticFiles();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.Run();
