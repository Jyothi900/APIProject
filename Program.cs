using APIProject.Controllers;
using APIProject.Data;
using APIProject.Interface;
using APIProject.Models;
using APIProject.Models.APIProject.Models;
using APIProject.Repository;
using APIProject.Service;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Numerics;
using System.Text;

namespace APIProject
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

           
            builder.Services.AddDbContext<IndustryContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
            
            builder.Services.AddScoped<IIndustryAPI<Industry>,IndustryRepository>();
            builder.Services.AddScoped<IOperation<Industry>, IndustryRepository>();
            builder.Services.AddScoped<IndustryService>();

            builder.Services.AddScoped<IIndustryAPI<Employee>, EmployeeRepository>();
            builder.Services.AddScoped<IOperation<Employee>, EmployeeRepository>();
            builder.Services.AddScoped<EmployeeService>();


            builder.Services.AddScoped<IIndustryAPI<User>, UserRepository>();
            builder.Services.AddScoped<IOperation<User>, UserRepository>();
            builder.Services.AddScoped<UserService>();

            builder.Services.AddScoped<IIndustryAPI<Company>, CompanyRepository>();
            builder.Services.AddScoped<IOperation<Company>, CompanyRepository>();
            builder.Services.AddScoped<CompanyService>();

            builder.Services.AddScoped<IToken, TokenService>();

            builder.Services.AddScoped<IUser, UserRepository>();

            builder.Services.AddScoped<IFindDetails, FindDetailsService>();


            builder.Services.AddControllers()
                   .AddJsonOptions(opt => opt.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles);
            builder.Services.AddControllers();


           
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.AddAuthentication("Bearer");

                 // Configure JWT Authentication
            builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(
                            Encoding.UTF8.GetBytes(builder.Configuration["TokenKey"]!)),
                        ValidateIssuer = false,
                        ValidateAudience = false
                    };
                });

            // Swagger with JWT support
            builder.Services.AddSwaggerGen(c =>
            {
                c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.Http,
                    Scheme = "Bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    Description = "JWT Authorization header using the Bearer scheme."
                });
                c.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference
                            {
                                Type = ReferenceType.SecurityScheme,
                                Id = "Bearer"
                            }
                        },
                        Array.Empty<string>()
                    }
                });
            });
            var app = builder.Build();

           
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthentication();
            app.UseAuthorization();
            

            app.MapControllers();

            app.Run();
        }
    }
}
