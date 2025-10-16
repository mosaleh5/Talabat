using AutoMapper;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StackExchange.Redis;
using Talabat.core.Entities;
using Talabat.core.Entities.Identity;
using Talabat.core.Repository;
using Talabat.Errors;
using Talabat.Extensions;
using Talabat.Helpers;
using Talabat.Middlewares;
using Talabat.Repository;
using Talabat.Repository.Data;
using Talabat.Repository.Identity;

namespace Talabat
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Configuration.AddAppConfigurations(builder.Environment);

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.AddDbContext<StoreContext>(options =>
            {
                options.UseSqlServer(
                builder.Configuration.GetConnectionString("DefaultConnection"),
                   sqlOptions =>
                   {
                       sqlOptions.EnableRetryOnFailure(5, TimeSpan.FromSeconds(10), null);
                   }
                );

            });
            builder.Services.AddDbContext<AppIdentityDbContext>(Options=>
            {
                Options.UseSqlServer(builder.Configuration.GetConnectionString("IdentityConnection"));
            });
            builder.Services.AddSingleton<IConnectionMultiplexer>(Options=>
            {
                var connection = builder.Configuration.GetConnectionString("RedisConnection");
                return ConnectionMultiplexer.Connect(connection);   
            });
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.ApplicationServices();
            builder.Services.AddIdentityServices(builder.Configuration);
            builder.Services.AddCors(Options=>
            {
                Options.AddPolicy("MyPolicy", options =>
                {
                    options.AllowAnyHeader();
                    options.AllowAnyMethod();
                    options.WithOrigins(builder.Configuration["FrontBaseUrl"]);
                });
            });

            var app = builder.Build();
            #region ubdate-Database 
            //StoreContext dbContext = new StoreContext();
            //await dbContext.Database.MigrateAsync();
            using var scope = app.Services.CreateScope();//syntax sugar 
                                                         //Gruop of services lifetime
            var services = scope.ServiceProvider;
            //services its self 
            var LoggerFactory = services.GetRequiredService<ILoggerFactory>();
            try
            {
              
               
                var dbContext = services.GetRequiredService<StoreContext>();
                //Ask CLR For Creating opject From DbContext Explicity 
                await dbContext.Database.MigrateAsync(); //Ubdate-DataBase 
                                                         //scope.Dispose(); you can use try catch 
                var IdentityDbcontext = services.GetRequiredService<AppIdentityDbContext>();
                await IdentityDbcontext.Database.MigrateAsync();
                var UserManager = services.GetRequiredService<UserManager<AppUser>>();
                await AppIdentityDbContextSeed.SeedUserAsync(UserManager);
                await StoreContextSeed.SeedAsync(dbContext);
            }
            catch (Exception ex)
            {
                var Logger = LoggerFactory.CreateLogger<Program>();
                Logger.LogError(ex, "An Error Occured during Appling the Migraiton");
                
            }

            #endregion
            #region DataSeeding

            #endregion
            app.UseMiddleware<ExceptionMiddleWare>();

            // Configure the HTTP request pipeline.
            app.UseMiddleware<ExceptionMiddleWare>();

            if (app.Environment.IsDevelopment())
            {
                app.UseSwaggerMiddlewares();
            }
            app.UseStaticFiles();
            app.UseStatusCodePagesWithReExecute("/errors/{0}");
            app.UseHttpsRedirection();
            app.UseCors("MyPolicy");
            app.UseAuthentication();
            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
