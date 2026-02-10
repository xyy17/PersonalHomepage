using Microsoft.AspNetCore.Components.Server;
using Microsoft.AspNetCore.Components.Server.Protected;
using Microsoft.EntityFrameworkCore;
using PersonalHomepage.Data;
using PersonalHomepage.Models;
using System.Security.Cryptography;
using System.Text;

namespace PersonalHomepage.Services;

/// <summary>
/// 认证服务实现
/// </summary>
public class AuthService : IAuthService
{
    private readonly IDbContextFactory<AppDbContext> _contextFactory;
    private readonly PersistentComponentState _persistentState;
    private const string AdminKey = "AdminId";

    public AuthService(IDbContextFactory<AppDbContext> contextFactory, PersistentComponentState persistentState)
    {
        _contextFactory = contextFactory;
        _persistentState = persistentState;
    }

    /// <summary>
    /// 登录
    /// </summary>
    public async Task<bool> LoginAsync(string username, string password)
    {
        using var context = _contextFactory.CreateDbContext();

        var admin = await context.Admins.FirstOrDefaultAsync(a => a.Username == username);
        if (admin == null) return false;

        var hash = HashPassword(password);
        if (admin.PasswordHash != hash) return false;

        // 保存登录状态
        _persistentState.PersistAsJson(AdminKey, admin.Id);

        // 更新最后登录时间
        admin.LastLoginDate = DateTime.Now;
        await context.SaveChangesAsync();

        return true;
    }

    /// <summary>
    /// 登出
    /// </summary>
    public Task LogoutAsync()
    {
        _persistentState.Persist(AdminKey, string.Empty);
        return Task.CompletedTask;
    }

    /// <summary>
    /// 检查是否已登录
    /// </summary>
    public async Task<bool> IsAuthenticatedAsync()
    {
        var adminId = await _persistentState.GetAsync<int?>(AdminKey);
        return adminId.HasValue && adminId.Value > 0;
    }

    /// <summary>
    /// 获取当前登录的管理员
    /// </summary>
    public async Task<string?> GetCurrentAdminNameAsync()
    {
        var adminId = await _persistentState.GetAsync<int?>(AdminKey);
        if (!adminId.HasValue || adminId.Value <= 0) return null;

        using var context = _contextFactory.CreateDbContext();
        var admin = await context.Admins.FindAsync(adminId.Value);
        return admin?.DisplayName;
    }

    /// <summary>
    /// 初始化默认管理员账户
    /// </summary>
    public async Task InitializeDefaultAdminAsync(string username, string password, string displayName)
    {
        using var context = _contextFactory.CreateDbContext();

        var exists = await context.Admins.AnyAsync();
        if (exists) return;

        var admin = new Admin
        {
            Username = username,
            PasswordHash = HashPassword(password),
            DisplayName = displayName
        };

        context.Admins.Add(admin);
        await context.SaveChangesAsync();
    }

    /// <summary>
    /// 验证管理员权限
    /// </summary>
    public async Task<bool> IsAdminAsync()
    {
        return await IsAuthenticatedAsync();
    }

    private string HashPassword(string password)
    {
        using var sha256 = SHA256.Create();
        var bytes = Encoding.UTF8.GetBytes(password);
        var hash = sha256.ComputeHash(bytes);
        return Convert.ToBase64String(hash);
    }
}
