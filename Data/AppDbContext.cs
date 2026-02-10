using Microsoft.EntityFrameworkCore;
using PersonalHomepage.Models;

namespace PersonalHomepage.Data;

/// <summary>
/// 应用程序数据库上下文
/// </summary>
public class AppDbContext : DbContext
{
    /// <summary>
    /// 用户资料表
    /// </summary>
    public DbSet<UserProfile> UserProfiles => Set<UserProfile>();

    /// <summary>
    /// 留言表
    /// </summary>
    public DbSet<GuestMessage> GuestMessages => Set<GuestMessage>();

    /// <summary>
    /// 管理员表
    /// </summary>
    public DbSet<Admin> Admins => Set<Admin>();

    /// <summary>
    /// 构造函数
    /// </summary>
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    /// <summary>
    /// 配置实体模型
    /// </summary>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // 配置 UserProfile 实体
        modelBuilder.Entity<UserProfile>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Nickname)
                .IsRequired()
                .HasMaxLength(50);

            entity.Property(e => e.AvatarUrl)
                .HasMaxLength(500);

            entity.Property(e => e.Signature)
                .HasMaxLength(200);

            entity.Property(e => e.Location)
                .HasMaxLength(100);

            entity.Property(e => e.Gender)
                .HasMaxLength(10);

            entity.Property(e => e.Occupation)
                .HasMaxLength(100);

            entity.Property(e => e.Company)
                .HasMaxLength(200);

            entity.Property(e => e.School)
                .HasMaxLength(200);

            entity.Property(e => e.Hobbies)
                .HasMaxLength(500);

            entity.Property(e => e.Bio)
                .HasMaxLength(1000);

            entity.Property(e => e.QrCodeUrl)
                .HasMaxLength(500);

            entity.Property(e => e.Email)
                .HasMaxLength(100);

            entity.Property(e => e.WeChatId)
                .HasMaxLength(50);

            entity.HasIndex(e => e.Nickname);
        });

        // 配置 GuestMessage 实体
        modelBuilder.Entity<GuestMessage>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.GuestName)
                .IsRequired()
                .HasMaxLength(50);

            entity.Property(e => e.Content)
                .IsRequired()
                .HasMaxLength(2000);

            entity.Property(e => e.GuestEmail)
                .HasMaxLength(100);

            entity.Property(e => e.GuestAvatar)
                .HasMaxLength(500);

            entity.Property(e => e.IpAddress)
                .HasMaxLength(50);

            entity.Property(e => e.LikeCount)
                .HasDefaultValue(0);

            entity.Property(e => e.ReplyCount)
                .HasDefaultValue(0);

            entity.Property(e => e.IsRead)
                .HasDefaultValue(false);

            // 添加索引
            entity.HasIndex(e => e.CreatedDate);
            entity.HasIndex(e => e.ParentMessageId);

            // 自引用关系配置（用于回复功能）
            entity.HasOne(e => e.ParentMessage)
                .WithMany()
                .HasForeignKey(e => e.ParentMessageId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // 配置 Admin 实体
        modelBuilder.Entity<Admin>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Username)
                .IsRequired()
                .HasMaxLength(50);

            entity.Property(e => e.PasswordHash)
                .IsRequired()
                .HasMaxLength(256);

            entity.Property(e => e.DisplayName)
                .IsRequired()
                .HasMaxLength(100);

            entity.HasIndex(e => e.Username);
        });

        // 添加示例用户资料
        modelBuilder.Entity<UserProfile>().HasData(
            new UserProfile
            {
                Id = 1,
                Nickname = "CodeMaster",
                AvatarUrl = "https://api.dicebear.com/7.x/avataaars/svg?seed=CodeMaster",
                Signature = "热爱编程，热爱生活 | 永远保持好奇心 ✨",
                Location = "中国 · 上海",
                Gender = "男",
                Birthday = new DateTime(1995, 6, 15),
                Occupation = "全栈开发工程师",
                Company = "Tech创新科技",
                School = "上海交通大学",
                Hobbies = "编程,阅读,旅行,摄影,音乐,游戏",
                Bio = "专注.NET全栈开发5年+，热衷于探索新技术。相信代码可以改变世界，用技术创造价值。喜欢分享技术心得，乐于帮助他人解决问题。",
                QrCodeUrl = "/images/qrcode-placeholder.png",
                Email = "codemaster@example.com",
                WeChatId = "CodeMaster_2024",
                VisitCount = 1234,
                CreatedDate = DateTime.Now.AddMonths(-6),
                UpdatedDate = DateTime.Now.AddDays(-7)
            }
        );

        // 添加示例留言
        modelBuilder.Entity<GuestMessage>().HasData(
            new GuestMessage
            {
                Id = 1,
                GuestName = "访客小明",
                GuestAvatar = "https://api.dicebear.com/7.x/avataaars/svg?seed=guest1",
                Content = "博主太厉害了！技术文章写得很棒，感谢分享！👍",
                GuestEmail = "xiaoming@example.com",
                IpAddress = "127.0.0.1",
                CreatedDate = DateTime.Now.AddHours(-2),
                IsRead = true,
                LikeCount = 3
            },
            new GuestMessage
            {
                Id = 2,
                GuestName = "Tech爱好者",
                GuestAvatar = "https://api.dicebear.com/7.x/avataaars/svg?seed=guest2",
                Content = "个人主页设计得很漂亮，特别是留言功能很实用。期待更多技术文章分享！",
                GuestEmail = null,
                IpAddress = "127.0.0.1",
                CreatedDate = DateTime.Now.AddHours(-24),
                IsRead = true,
                LikeCount = 5
            },
            new GuestMessage
            {
                Id = 3,
                GuestName = "路过的开发者",
                GuestAvatar = "https://api.dicebear.com/7.x/avataaars/svg?seed=guest3",
                Content = "想请教一下Blazor Server的性能优化问题，有机会可以交流一下~",
                GuestEmail = "dev@example.com",
                IpAddress = "127.0.0.1",
                CreatedDate = DateTime.Now.AddDays(-2),
                IsRead = false,
                LikeCount = 1
            }
        );
    }
}
