using PersonalHomepage.Models;

namespace PersonalHomepage.Services;

/// <summary>
/// 用户资料服务接口
/// </summary>
public interface IUserProfileService
{
    /// <summary>
    /// 获取用户资料
    /// </summary>
    Task<UserProfile?> GetProfileAsync(int id);

    /// <summary>
    /// 获取默认用户资料（ID=1）
    /// </summary>
    Task<UserProfile?> GetDefaultProfileAsync();

    /// <summary>
    /// 更新用户资料
    /// </summary>
    Task<UserProfile?> UpdateProfileAsync(int id, UserProfile profile);

    /// <summary>
    /// 增加访问次数
    /// </summary>
    Task IncrementVisitCountAsync(int id);
}
