using Microsoft.EntityFrameworkCore;
using PZ17_Tregubova.Data;
using PZ17_Tregubova.Middleware;
using PZ17_Tregubova.Repositories;
using PZ17_Tregubova.Services;

namespace PZ17_Tregubova
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();

            builder.Services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(
                    builder.Configuration.GetConnectionString("DefaultConnection")
                )
            );
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            builder.Services.AddScoped(
                typeof(IRepository<>),
                typeof(Repository<>)
            );

            builder.Services.AddScoped<IMemberService, MemberService>();

            builder.Services.AddScoped<IRoomService, RoomService>();

            builder.Services.AddScoped<ITaskService, TaskService>();

            builder.Services.AddScoped<IExecutionService, ExecutionService>();

            var app = builder.Build();

            app.UseMiddleware<ExceptionMiddleware>();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
