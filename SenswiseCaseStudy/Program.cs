
using FluentValidation.AspNetCore;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SenswiseCaseStudy.Features;

namespace SenswiseCaseStudy
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);


            builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));
            builder.Services.AddControllers();

            //builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(Handlers).Assembly));
            //builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(Program).Assembly));
            //builder.Services.AddMediatR(typeof(Program).Assembly);

            builder.Services.AddMediatR(cfg =>
            {
                // register from the assembly that contains your handlers
                cfg.RegisterServicesFromAssembly(typeof(Program).Assembly);
                cfg.RegisterServicesFromAssembly(typeof(Handlers).Assembly); // add this if your handlers are in another project
            });

            builder.Services.AddControllers()
    .AddFluentValidation(fv => fv.RegisterValidatorsFromAssemblyContaining<Program>());

            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();


            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            using (var scope = app.Services.CreateScope())
            {
                var mediator = scope.ServiceProvider.GetService<IMediator>();
                Console.WriteLine(mediator != null ? "IMediator registered" : "IMediator NOT registered");
            }

            app.Run();
        }
    }
}
