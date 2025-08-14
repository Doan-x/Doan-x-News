using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using ReadNewsAPI.AuthorizationHandlers;
using ReadNewsAPI.AutoMapper;
using ReadNewsAPI.DbContexts;
using ReadNewsAPI.Helpers;
using ReadNewsAPI.Mails;
using ReadNewsAPI.Models;
using ReadNewsAPI.Repository;
using ReadNewsAPI.Repository.Implemention;
using ReadNewsAPI.Services;
using ReadNewsAPI.Services.Implemention;
using System.Text;

namespace ReadNewsAPI.Infrastructure;

public static class Infrastructure
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // Add authentication
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, options =>
            {
                
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ClockSkew = TimeSpan.Zero,
                    ValidIssuer = configuration["Jwt:Issuer"],
                    ValidAudience = configuration["Jwt:Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:Key"]!))
                };
            });
        // Add AutoMapper
        services.AddAutoMapper(typeof(ProfileMapping).Assembly);

        // Add DbContext
        services.AddDbContext<NewsDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

        services.Configure<JwtSetting>(configuration.GetSection("Jwt"));


        // Add Repositories
        services.AddTransient<IUserRepository, UserRepository>();
        services.AddTransient<ITokenRepository, TokenRepository>();
        services.AddTransient<IArticleRepository, ArticleRepository>();
        services.AddTransient<ICategoryRepository, CategoryRepository>();

      

        // Add services
        services.AddTransient<IUserService, UserService>();
        services.AddTransient<ITokenService, TokenService>();

        services.AddTransient<ICategoryService, CategoryService>();

        services.AddTransient<IGenericRepository<Tag, int>, GenericInterfaceRepository<Tag, int>>();
        services.AddTransient<ITagService, TagService>();
        services.AddTransient<IArticleService, ArticleService>();

        services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();

        services.AddTransient<IStatisticsReportServices, StatisticsReportServices>();


        //Add Mail Settings
        services.Configure<MailSettings>(configuration.GetSection("MailSetting"));

        services.AddTransient<IMailServices, MailServices>();

        return services;
    }
    
    public static IServiceCollection AddPolicyAuthorization(this IServiceCollection services)
    {
        services.AddAuthorization(options =>
        {
            options.AddPolicy("AdminOrOwner", policy =>
                policy.Requirements.Add(new AdminOrOwnerRequirement()));
            options.AddPolicy("OwnerOnly", policy =>
                policy.Requirements.Add(new OwnerOnlyRequirement()));
        });
        services.AddSingleton<IAuthorizationHandler, AdminOrOwnerHandler>();
        services.AddSingleton<IAuthorizationHandler, OwnerOnlyHandler>();
        return services;
    }
}
