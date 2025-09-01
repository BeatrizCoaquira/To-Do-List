var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "To-Do List API",
        Version = "v1",
        Description = "API RESTful para gestionar una lista de tareas pendientes",
        Contact = new Microsoft.OpenApi.Models.OpenApiContact
        {
            Name = "Equipo de Desarrollo",
            Email = "desarrollo@ejemplo.com"
        }
    });
});

// Agregar controladores
builder.Services.AddControllers();

// Registrar el servicio de tareas
builder.Services.AddScoped<To_Do_List.Services.ITaskService, To_Do_List.Services.TaskService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Mapear controladores
app.MapControllers();

// Inicializar datos de ejemplo al arrancar la aplicación
using (var scope = app.Services.CreateScope())
{
    var taskService = scope.ServiceProvider.GetRequiredService<To_Do_List.Services.ITaskService>();
    taskService.InitializeSampleData();
}

app.Run();