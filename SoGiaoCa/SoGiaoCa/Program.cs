using AutoMapper;
using Blazored.LocalStorage;
using HoangThach.AccountShared.Services;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.EntityFrameworkCore;
using MudBlazor.Services;
using SoGiaoCa.Application.Interfaces.Repositories;
using SoGiaoCa.Application.Interfaces.Services;
using SoGiaoCa.Application.Mappers;
using SoGiaoCa.Application.Services;
using SoGiaoCa.Components;
using SoGiaoCa.Infrastructure.Data;
using SoGiaoCa.Infrastructure.Persistence.Repositories;
using static SoGiaoCa.Application.Interfaces.Services.ISharedService;


var builder = WebApplication.CreateBuilder(args);
var services = builder.Services;
// Add MudBlazor services
builder.Services.AddMudServices();

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();
builder.Services.AddScoped<IViTriCongTacService, ViTriCongTacService>();
#region SSO
builder.Services.AddAuthorizationCore();
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddBlazoredLocalStorage();
builder.Services.AddScoped<AuthenticationStateProvider, HoangThach.AccountShared.Services.AuthenticationService>();
builder.Services.AddScoped<HoangThach.AccountShared.Services.AuthenticationService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddHttpClient();
#endregion
var connectionString = builder.Configuration.GetConnectionString("SGCDbContext");
services.AddDbContext<SGCDbContext>(options =>
    options.UseSqlServer(connectionString));

var apiSSOBaseUrl = builder.Configuration["APISSO"];

builder.Services.AddHttpClient<ISharedService, SharedService>(client =>
{
    client.BaseAddress = new Uri(apiSSOBaseUrl);
});

// 1. Đăng ký Repository (SCoped - Bắt buộc phải có để giải quyết lỗi)
builder.Services.AddScoped<IViTriCongTacRepository, ViTriCongTacRepository>();

// 2. Đăng ký Service (Scoped - Cần thiết cho các logic nghiệp vụ)
builder.Services.AddScoped<IViTriCongTacService, ViTriCongTacService>();


// --- SỬA ĐỔI CẤU HÌNH AUTO MAPPER ---


var applicationAssembly = typeof(MappingProfile).Assembly;

// 1. Đăng ký Configuration Expression: 
// Định nghĩa cấu hình ánh xạ của bạn
var configExpression = new MapperConfigurationExpression();
configExpression.AddProfile(new MappingProfile()); // Thêm Profile vào Expression

// 2. Đăng ký MapperConfiguration (IConfigurationProvider)
// Phải dùng AddSingleton với lambda để có thể gọi provider
builder.Services.AddSingleton<MapperConfiguration>(provider =>
{
    // Lấy ILoggerFactory từ DI (bắt buộc theo hàm tạo của bạn)
    var loggerFactory = provider.GetRequiredService<ILoggerFactory>();

    // Khởi tạo MapperConfiguration với cả hai tham số
    return new MapperConfiguration(configExpression, loggerFactory);
});

// 3. Đăng ký IMapper
// Lấy MapperConfiguration đã đăng ký và tạo IMapper
builder.Services.AddSingleton<IMapper>(provider =>
    provider.GetRequiredService<MapperConfiguration>().CreateMapper(provider.GetService)); // Dùng CreateMapper(provider.GetService)

// --- Kết thúc cấu hình AutoMapper ---

var app = builder.Build();



// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseAuthorization();

app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
