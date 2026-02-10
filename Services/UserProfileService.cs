using Microsoft.EntityFrameworkCore;
using PersonalHomepage.Data;
using PersonalHomepage.Models;

namespace PersonalHomepage.Services;

/// <summary>
/// 用户资料服务实现
/// </summary>
public class UserProfileService : IUserProfileService
{
    private readonly IDbContextFactory<AppDbContext> _dbContextFactory;

    public UserProfileService(IDbContextFactory<AppDbContext> dbContextFactory)
    {
        _dbContextFactory = dbContextFactory;
    }

    /// <summary>
    /// 获取用户资料
    /// </summary>
    public async Task<UserProfile?> GetProfileAsync(int id)
    {
        using var context = _dbContextFactory.CreateDbContext();
        return await context.UserProfiles.FindAsync(id);
    }

    /// <summary>
    /// 获取默认用户资料（ID=1）
    /// </summary>
    public async Task<UserProfile?> GetDefaultProfileAsync()
    {
        return await GetProfileAsync(1);
    }

    /// <summary>
    /// 更新用户资料
    /// </summary>
    public async Task<UserProfile?> UpdateProfileAsync(int id, UserProfile profile)
    {
        using var context = _dbContextFactory.CreateDbContext();

        var existing = await context.UserProfiles.FindAsync(id);
        if (existing == null) return null;

        existing.Nickname = profile.Nickname;
        existing.AvatarUrl = profile.AvatarUrl;
        existing.Signature = profile.Signature;
        existing.Location = profile.Location;
        existing.Gender = profile.Gender;
        existing.Birthday = profile.Birthday;
        existing.Occupation = profile.Occupation;
        existing.Company = profile.Company;
        existing.School = profile.School;
        existing.Hobbies = profile.Hobbies;
        existing.Bio = profile.Bio;
        existing.QrCodeUrl = profile.QrCodeUrl;
        existing.Email = profile.Email;
        existing.WeChatId = profile.WeChatId;
        existing.UpdatedDate = DateTime.Now;

        await context.SaveChangesAsync();
        return existing;
    }

    /// <summary>
    /// 增加访问次数
    /// </summary>
    public async Task IncrementVisitCountAsync(int id)
    {
        using var context = _dbContextFactory.CreateDbContext();

        var profile = await context.UserProfiles.FindAsync(id);
        if (profile != null)
        {
            profile.VisitCount++;
            await context.SaveChangesAsync();
        }
    }
}
