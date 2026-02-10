namespace PersonalHomepage.Models;

/// <summary>
/// 用户个人资料模型
/// </summary>
public class UserProfile
{
    /// <summary>
    /// 用户ID
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// 昵称
    /// </summary>
    public string Nickname { get; set; } = string.Empty;

    /// <summary>
    /// 头像URL
    /// </summary>
    public string? AvatarUrl { get; set; }

    /// <summary>
    /// 个性签名
    /// </summary>
    public string? Signature { get; set; }

    /// <summary>
    /// 所在地
    /// </summary>
    public string? Location { get; set; }

    /// <summary>
    /// 性别
    /// </summary>
    public string? Gender { get; set; }

    /// <summary>
    /// 生日
    /// </summary>
    public DateTime? Birthday { get; set; }

    /// <summary>
    /// 职业
    /// </summary>
    public string? Occupation { get; set; }

    /// <summary>
    /// 公司/组织
    /// </summary>
    public string? Company { get; set; }

    /// <summary>
    /// 学校
    /// </summary>
    public string? School { get; set; }

    /// <summary>
    /// 兴趣爱好（逗号分隔）
    /// </summary>
    public string? Hobbies { get; set; }

    /// <summary>
    /// 个人简介
    /// </summary>
    public string? Bio { get; set; }

    /// <summary>
    /// 二维码URL（用于加好友）
    /// </summary>
    public string? QrCodeUrl { get; set; }

    /// <summary>
    /// 联系邮箱
    /// </summary>
    public string? Email { get; set; }

    /// <summary>
    /// 微信号
    /// </summary>
    public string? WeChatId { get; set; }

    /// <summary>
    /// 访问次数
    /// </summary>
    public int VisitCount { get; set; }

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreatedDate { get; set; } = DateTime.Now;

    /// <summary>
    /// 更新时间
    /// </summary>
    public DateTime UpdatedDate { get; set; } = DateTime.Now;

    /// <summary>
    /// 计算年龄
    /// </summary>
    public int? Age => Birthday.HasValue
        ? DateTime.Today.Year - Birthday.Value.Year -
          (DateTime.Today < Birthday.Value.AddYears(DateTime.Today.Year - Birthday.Value.Year) ? 1 : 0)
        : null;

    /// <summary>
    /// 获取星座
    /// </summary>
    public string? Zodiac => GetZodiacSign(Birthday);

    private static string? GetZodiacSign(DateTime? birthday)
    {
        if (!birthday.HasValue) return null;

        int month = birthday.Value.Month;
        int day = birthday.Value.Day;

        return (month, day) switch
        {
            (3, >= 21) or (4, <= 19) => "白羊座",
            (4, >= 20) or (5, <= 20) => "金牛座",
            (5, >= 21) or (6, <= 21) => "双子座",
            (6, >= 22) or (7, <= 22) => "巨蟹座",
            (7, >= 23) or (8, <= 22) => "狮子座",
            (8, >= 23) or (9, <= 22) => "处女座",
            (9, >= 23) or (10, <= 23) => "天秤座",
            (10, >= 24) or (11, <= 22) => "天蝎座",
            (11, >= 23) or (12, <= 21) => "射手座",
            (12, >= 22) or (1, <= 19) => "摩羯座",
            (1, >= 20) or (2, <= 18) => "水瓶座",
            (2, >= 19) or (3, <= 20) => "双鱼座",
            _ => null
        };
    }
}
