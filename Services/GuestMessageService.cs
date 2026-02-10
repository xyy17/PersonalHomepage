using Microsoft.EntityFrameworkCore;
using PersonalHomepage.Data;
using PersonalHomepage.Models;

namespace PersonalHomepage.Services;

/// <summary>
/// 留言服务实现
/// </summary>
public class GuestMessageService : IGuestMessageService
{
    private readonly IDbContextFactory<AppDbContext> _dbContextFactory;

    public GuestMessageService(IDbContextFactory<AppDbContext> dbContextFactory)
    {
        _dbContextFactory = dbContextFactory;
    }

    /// <summary>
    /// 获取所有留言（按时间倒序）
    /// </summary>
    public async Task<List<GuestMessage>> GetAllMessagesAsync()
    {
        using var context = _dbContextFactory.CreateDbContext();
        return await context.GuestMessages
            .Where(m => m.ParentMessageId == null) // 只获取顶级留言
            .OrderByDescending(m => m.CreatedDate)
            .ToListAsync();
    }

    /// <summary>
    /// 获取分页留言
    /// </summary>
    public async Task<(List<GuestMessage> Messages, int TotalCount)> GetMessagesPagedAsync(int page, int pageSize)
    {
        using var context = _dbContextFactory.CreateDbContext();

        var totalCount = await context.GuestMessages
            .Where(m => m.ParentMessageId == null)
            .CountAsync();

        var messages = await context.GuestMessages
            .Where(m => m.ParentMessageId == null)
            .OrderByDescending(m => m.CreatedDate)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (messages, totalCount);
    }

    /// <summary>
    /// 根据ID获取留言
    /// </summary>
    public async Task<GuestMessage?> GetMessageByIdAsync(int id)
    {
        using var context = _dbContextFactory.CreateDbContext();
        return await context.GuestMessages.FindAsync(id);
    }

    /// <summary>
    /// 添加留言
    /// </summary>
    public async Task<GuestMessage> AddMessageAsync(GuestMessage message)
    {
        using var context = _dbContextFactory.CreateDbContext();

        message.CreatedDate = DateTime.Now;
        message.IsRead = false;
        message.LikeCount = 0;
        message.ReplyCount = 0;

        context.GuestMessages.Add(message);
        await context.SaveChangesAsync();

        return message;
    }

    /// <summary>
    /// 删除留言
    /// </summary>
    public async Task<bool> DeleteMessageAsync(int id)
    {
        using var context = _dbContextFactory.CreateDbContext();

        var message = await context.GuestMessages.FindAsync(id);
        if (message == null) return false;

        // 如果有回复，也一起删除
        var replies = await context.GuestMessages
            .Where(m => m.ParentMessageId == id)
            .ToListAsync();

        context.GuestMessages.RemoveRange(replies);
        context.GuestMessages.Remove(message);
        await context.SaveChangesAsync();

        return true;
    }

    /// <summary>
    /// 点赞留言
    /// </summary>
    public async Task<bool> LikeMessageAsync(int id)
    {
        using var context = _dbContextFactory.CreateDbContext();

        var message = await context.GuestMessages.FindAsync(id);
        if (message == null) return false;

        message.LikeCount++;
        await context.SaveChangesAsync();

        return true;
    }

    /// <summary>
    /// 标记为已读
    /// </summary>
    public async Task MarkAsReadAsync(int id)
    {
        using var context = _dbContextFactory.CreateDbContext();

        var message = await context.GuestMessages.FindAsync(id);
        if (message != null)
        {
            message.IsRead = true;
            await context.SaveChangesAsync();
        }
    }

    /// <summary>
    /// 获取未读留言数量
    /// </summary>
    public async Task<int> GetUnreadCountAsync()
    {
        using var context = _dbContextFactory.CreateDbContext();
        return await context.GuestMessages
            .CountAsync(m => !m.IsRead);
    }

    /// <summary>
    /// 获取回复留言
    /// </summary>
    public async Task<List<GuestMessage>> GetRepliesAsync(int parentMessageId)
    {
        using var context = _dbContextFactory.CreateDbContext();
        return await context.GuestMessages
            .Where(m => m.ParentMessageId == parentMessageId)
            .OrderBy(m => m.CreatedDate)
            .ToListAsync();
    }
}
