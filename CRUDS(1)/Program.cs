using BLL.Interface;
using BLL.Repository;
using DAL.Contexts;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using PL.Controllers;
using PL.Mapping;
using System;
using System.IO;

namespace CRUDS_1_
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            var dbPath = Path.Combine(AppContext.BaseDirectory, "MyDatabase.db");
            var connectionString = $"Data Source={dbPath}";
            builder.Services.AddDbContext<CRUDSDbContext>(options =>
                options.UseSqlite(connectionString)); 
            builder.Services.AddScoped(typeof(ICrudsRepository<>), typeof(CrudsRepository<>));
            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.AddAutoMapper(E=>E.AddProfile( new CRUDSProfile()));
            var app = builder.Build();
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI(c =>
                {
                    c.SwaggerEndpoint("/swagger/v1/swagger.json", "CRUDS API V1");
                });
            }
            app.UseHttpsRedirection();
            app.UseAuthorization();
            app.MapControllers();
            app.Run();
        }
    }
}
