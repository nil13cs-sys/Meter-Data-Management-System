using MDMS.Data;
using MDMS.Data.Repositories;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;
using MDMS.Repository;
using MDMS.Data.Repository;

namespace MDMS
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);


            // Add services to the container.
            builder.Services.AddDbContext<MdmsContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("ConnectionDB"));
            });
            builder.Services.AddControllers();
            //Add CORS
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowUI", policy =>
                {
                    policy.WithOrigins("https://localhost:7204") // your UI project's URL
                          .AllowAnyHeader()
                          .AllowAnyMethod();
                });
            });

            // Register Repository
            builder.Services.AddScoped<IConsumer, ConsumerRepo>();
            builder.Services.AddScoped<ISmartMeter, SmartMeterRepo>();
            builder.Services.AddScoped<IOrgUnit, OrgUnitRepo>();
            builder.Services.AddScoped<ITariff, TariffRepo>();
            builder.Services.AddScoped<ITariffList, TariffListRepo>();
            builder.Services.AddScoped<ITariffSlab, TariffSlabRepo>();
            builder.Services.AddScoped<IConsumerMeterData, ConsumerMeterDataRepo>();
            builder.Services.AddScoped<IBilling, BillingRepo>();
            builder.Services.AddScoped<IZone, ZoneRepo>();
            builder.Services.AddScoped<IUser, UserRepo>();
            builder.Services.AddScoped<ISubstation, SubstationRepo>();
            builder.Services.AddScoped<IFeeder, FeederRepo>();
            builder.Services.AddScoped<IDTR, DTRRepo>();
            builder.Services.AddScoped<IRequest, RequestRepo>();
            builder.Services.AddScoped<IWallet, WalletRepo>();


            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();

            // Add Swagger with JWT Support
            builder.Services.AddSwaggerGen(options =>
            {
                options.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "MDMS API",
                    Version = "v1",
                    Description = "MDMS Management API with JWT Authentication"
                });

                // Add JWT Bearer Authorization definition
                options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.ApiKey,
                    Scheme = "Bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    Description = "Enter 'Bearer' [space] and then your token.\n\nExample: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
                });

                // Apply to all endpoints
                options.AddSecurityRequirement(new OpenApiSecurityRequirement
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


            // JWT Authentication Configuration
            var jwtSettings = builder.Configuration.GetSection("Jwt");
            var key = Encoding.ASCII.GetBytes(jwtSettings["Key"]);

            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = jwtSettings["Issuer"],
                    ValidAudience = jwtSettings["Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(key)
                };
            });
            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();
            app.UseCors("AllowUI");
            app.UseAuthentication();
            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}

