namespace PersonalHomepage.Services;

/// <summary>
/// 认证服务接口
/// </summary>
public interface IAuthService
{
    /// <summary>
    /// 登录
    /// </summary>
    Task<bool> LoginAsync(string username, string password);

    /// <summary>
    /// 登出
    /// </summary>
    Task LogoutAsync();

    /// <summary>
    /// 检查是否已登录
    /// </summary>
    Task<bool> IsAuthenticatedAsync();

    /// <summary>
    /// 获取当前登录的管理员
    /// </summary>
    Task<string?> GetCurrentAdminNameAsync();

    /// <summary>
    /// 初始化默认管理员账户
    /// </summary>
    Task InitializeDefaultAdminAsync(string username, string password, string displayName);
}
