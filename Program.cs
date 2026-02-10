using Microsoft.AspNetCore.Components.Server;
using Microsoft.EntityFrameworkCore;
using PersonalHomepage.Components;
using PersonalHomepage.Data;
using PersonalHomepage.Services;

var builder = WebApplication.CreateBuilder(args);

// 配置 Railway 端口
var port = Environment.GetEnvironmentVariable("PORT") ?? "5000";
builder.WebHost.UseUrls($"http://+:{port}");

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// 添加数据库上下文 - 配置为使用 Railway 持久化存储或本地文件
var dbPath = Environment.GetEnvironmentVariable("DATABASE_PATH") ?? "personalhomepage.db";
var connectionString = $"Data Source={dbPath}";
builder.Services.AddDbContextFactory<AppDbContext>(options =>
    options.UseSqlite(connectionString));

// 添加用户资料服务
builder.Services.AddScoped<IUserProfileService, UserProfileService>();

// 添加留言服务
builder.Services.AddScoped<IGuestMessageService, GuestMessageService>();

// 添加认证服务
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddCascadingAuthenticationState();

var app = builder.Build();

// 确保数据库已创建并初始化默认管理员
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    var authService = scope.ServiceProvider.GetRequiredService<IAuthService>();

    dbContext.Database.EnsureCreated();

    // 初始化默认管理员账户（仅第一次运行时创建）
    // 默认账户：admin / Admin@123456
    await authService.InitializeDefaultAdminAsync("admin", "Admin@123456", "管理员");
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may put it into production scenarios, see https://aka.ms/aspnetcore/hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
