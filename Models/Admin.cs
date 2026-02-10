namespace PersonalHomepage.Models;

/// <summary>
/// 管理员模型
/// </summary>
public class Admin
{
    /// <summary>
    /// 管理员ID
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// 用户名
    /// </summary>
    public string Username { get; set; } = string.Empty;

    /// <summary>
    /// 密码哈希
    /// </summary>
    public string PasswordHash { get; set; } = string.Empty;

    /// <summary>
    /// 昵称
    /// </summary>
    public string DisplayName { get; set; } = string.Empty;

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreatedDate { get; set; } = DateTime.Now;

    /// <summary>
    /// 最后登录时间
    /// </summary>
    public DateTime? LastLoginDate { get; set; }
}
