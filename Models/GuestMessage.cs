namespace PersonalHomepage.Models;

/// <summary>
/// 留言消息模型
/// </summary>
public class GuestMessage
{
    /// <summary>
    /// 消息ID
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// 留言者昵称
    /// </summary>
    public string GuestName { get; set; } = string.Empty;

    /// <summary>
    /// 留言者头像URL（可选）
    /// </summary>
    public string? GuestAvatar { get; set; }

    /// <summary>
    /// 留言内容
    /// </summary>
    public string Content { get; set; } = string.Empty;

    /// <summary>
    /// 留言者邮箱（可选）
    /// </summary>
    public string? GuestEmail { get; set; }

    /// <summary>
    /// 留言IP地址（记录用）
    /// </summary>
    public string? IpAddress { get; set; }

    /// <summary>
    /// 留言时间
    /// </summary>
    public DateTime CreatedDate { get; set; } = DateTime.Now;

    /// <summary>
    /// 是否已读
    /// </summary>
    public bool IsRead { get; set; } = false;

    /// <summary>
    /// 点赞数
    /// </summary>
    public int LikeCount { get; set; } = 0;

    /// <summary>
    /// 回复数
    /// </summary>
    public int ReplyCount { get; set; } = 0;

    /// <summary>
    /// 父留言ID（用于回复功能，可选）
    /// </summary>
    public int? ParentMessageId { get; set; }

    /// <summary>
    /// 是否为回复消息
    /// </summary>
    public bool IsReply => ParentMessageId.HasValue;

    /// <summary>
    /// 父留言（导航属性）
    /// </summary>
    public GuestMessage? ParentMessage { get; set; }
}
