using PersonalHomepage.Models;

namespace PersonalHomepage.Services;

/// <summary>
/// 留言服务接口
/// </summary>
public interface IGuestMessageService
{
    /// <summary>
    /// 获取所有留言（按时间倒序）
    /// </summary>
    Task<List<GuestMessage>> GetAllMessagesAsync();

    /// <summary>
    /// 获取分页留言
    /// </summary>
    Task<(List<GuestMessage> Messages, int TotalCount)> GetMessagesPagedAsync(int page, int pageSize);

    /// <summary>
    /// 根据ID获取留言
    /// </summary>
    Task<GuestMessage?> GetMessageByIdAsync(int id);

    /// <summary>
    /// 添加留言
    /// </summary>
    Task<GuestMessage> AddMessageAsync(GuestMessage message);

    /// <summary>
    /// 删除留言
    /// </summary>
    Task<bool> DeleteMessageAsync(int id);

    /// <summary>
    /// 点赞留言
    /// </summary>
    Task<bool> LikeMessageAsync(int id);

    /// <summary>
    /// 标记为已读
    /// </summary>
    Task MarkAsReadAsync(int id);

    /// <summary>
    /// 获取未读留言数量
    /// </summary>
    Task<int> GetUnreadCountAsync();

    /// <summary>
    /// 获取回复留言
    /// </summary>
    Task<List<GuestMessage>> GetRepliesAsync(int parentMessageId);
}
