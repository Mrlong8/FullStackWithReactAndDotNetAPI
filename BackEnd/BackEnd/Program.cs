
using BackEnd.Data;
using BackEnd.Models;
using BackEnd.Resources;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Localization.Routing;
using Microsoft.Extensions.Localization;
using System.Globalization;

namespace BackEnd
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // ghi log vào file
            builder.Logging.AddFile("Logs/api-{Date}.txt");

            // Add services to the container.
            builder.Services.AddControllers().AddDataAnnotationsLocalization();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            builder.Services.AddSwaggerGen(); // thêm 

            // 1. Đăng ký dịch vụ Localization
            builder.Services.AddLocalization(options => options.ResourcesPath = "Resources");
            // 2. Cấu hình các ngôn ngữ hỗ trợ 
            var supportedCultures = new[]
            {
                    new CultureInfo("en-US"),
                    new CultureInfo("vi-VN"),
                };

            var localizationOptions = new RequestLocalizationOptions
            {
                DefaultRequestCulture = new RequestCulture("vi-VN"),
                SupportedCultures = supportedCultures,
                SupportedUICultures = supportedCultures
            };

            localizationOptions.RequestCultureProviders = new List<IRequestCultureProvider>
            {
                new RouteDataRequestCultureProvider() { Options = localizationOptions }
            };
            // Đăng ký trực tiếp Singleton để LocalizationPipeline tiêm (Inject) được vào tham số
            builder.Services.AddSingleton(localizationOptions);

            // 3. Đăng ký dịch vụ LocService để tiêm (Inject) vào Controller
            builder.Services.AddSingleton<LocService>();

            // Đăng ký Custom Store dùng Dapper cho Identity
            builder.Services.AddTransient<IUserStore<AppUser>, UserStore>();
            builder.Services.AddTransient<IRoleStore<AppRole>, RoleStore>();

            // Đăng ký dịch vụ Identity Core
            builder.Services.AddIdentity<AppUser, AppRole>()
                .AddDefaultTokenProviders();

            //2.Cấu hình quy tắc mật khẩu 
            builder.Services.Configure<IdentityOptions>(opt =>
            {
                opt.Password.RequireDigit = true;
                opt.Password.RequireLowercase = false;
                opt.Password.RequireNonAlphanumeric = false;
                opt.Password.RequireUppercase = false;
                opt.Password.RequiredLength = 6;
                opt.Password.RequiredUniqueChars = 1;
            });

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.UseSwagger(); // thêm
                app.UseSwaggerUI();// thêm
            }

            // Kích hoạt đa ngôn ngữ cho HTTP Request Pipeline
            app.UseRequestLocalization();

            app.UseHttpsRedirection();

            app.UseAuthentication();// phần xác thực (Authentication) phải nằm trước phần phân quyền (Authorization)
            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
