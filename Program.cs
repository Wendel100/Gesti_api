using Gesti_api.Db;
using Gesti_api.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<IGestiService, GestiService>();
builder.Services.AddScoped<IEmprestimoService, EmprestimoService>();
builder.Services.AddScoped<IEquipamentoService, EquipamentoService>();
builder.Services.AddScoped<IEquipamentoDisponivel, EquipamentoDisponivelService>();
builder.Services.AddDbContext<BancoContext>(Options =>
Options.UseSqlServer(
    builder.Configuration.GetConnectionString("conexao")
)
);
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseSwagger();

app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Gesti_aPI V1.0.4");
    c.RoutePrefix = string.Empty;
});
app.MapControllers();
app.UseCors("AllowReact");
app.Run();