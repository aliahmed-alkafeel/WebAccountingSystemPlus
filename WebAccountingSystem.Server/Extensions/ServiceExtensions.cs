using AccountingSystem.Data;
using AccountingSystem.Entities;
using AccountingSystem.Interfaces;
using AccountingSystem.Repositories.Implementations;
using AccountingSystem.Repositories.Interfaces;
using AccountingSystem.Services.Implementations;
using AccountingSystem.Services.Interfaces;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using NLog;
using RestaurantManagement.Areas.Dashboard.Services;
using System.Text;
using WebAccountingSystem.Server.Entities.ConfigurationModels;
using WebAccountingSystem.Server.Filters;
using WebAccountingSystem.Server.Validators;
using WebAccountingSystem.Server.Validators.Employees;

namespace AccountingSystem.Extensions
{
    public static class ServiceExtensions
    {
        public static void ConfigureAllServices(this WebApplicationBuilder builder)
        {

            builder.Services.ConfigureApplicationServices();
            builder.Services.ConfigureFilters();
            builder.Services.AddAuthentication();
            builder.Services.ConfigureIdentity();
            builder.Services.ConfigureJWT(builder.Configuration);
            builder.Services.AddJwtConfiguration(builder.Configuration);
            builder.Services.ConfigureCors();
            builder.Services.ConfigureIISIntegration();
            builder.Services.ConfigureSqlContext(builder.Configuration);
            builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
                .AddCookie(options =>
                {
                    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
                    options.Events.OnRedirectToLogin = context =>
                    {
                        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                        return Task.CompletedTask;
                    };
                    options.Events.OnRedirectToAccessDenied = context =>
                    {
                        context.Response.StatusCode = StatusCodes.Status403Forbidden;
                        return Task.CompletedTask;
                    };
                });
            builder.Services.AddControllers(config =>
            {
                config.RespectBrowserAcceptHeader = true;
                config.ReturnHttpNotAcceptable = true;
            }).AddXmlDataContractSerializerFormatters();
            builder.Services.AddControllers(config =>
            {
                config.RespectBrowserAcceptHeader = true;
                config.ReturnHttpNotAcceptable = true;
            })
            .AddXmlDataContractSerializerFormatters()
            .AddCustomCSVFormatter();

            builder.Services.AddValidators();
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            builder.Services.AddSingleton<ILoggerManager, LoggerManager>();
            builder.Services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
        }

        private static void ConfigureApplicationServices(this IServiceCollection services)
        {
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IPasswordHasher<Employee>, PasswordHasher<Employee>>();
            services.AddScoped<ICategoryService, CategoryService>();
            services.AddScoped<IItemService, ItemService>();
            services.AddScoped<ICurrencyService, CurrencyService>();
            services.AddScoped<IAccountsTreeService, AccountsTreesService>();
            services.AddScoped<IBillService, BillService>();
            services.AddScoped<IVoucherService, VoucherService>();
            services.AddScoped<ReportService>();
            services.AddScoped<IEmployeeService, EmployeeService>();
            services.AddScoped<IGroupService, GroupService>();
        }
        private static void ConfigureFilters(this IServiceCollection services)
        {
            services.AddScoped<ValidateOriginFilter>();
        }

        public static void ConfigureIdentity(this IServiceCollection services)
        {
            services.AddIdentity<Employee, IdentityRole<Guid>>(o =>
            {
                o.Password.RequireDigit = true;
                o.Password.RequireLowercase = false;
                o.Password.RequireUppercase = false;
                o.Password.RequireNonAlphanumeric = false;
                o.Password.RequiredLength = 6;
                o.User.RequireUniqueEmail = true;
                o.ClaimsIdentity.UserIdClaimType = "sub";
                o.ClaimsIdentity.UserNameClaimType = "name";
                o.ClaimsIdentity.RoleClaimType = "role";

            })
            .AddEntityFrameworkStores<AccountantDbContext>()
            .AddErrorDescriber<ArabicIdentityErrorDescriber>()
            .AddDefaultTokenProviders();
        }
        public static void ConfigureJWT(this IServiceCollection services, IConfiguration configuration)
        {
            var jwtConfiguration = new JwtConfiguration();
            configuration.Bind(jwtConfiguration.Section, jwtConfiguration);
            var secretKey = Environment.GetEnvironmentVariable("SECRET");
            services.AddAuthentication(opt =>
            {
                opt.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                opt.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(opt =>
            {
                opt.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = jwtConfiguration.ValidIssuer,
                    ValidAudience = jwtConfiguration.ValidAudience,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)),
                    NameClaimType = "name",
                    RoleClaimType = "role",
                };
                opt.MapInboundClaims = false;
            });
        }
        private static void ConfigureCors(this IServiceCollection services) =>
        services.AddCors(options =>
        {
            options.AddPolicy("CorsPolicy", builder =>
            builder.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
        });
        private static void ConfigureIISIntegration(this IServiceCollection services) =>
            services.Configure<IISOptions>(options => {});


        private static void ConfigureSqlContext(this IServiceCollection services, IConfiguration configuration) =>
            services.AddDbContext<AccountantDbContext>(options =>
                options.UseSqlServer(
                    configuration.GetConnectionString("DefaultConnection")));
        public static IMvcBuilder AddCustomCSVFormatter(this IMvcBuilder builder) =>
         builder.AddMvcOptions(config => config.OutputFormatters.Add(new
         CsvOutputFormatter()));
        public static void AddValidators(this IServiceCollection services)
        {
            services.AddValidatorsFromAssemblyContaining<CreateEmployeeValidator>();
            services.PostConfigure<MvcOptions>(options =>
            {
                options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
            });
            services.PostConfigure<ApiBehaviorOptions>(options =>
            {
                options.InvalidModelStateResponseFactory = RequestValidation.InvalidBindingResponse;
            });
        }
        public static void AddJwtConfiguration(this IServiceCollection services,
        IConfiguration configuration)
        {
            services.Configure<JwtConfiguration>("JwtSettings", configuration.GetSection("JwtSettings"));
            services.Configure<JwtConfiguration>("JwtSettings2", configuration.GetSection("JwtSettings2"));

        }
    }
}
