# Personal Homepage - 个人主页

一个基于 Blazor Server (.NET 10.0) 开发的动态个人主页系统，具有留言板功能和管理后台。

## 功能特性

- 🎨 精美的个人主页设计（参考 QQ 个人主页模板）
- 💬 交互式留言板，支持回复和点赞
- 📱 完全响应式设计，适配移动端
- 🔐 管理员后台，可编辑个人资料和管理留言
- 📊 访问统计和留言管理
- 👆 二维码展示，方便访客添加好友

## 技术栈

- **前端**: Blazor Server (Razor Components)
- **后端**: .NET 10.0, C#
- **数据库**: SQLite (EF Core 9.0)
- **样式**: 原生 CSS

## 快速开始

### 本地运行

1. 克隆项目到本地
```bash
git clone <your-repo-url>
cd PersonalHomepage
```

2. 运行项目（需要 .NET 10.0 SDK）
```bash
dotnet run
```

3. 访问 http://localhost:5000

### 默认管理员账户

- 用户名: `admin`
- 密码: `Admin@123456`
- 管理后台地址: `/admin`
- 登录地址: `/login`

## 部署到 Railway.app

### 1. 推送代码到 GitHub

```bash
# 初始化 git 仓库（如果还没有）
git init

# 添加所有文件
git add .

# 提交
git commit -m "Initial commit: Personal Homepage"

# 添加远程仓库（替换为你的 GitHub 仓库地址）
git remote add origin https://github.com/yourusername/PersonalHomepage.git

# 推送到 GitHub
git push -u origin main
```

### 2. 在 Railway 部署

1. 访问 [Railway.app](https://railway.app/) 并登录
2. 点击 "New Project" → "Deploy from GitHub repo"
3. 选择你的 PersonalHomepage 仓库
4. Railway 会自动检测 `.NET` 项目并开始部署
5. 部署完成后，你会获得一个公网 URL

### 3. 配置持久化存储（可选但推荐）

Railway 项目部署后，建议配置 Volume 以确保数据库在重启后不丢失：

1. 在 Railway 项目中，进入你的服务
2. 点击 "Settings" → "Volumes"
3. 添加一个新 Volume：
   - Name: `data`
   - Mount Path: `/data`
4. 重新部署服务

### 4. 环境变量

项目已配置以下环境变量（在 `railway.toml` 中定义）：
- `PORT`: Railway 自动分配的端口
- `ASPNETCORE_URLS`: 应用监听地址
- `ASPNETCORE_ENVIRONMENT`: 生产环境
- `DATABASE_PATH`: 数据库文件路径

## 项目结构

```
PersonalHomepage/
├── Components/
│   ├── Layout/
│   │   └── MainLayout.razor          # 主布局
│   └── Pages/
│       ├── Home.razor                # 个人主页
│       ├── Login.razor               # 登录页面
│       └── Admin.razor               # 管理后台
├── Data/
│   └── AppDbContext.cs               # 数据库上下文
├── Models/
│   ├── UserProfile.cs                # 用户资料模型
│   ├── GuestMessage.cs               # 留言模型
│   └── Admin.cs                      # 管理员模型
├── Services/
│   ├── IUserProfileService.cs
│   ├── UserProfileService.cs
│   ├── IGuestMessageService.cs
│   ├── GuestMessageService.cs
│   ├── IAuthService.cs
│   └── AuthService.cs
├── Program.cs                        # 应用入口
├── appsettings.json                  # 配置文件
├── railway.toml                      # Railway 部署配置
└── README.md                         # 项目说明
```

## 管理后台功能

- ✅ 编辑个人资料（头像、昵称、签名、生日、职业等）
- ✅ 管理访客留言（删除不当内容）
- ✅ 查看留言统计（已读/未读、点赞数）
- ✅ 安全登出

## 开发说明

### 修改默认管理员密码

修改 `Program.cs` 中的默认管理员初始化代码：

```csharp
await authService.InitializeDefaultAdminAsync("your_username", "your_password", "Your Display Name");
```

### 自定义个人资料

1. 登录管理后台 (`/admin`)
2. 在"个人资料"标签页修改信息
3. 点击"保存修改"

## 许可证

MIT License

## 作者

CodeMaster
