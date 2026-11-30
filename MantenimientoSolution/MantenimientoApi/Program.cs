using Mantenimiento.Application;
using Mantenimiento.Infrastructure;
using MantenimientoApi.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// 1. Registrar servicios de las otras capas
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddWebAPI();

var app = builder.Build();

// 2. Activar el middleware de excepciones globales al inicio del pipeline
app.UseExceptionHandler();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    // app.MapOpenApi();
}
app.UseHttpsRedirection();
// app.UseAuthorization();
app.MapControllers();
app.Run();
