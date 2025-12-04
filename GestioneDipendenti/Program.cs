using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.InMemory;
using GestioneDipendenti.Data;
using GestioneDipendenti.Repositories;
public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        builder.Services.AddDbContext<AppDbContext>
        (
            options => options.UseInMemoryDatabase("ImpiegatoDB")
        );
        builder.Services.AddCors(options =>
        {
            options.AddPolicy("CourseAngular", builder =>
            {
                builder.WithOrigins("http://localhost:4200")
                       .AllowAnyMethod()
                       .AllowAnyHeader();
            });
        });
        //Aggiunge un impiegato Repository alla dependency injection
        builder.Services.AddScoped<InterfacciaImpiegatoRepository, ImpiegatoRepository>();
        builder.Services.AddControllers();
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();
        var app = builder.Build();
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "GestioneDipendenti API V1");
                c.RoutePrefix = string.Empty;
            });
        }
        app.UseCors("CourseAngular");
        app.MapControllers();
        app.Run();
    }
}