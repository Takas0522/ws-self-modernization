# ============================================
# TodoApp モダンプロジェクト 一括セットアップスクリプト
# 使い方: PowerShell で実行
#   cd C:\source\ws-demo-legacy
#   .\init-modern-project.ps1
# ============================================

$ErrorActionPreference = "Stop"
$root = $PSScriptRoot
if (-not $root) { $root = Get-Location }

Write-Host "=== TodoApp Modern Project Setup ===" -ForegroundColor Cyan

# ----------------------------------------
# Step 0: ソースコード退避
# ----------------------------------------
Write-Host "`n[Phase 0] Backing up legacy source..." -ForegroundColor Yellow
if (Test-Path "$root\src" -PathType Container) {
    if (-not (Test-Path "$root\legacy-src")) {
        Rename-Item "$root\src" "$root\legacy-src"
        Write-Host "  Renamed src/ -> legacy-src/"
    } else {
        Write-Host "  legacy-src/ already exists, skipping rename"
    }
}
if (-not (Test-Path "$root\src")) {
    New-Item -ItemType Directory -Path "$root\src" | Out-Null
    Write-Host "  Created new src/"
}

# ----------------------------------------
# Step 1: Create directory structure
# ----------------------------------------
Write-Host "`n[Phase 1] Creating directory structure..." -ForegroundColor Yellow

$dirs = @(
    "src\TodoApp.Api",
    "src\TodoApp.Api\Properties",
    "src\TodoApp.Api\Models",
    "src\TodoApp.Api\Models\Dto",
    "src\TodoApp.Api\Data",
    "src\TodoApp.Api\Services",
    "src\TodoApp.Api\Controllers",
    "src\TodoApp.Api\wwwroot",
    "src\todo-app-client",
    "src\todo-app-client\public",
    "src\todo-app-client\src",
    "src\todo-app-client\src\api",
    "src\todo-app-client\src\types",
    "src\todo-app-client\src\components",
    "src\todo-app-client\src\pages"
)

foreach ($dir in $dirs) {
    $fullPath = Join-Path $root $dir
    if (-not (Test-Path $fullPath)) {
        New-Item -ItemType Directory -Path $fullPath -Force | Out-Null
    }
}
Write-Host "  All directories created."

# ----------------------------------------
# Helper function to write files (UTF-8 without BOM)
# ----------------------------------------
function Write-ProjectFile {
    param([string]$RelativePath, [string]$Content)
    $fullPath = Join-Path $root $RelativePath
    $utf8NoBom = New-Object System.Text.UTF8Encoding $false
    [System.IO.File]::WriteAllText($fullPath, $Content, $utf8NoBom)
    Write-Host "  Created: $RelativePath"
}

# ============================================
# BACKEND FILES
# ============================================
Write-Host "`n[Phase 2] Creating backend files..." -ForegroundColor Yellow

# --- TodoApp.Api.csproj ---
Write-ProjectFile "src\TodoApp.Api\TodoApp.Api.csproj" @'
<Project Sdk="Microsoft.NET.Sdk.Web">

  <PropertyGroup>
    <TargetFramework>net8.0</TargetFramework>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
    <RootNamespace>TodoApp.Api</RootNamespace>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="Microsoft.EntityFrameworkCore.Sqlite" Version="8.0.10" />
    <PackageReference Include="Microsoft.EntityFrameworkCore.Design" Version="8.0.10">
      <PrivateAssets>all</PrivateAssets>
      <IncludeAssets>runtime; build; native; contentfiles; analyzers; buildtransitive</IncludeAssets>
    </PackageReference>
  </ItemGroup>

</Project>
'@

# --- appsettings.json ---
Write-ProjectFile "src\TodoApp.Api\appsettings.json" @'
{
  "ConnectionStrings": {
    "TodoDb": "Data Source=TodoApp.db"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*"
}
'@

# --- appsettings.Development.json ---
Write-ProjectFile "src\TodoApp.Api\appsettings.Development.json" @'
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  }
}
'@

# --- Properties/launchSettings.json ---
Write-ProjectFile "src\TodoApp.Api\Properties\launchSettings.json" @'
{
  "profiles": {
    "TodoApp.Api": {
      "commandName": "Project",
      "dotnetRunMessages": true,
      "launchBrowser": false,
      "applicationUrl": "http://localhost:5000",
      "environmentVariables": {
        "ASPNETCORE_ENVIRONMENT": "Development"
      }
    }
  }
}
'@

# --- Models/Priority.cs ---
Write-ProjectFile "src\TodoApp.Api\Models\Priority.cs" @'
namespace TodoApp.Api.Models
{
    /// <summary>
    /// タスクの優先度を表す列挙型（レガシー互換: Low=0, Medium=1, High=2）
    /// </summary>
    public enum Priority
    {
        /// <summary>低</summary>
        Low = 0,
        /// <summary>中</summary>
        Medium = 1,
        /// <summary>高</summary>
        High = 2
    }
}
'@

# --- Models/TodoItem.cs ---
Write-ProjectFile "src\TodoApp.Api\Models\TodoItem.cs" @'
namespace TodoApp.Api.Models
{
    /// <summary>
    /// Todoタスクのエンティティモデル
    /// レガシーの TodoApp.Models.TodoItem と完全互換のプロパティ構成
    /// </summary>
    public class TodoItem
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? DueDate { get; set; }
        public Priority Priority { get; set; } = Priority.Medium;
        public bool IsCompleted { get; set; } = false;
    }
}
'@

# --- Models/Dto/TodoItemDto.cs ---
Write-ProjectFile "src\TodoApp.Api\Models\Dto\TodoItemDto.cs" @'
namespace TodoApp.Api.Models.Dto
{
    /// <summary>
    /// Todoタスクのレスポンス用DTO（PriorityTextフィールドで日本語表示を提供）
    /// </summary>
    public class TodoItemDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? DueDate { get; set; }
        public int Priority { get; set; }
        public string PriorityText { get; set; } = string.Empty;
        public bool IsCompleted { get; set; }
    }
}
'@

# --- Models/Dto/CreateTodoDto.cs ---
Write-ProjectFile "src\TodoApp.Api\Models\Dto\CreateTodoDto.cs" @'
using System.ComponentModel.DataAnnotations;

namespace TodoApp.Api.Models.Dto
{
    /// <summary>
    /// タスク新規作成用DTO（BR-01: タイトル必須, BR-04: 優先度デフォルトは中）
    /// </summary>
    public class CreateTodoDto
    {
        [Required(ErrorMessage = "タイトルは必須です。")]
        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        public DateTime? DueDate { get; set; }

        [Range(0, 2, ErrorMessage = "優先度は0（低）、1（中）、2（高）のいずれかを指定してください。")]
        public int Priority { get; set; } = 1;
    }
}
'@

# --- Models/Dto/UpdateTodoDto.cs ---
Write-ProjectFile "src\TodoApp.Api\Models\Dto\UpdateTodoDto.cs" @'
using System.ComponentModel.DataAnnotations;

namespace TodoApp.Api.Models.Dto
{
    /// <summary>
    /// タスク更新用DTO（BR-07: CreatedAt不変, BR-08: IsCompleted不変）
    /// </summary>
    public class UpdateTodoDto
    {
        [Required(ErrorMessage = "タイトルは必須です。")]
        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        public DateTime? DueDate { get; set; }

        [Range(0, 2, ErrorMessage = "優先度は0（低）、1（中）、2（高）のいずれかを指定してください。")]
        public int Priority { get; set; } = 1;
    }
}
'@

# --- Data/TodoDbContext.cs ---
Write-ProjectFile "src\TodoApp.Api\Data\TodoDbContext.cs" @'
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using System.Globalization;
using TodoApp.Api.Models;

namespace TodoApp.Api.Data
{
    /// <summary>
    /// TodoアプリケーションのEF Coreデータベースコンテキスト
    /// レガシーSQLiteの日付フォーマット（yyyy-MM-dd HH:mm:ss）との互換性をValueConverterで確保
    /// </summary>
    public class TodoDbContext : DbContext
    {
        private const string DateFormat = "yyyy-MM-dd HH:mm:ss";

        public TodoDbContext(DbContextOptions<TodoDbContext> options) : base(options) { }

        public DbSet<TodoItem> TodoItems { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            var dateTimeConverter = new ValueConverter<DateTime, string>(
                v => v.ToString(DateFormat, CultureInfo.InvariantCulture),
                v => DateTime.ParseExact(v, DateFormat, CultureInfo.InvariantCulture));

            var nullableDateTimeConverter = new ValueConverter<DateTime?, string?>(
                v => v.HasValue
                    ? v.Value.ToString(DateFormat, CultureInfo.InvariantCulture)
                    : null,
                v => !string.IsNullOrEmpty(v)
                    ? DateTime.ParseExact(v, DateFormat, CultureInfo.InvariantCulture)
                    : (DateTime?)null);

            modelBuilder.Entity<TodoItem>(entity =>
            {
                entity.ToTable("TodoItems");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Title).IsRequired();
                entity.Property(e => e.Priority).HasDefaultValue(Priority.Medium);
                entity.Property(e => e.IsCompleted).HasDefaultValue(false);

                entity.Property(e => e.CreatedAt)
                    .HasColumnType("TEXT")
                    .HasConversion(dateTimeConverter);

                entity.Property(e => e.DueDate)
                    .HasColumnType("TEXT")
                    .HasConversion(nullableDateTimeConverter);
            });
        }
    }
}
'@

# --- Data/DatabaseSeeder.cs ---
Write-ProjectFile "src\TodoApp.Api\Data\DatabaseSeeder.cs" @'
using Microsoft.EntityFrameworkCore;
using TodoApp.Api.Models;

namespace TodoApp.Api.Data
{
    /// <summary>
    /// シードデータ投入クラス（BR-12: 5件投入, BR-13: テーブル空時のみ）
    /// </summary>
    public static class DatabaseSeeder
    {
        public static async Task SeedAsync(TodoDbContext context)
        {
            if (await context.TodoItems.AnyAsync())
                return;

            var now = DateTime.Now;

            var seeds = new List<TodoItem>
            {
                new TodoItem
                {
                    Title = "買い物リストを作成する",
                    Description = "今週の食材を整理してリストにまとめる",
                    CreatedAt = now,
                    DueDate = now.AddDays(2),
                    Priority = Priority.Medium,
                    IsCompleted = false
                },
                new TodoItem
                {
                    Title = "プレゼン資料の準備",
                    Description = "来週の会議に向けてスライドを作成する",
                    CreatedAt = now,
                    DueDate = now.AddDays(5),
                    Priority = Priority.High,
                    IsCompleted = false
                },
                new TodoItem
                {
                    Title = "メールの返信",
                    Description = "取引先からの問い合わせに回答する",
                    CreatedAt = now,
                    DueDate = now.AddDays(1),
                    Priority = Priority.High,
                    IsCompleted = false
                },
                new TodoItem
                {
                    Title = "ドキュメントの更新",
                    Description = "プロジェクトの仕様書を最新版に更新する",
                    CreatedAt = now,
                    DueDate = now.AddDays(7),
                    Priority = Priority.Medium,
                    IsCompleted = false
                },
                new TodoItem
                {
                    Title = "環境構築手順の確認",
                    Description = "開発環境のセットアップ手順を検証済み",
                    CreatedAt = now,
                    DueDate = now.AddDays(-1),
                    Priority = Priority.Low,
                    IsCompleted = true
                }
            };

            await context.TodoItems.AddRangeAsync(seeds);
            await context.SaveChangesAsync();
        }
    }
}
'@

# --- Services/ITodoService.cs ---
Write-ProjectFile "src\TodoApp.Api\Services\ITodoService.cs" @'
using TodoApp.Api.Models.Dto;

namespace TodoApp.Api.Services
{
    /// <summary>
    /// Todoサービスのインターフェース（レガシーTodoRepositoryの6メソッドに対応）
    /// </summary>
    public interface ITodoService
    {
        Task<IEnumerable<TodoItemDto>> GetAllAsync(string? status, string? priority, string? sortField, string? sortDirection);
        Task<TodoItemDto?> GetByIdAsync(int id);
        Task<TodoItemDto> CreateAsync(CreateTodoDto dto);
        Task<TodoItemDto?> UpdateAsync(int id, UpdateTodoDto dto);
        Task<bool> DeleteAsync(int id);
        Task<TodoItemDto?> ToggleCompleteAsync(int id);
    }
}
'@

# --- Services/TodoService.cs ---
Write-ProjectFile "src\TodoApp.Api\Services\TodoService.cs" @'
using Microsoft.EntityFrameworkCore;
using TodoApp.Api.Data;
using TodoApp.Api.Models;
using TodoApp.Api.Models.Dto;

namespace TodoApp.Api.Services
{
    /// <summary>
    /// Todoサービス実装（レガシーのTodoRepository + コードビハインドのロジックを集約）
    /// フィルタリングはLINQ統一方式に改善（レガシーの二段階フィルタを解消）
    /// </summary>
    public class TodoService : ITodoService
    {
        private readonly TodoDbContext _context;

        public TodoService(TodoDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<TodoItemDto>> GetAllAsync(
            string? status, string? priority, string? sortField, string? sortDirection)
        {
            IQueryable<TodoItem> query = _context.TodoItems;

            // ステータスフィルタ
            if (!string.IsNullOrEmpty(status))
            {
                query = status.ToLower() switch
                {
                    "completed" => query.Where(t => t.IsCompleted),
                    "incomplete" => query.Where(t => !t.IsCompleted),
                    _ => query
                };
            }

            // 優先度フィルタ（LINQ統一方式に改善）
            if (!string.IsNullOrEmpty(priority))
            {
                query = priority.ToLower() switch
                {
                    "low" => query.Where(t => t.Priority == Priority.Low),
                    "medium" => query.Where(t => t.Priority == Priority.Medium),
                    "high" => query.Where(t => t.Priority == Priority.High),
                    _ => query
                };
            }

            // ソート（createdAtは常にDESC - BR-16）
            bool isDescending = string.Equals(sortDirection, "DESC", StringComparison.OrdinalIgnoreCase);

            query = (sortField?.ToLower()) switch
            {
                "priority" => isDescending
                    ? query.OrderByDescending(t => t.Priority)
                    : query.OrderBy(t => t.Priority),
                "duedate" => isDescending
                    ? query.OrderByDescending(t => t.DueDate)
                    : query.OrderBy(t => t.DueDate),
                _ => query.OrderByDescending(t => t.CreatedAt)
            };

            var items = await query.ToListAsync();
            return items.Select(MapToDto);
        }

        public async Task<TodoItemDto?> GetByIdAsync(int id)
        {
            var item = await _context.TodoItems.FindAsync(id);
            return item != null ? MapToDto(item) : null;
        }

        public async Task<TodoItemDto> CreateAsync(CreateTodoDto dto)
        {
            var item = new TodoItem
            {
                Title = dto.Title.Trim(),
                Description = dto.Description?.Trim(),
                CreatedAt = DateTime.Now,
                DueDate = dto.DueDate,
                Priority = (Priority)dto.Priority,
                IsCompleted = false
            };

            _context.TodoItems.Add(item);
            await _context.SaveChangesAsync();

            return MapToDto(item);
        }

        public async Task<TodoItemDto?> UpdateAsync(int id, UpdateTodoDto dto)
        {
            var item = await _context.TodoItems.FindAsync(id);
            if (item == null) return null;

            item.Title = dto.Title.Trim();
            item.Description = dto.Description?.Trim();
            item.DueDate = dto.DueDate;
            item.Priority = (Priority)dto.Priority;

            await _context.SaveChangesAsync();

            return MapToDto(item);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var item = await _context.TodoItems.FindAsync(id);
            if (item == null) return false;

            _context.TodoItems.Remove(item);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<TodoItemDto?> ToggleCompleteAsync(int id)
        {
            var item = await _context.TodoItems.FindAsync(id);
            if (item == null) return null;

            item.IsCompleted = !item.IsCompleted;
            await _context.SaveChangesAsync();

            return MapToDto(item);
        }

        private static TodoItemDto MapToDto(TodoItem item)
        {
            return new TodoItemDto
            {
                Id = item.Id,
                Title = item.Title,
                Description = item.Description,
                CreatedAt = item.CreatedAt,
                DueDate = item.DueDate,
                Priority = (int)item.Priority,
                PriorityText = GetPriorityText(item.Priority),
                IsCompleted = item.IsCompleted
            };
        }

        private static string GetPriorityText(Priority priority)
        {
            return priority switch
            {
                Priority.Low => "低",
                Priority.Medium => "中",
                Priority.High => "高",
                _ => ""
            };
        }
    }
}
'@

# --- Controllers/TodosController.cs ---
Write-ProjectFile "src\TodoApp.Api\Controllers\TodosController.cs" @'
using Microsoft.AspNetCore.Mvc;
using TodoApp.Api.Models.Dto;
using TodoApp.Api.Services;

namespace TodoApp.Api.Controllers
{
    /// <summary>
    /// TodoタスクのREST APIコントローラー
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class TodosController : ControllerBase
    {
        private readonly ITodoService _todoService;

        public TodosController(ITodoService todoService)
        {
            _todoService = todoService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<TodoItemDto>>> GetAll(
            [FromQuery] string? status,
            [FromQuery] string? priority,
            [FromQuery] string? sortField,
            [FromQuery] string? sortDirection)
        {
            var items = await _todoService.GetAllAsync(status, priority, sortField, sortDirection);
            return Ok(items);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TodoItemDto>> GetById(int id)
        {
            var item = await _todoService.GetByIdAsync(id);
            if (item == null)
                return NotFound(new { message = "タスクが見つかりません。" });
            return Ok(item);
        }

        [HttpPost]
        public async Task<ActionResult<TodoItemDto>> Create(CreateTodoDto dto)
        {
            var item = await _todoService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = item.Id }, item);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<TodoItemDto>> Update(int id, UpdateTodoDto dto)
        {
            var item = await _todoService.UpdateAsync(id, dto);
            if (item == null)
                return NotFound(new { message = "タスクが見つかりません。" });
            return Ok(item);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _todoService.DeleteAsync(id);
            if (!result)
                return NotFound(new { message = "タスクが見つかりません。" });
            return NoContent();
        }

        [HttpPatch("{id}/toggle")]
        public async Task<ActionResult<TodoItemDto>> ToggleComplete(int id)
        {
            var item = await _todoService.ToggleCompleteAsync(id);
            if (item == null)
                return NotFound(new { message = "タスクが見つかりません。" });
            return Ok(item);
        }
    }
}
'@

# --- Program.cs ---
Write-ProjectFile "src\TodoApp.Api\Program.cs" @'
using Microsoft.EntityFrameworkCore;
using TodoApp.Api.Data;
using TodoApp.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// データベースコンテキスト
builder.Services.AddDbContext<TodoDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("TodoDb")));

// サービス層
builder.Services.AddScoped<ITodoService, TodoService>();

// コントローラー
builder.Services.AddControllers();

// CORS（開発時のReact開発サーバーからのアクセス許可）
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

// データベース初期化・シード
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<TodoDbContext>();
    context.Database.EnsureCreated();
    await DatabaseSeeder.SeedAsync(context);
}

// ミドルウェア
app.UseCors();
app.UseDefaultFiles();
app.UseStaticFiles();
app.MapControllers();
app.MapFallbackToFile("index.html");

app.Run();
'@

# ============================================
# FRONTEND FILES
# ============================================
Write-Host "`n[Phase 3] Creating frontend files..." -ForegroundColor Yellow

# --- package.json ---
Write-ProjectFile "src\todo-app-client\package.json" @'
{
  "name": "todo-app-client",
  "private": true,
  "version": "1.0.0",
  "type": "module",
  "scripts": {
    "dev": "vite",
    "build": "tsc -b && vite build",
    "preview": "vite preview"
  },
  "dependencies": {
    "react": "^18.3.1",
    "react-dom": "^18.3.1",
    "react-router-dom": "^6.28.0"
  },
  "devDependencies": {
    "@types/react": "^18.3.12",
    "@types/react-dom": "^18.3.1",
    "@vitejs/plugin-react": "^4.3.4",
    "autoprefixer": "^10.4.20",
    "postcss": "^8.4.49",
    "tailwindcss": "^3.4.16",
    "typescript": "^5.6.3",
    "vite": "^5.4.11"
  }
}
'@

# --- tsconfig.json ---
Write-ProjectFile "src\todo-app-client\tsconfig.json" @'
{
  "files": [],
  "references": [
    { "path": "./tsconfig.app.json" },
    { "path": "./tsconfig.node.json" }
  ]
}
'@

# --- tsconfig.app.json ---
Write-ProjectFile "src\todo-app-client\tsconfig.app.json" @'
{
  "compilerOptions": {
    "target": "ES2020",
    "useDefineForClassFields": true,
    "lib": ["ES2020", "DOM", "DOM.Iterable"],
    "module": "ESNext",
    "skipLibCheck": true,
    "moduleResolution": "bundler",
    "allowImportingTsExtensions": true,
    "isolatedModules": true,
    "moduleDetection": "force",
    "noEmit": true,
    "jsx": "react-jsx",
    "strict": true,
    "noUnusedLocals": false,
    "noUnusedParameters": false,
    "noFallthroughCasesInSwitch": true,
    "forceConsistentCasingInFileNames": true,
    "composite": true,
    "tsBuildInfoFile": "./node_modules/.tmp/tsconfig.app.tsbuildinfo"
  },
  "include": ["src"]
}
'@

# --- tsconfig.node.json ---
Write-ProjectFile "src\todo-app-client\tsconfig.node.json" @'
{
  "compilerOptions": {
    "target": "ES2022",
    "lib": ["ES2023"],
    "module": "ESNext",
    "skipLibCheck": true,
    "moduleResolution": "bundler",
    "allowImportingTsExtensions": true,
    "isolatedModules": true,
    "moduleDetection": "force",
    "noEmit": true,
    "composite": true,
    "tsBuildInfoFile": "./node_modules/.tmp/tsconfig.node.tsbuildinfo"
  },
  "include": ["vite.config.ts"]
}
'@

# --- vite.config.ts ---
Write-ProjectFile "src\todo-app-client\vite.config.ts" @'
import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'

export default defineConfig({
  plugins: [react()],
  server: {
    proxy: {
      '/api': 'http://localhost:5000'
    }
  },
  build: {
    outDir: '../TodoApp.Api/wwwroot',
    emptyOutDir: true
  }
})
'@

# --- tailwind.config.js ---
Write-ProjectFile "src\todo-app-client\tailwind.config.js" @'
/** @type {import('tailwindcss').Config} */
export default {
  content: [
    "./index.html",
    "./src/**/*.{js,ts,jsx,tsx}",
  ],
  theme: {
    extend: {},
  },
  plugins: [],
}
'@

# --- postcss.config.js ---
Write-ProjectFile "src\todo-app-client\postcss.config.js" @'
export default {
  plugins: {
    tailwindcss: {},
    autoprefixer: {},
  },
}
'@

# --- index.html ---
Write-ProjectFile "src\todo-app-client\index.html" @'
<!DOCTYPE html>
<html lang="ja">
  <head>
    <meta charset="UTF-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>Todo アプリケーション</title>
  </head>
  <body>
    <div id="root"></div>
    <script type="module" src="/src/main.tsx"></script>
  </body>
</html>
'@

# --- src/vite-env.d.ts ---
Write-ProjectFile "src\todo-app-client\src\vite-env.d.ts" @'
/// <reference types="vite/client" />
'@

# --- src/index.css ---
Write-ProjectFile "src\todo-app-client\src\index.css" @'
@tailwind base;
@tailwind components;
@tailwind utilities;
'@

# --- src/main.tsx ---
Write-ProjectFile "src\todo-app-client\src\main.tsx" @'
import React from 'react'
import ReactDOM from 'react-dom/client'
import { BrowserRouter } from 'react-router-dom'
import App from './App'
import './index.css'

ReactDOM.createRoot(document.getElementById('root')!).render(
  <React.StrictMode>
    <BrowserRouter>
      <App />
    </BrowserRouter>
  </React.StrictMode>,
)
'@

# --- src/App.tsx ---
Write-ProjectFile "src\todo-app-client\src\App.tsx" @'
import { Routes, Route } from 'react-router-dom'
import Layout from './components/Layout'
import TodoListPage from './pages/TodoListPage'
import TodoDetailPage from './pages/TodoDetailPage'
import TodoFormPage from './pages/TodoFormPage'

function App() {
  return (
    <Routes>
      <Route element={<Layout />}>
        <Route path="/" element={<TodoListPage />} />
        <Route path="/todos/new" element={<TodoFormPage />} />
        <Route path="/todos/:id" element={<TodoDetailPage />} />
        <Route path="/todos/:id/edit" element={<TodoFormPage />} />
      </Route>
    </Routes>
  )
}

export default App
'@

# --- src/types/todo.ts ---
Write-ProjectFile "src\todo-app-client\src\types\todo.ts" @'
export interface TodoItem {
  id: number;
  title: string;
  description: string | null;
  createdAt: string;
  dueDate: string | null;
  priority: number;
  priorityText: string;
  isCompleted: boolean;
}

export interface CreateTodoDto {
  title: string;
  description?: string;
  dueDate?: string;
  priority: number;
}

export interface UpdateTodoDto {
  title: string;
  description?: string;
  dueDate?: string;
  priority: number;
}

export interface FilterParams {
  status?: string;
  priority?: string;
  sortField?: string;
  sortDirection?: string;
}
'@

# --- src/api/todoApi.ts ---
Write-ProjectFile "src\todo-app-client\src\api\todoApi.ts" @'
import { TodoItem, CreateTodoDto, UpdateTodoDto, FilterParams } from '../types/todo';

const API_BASE = '/api/todos';

export const todoApi = {
  getAll: async (params?: FilterParams): Promise<TodoItem[]> => {
    const searchParams = new URLSearchParams();
    if (params) {
      Object.entries(params).forEach(([key, value]) => {
        if (value) searchParams.append(key, value);
      });
    }
    const query = searchParams.toString();
    const url = query ? `${API_BASE}?${query}` : API_BASE;
    const res = await fetch(url);
    if (!res.ok) throw new Error('タスク一覧の取得に失敗しました。');
    return res.json();
  },

  getById: async (id: number): Promise<TodoItem> => {
    const res = await fetch(`${API_BASE}/${id}`);
    if (!res.ok) throw new Error('タスクの取得に失敗しました。');
    return res.json();
  },

  create: async (data: CreateTodoDto): Promise<TodoItem> => {
    const res = await fetch(API_BASE, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(data),
    });
    if (!res.ok) {
      const error = await res.json();
      throw error;
    }
    return res.json();
  },

  update: async (id: number, data: UpdateTodoDto): Promise<TodoItem> => {
    const res = await fetch(`${API_BASE}/${id}`, {
      method: 'PUT',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(data),
    });
    if (!res.ok) {
      const error = await res.json();
      throw error;
    }
    return res.json();
  },

  delete: async (id: number): Promise<void> => {
    const res = await fetch(`${API_BASE}/${id}`, {
      method: 'DELETE',
    });
    if (!res.ok) throw new Error('タスクの削除に失敗しました。');
  },

  toggleComplete: async (id: number): Promise<TodoItem> => {
    const res = await fetch(`${API_BASE}/${id}/toggle`, {
      method: 'PATCH',
    });
    if (!res.ok) throw new Error('完了状態の切替に失敗しました。');
    return res.json();
  },
};
'@

# --- src/components/Layout.tsx ---
Write-ProjectFile "src\todo-app-client\src\components\Layout.tsx" @'
import { Outlet } from 'react-router-dom'
import Header from './Header'
import Footer from './Footer'

export default function Layout() {
  return (
    <div className="min-h-screen bg-gray-50 text-gray-700">
      <div className="max-w-4xl mx-auto px-4">
        <Header />
        <main className="py-4">
          <Outlet />
        </main>
        <Footer />
      </div>
    </div>
  )
}
'@

# --- src/components/Header.tsx ---
Write-ProjectFile "src\todo-app-client\src\components\Header.tsx" @'
import { Link } from 'react-router-dom'

export default function Header() {
  return (
    <header className="border-b-2 border-blue-500 py-4 mb-6">
      <h1 className="text-2xl font-bold">
        <Link to="/" className="text-blue-500 hover:underline">
          Todo アプリケーション
        </Link>
      </h1>
    </header>
  )
}
'@

# --- src/components/Footer.tsx ---
Write-ProjectFile "src\todo-app-client\src\components\Footer.tsx" @'
export default function Footer() {
  return (
    <footer className="border-t border-gray-300 text-gray-400 py-4 mt-8 text-center text-sm">
      <p>&copy; {new Date().getFullYear()} Todo アプリケーション</p>
    </footer>
  )
}
'@

# --- src/components/FilterBar.tsx ---
Write-ProjectFile "src\todo-app-client\src\components\FilterBar.tsx" @'
interface FilterBarProps {
  status: string
  priority: string
  sortField: string
  sortDirection: string
  onStatusChange: (value: string) => void
  onPriorityChange: (value: string) => void
  onSortFieldChange: (value: string) => void
  onSortDirectionChange: (value: string) => void
}

export default function FilterBar({
  status,
  priority,
  sortField,
  sortDirection,
  onStatusChange,
  onPriorityChange,
  onSortFieldChange,
  onSortDirectionChange,
}: FilterBarProps) {
  return (
    <div className="flex flex-wrap gap-4 mb-6 items-end">
      <div>
        <label className="block font-semibold mb-1 text-sm">ステータス</label>
        <select
          value={status}
          onChange={(e) => onStatusChange(e.target.value)}
          className="px-2.5 py-2 border border-gray-300 rounded bg-white"
        >
          <option value="">すべて</option>
          <option value="incomplete">未完了</option>
          <option value="completed">完了済み</option>
        </select>
      </div>
      <div>
        <label className="block font-semibold mb-1 text-sm">優先度</label>
        <select
          value={priority}
          onChange={(e) => onPriorityChange(e.target.value)}
          className="px-2.5 py-2 border border-gray-300 rounded bg-white"
        >
          <option value="">すべて</option>
          <option value="low">低</option>
          <option value="medium">中</option>
          <option value="high">高</option>
        </select>
      </div>
      <div>
        <label className="block font-semibold mb-1 text-sm">ソート項目</label>
        <select
          value={sortField}
          onChange={(e) => onSortFieldChange(e.target.value)}
          className="px-2.5 py-2 border border-gray-300 rounded bg-white"
        >
          <option value="createdAt">作成日時</option>
          <option value="priority">優先度</option>
          <option value="duedate">期限日時</option>
        </select>
      </div>
      <div>
        <label className="block font-semibold mb-1 text-sm">ソート方向</label>
        <select
          value={sortDirection}
          onChange={(e) => onSortDirectionChange(e.target.value)}
          className="px-2.5 py-2 border border-gray-300 rounded bg-white"
        >
          <option value="ASC">昇順</option>
          <option value="DESC">降順</option>
        </select>
      </div>
    </div>
  )
}
'@

# --- src/components/PriorityBadge.tsx ---
Write-ProjectFile "src\todo-app-client\src\components\PriorityBadge.tsx" @'
interface PriorityBadgeProps {
  priority: number
  priorityText: string
}

export default function PriorityBadge({ priority, priorityText }: PriorityBadgeProps) {
  const badgeClass = (() => {
    switch (priority) {
      case 0: return 'bg-green-500 text-white'
      case 1: return 'bg-orange-500 text-white'
      case 2: return 'bg-red-500 text-white'
      default: return 'bg-gray-500 text-white'
    }
  })()

  return (
    <span className={`inline-block px-2 py-0.5 rounded text-xs font-semibold ${badgeClass}`}>
      {priorityText}
    </span>
  )
}
'@

# --- src/components/StatusToggle.tsx ---
Write-ProjectFile "src\todo-app-client\src\components\StatusToggle.tsx" @'
interface StatusToggleProps {
  isCompleted: boolean
  onClick: () => void
}

export default function StatusToggle({ isCompleted, onClick }: StatusToggleProps) {
  return (
    <button
      onClick={onClick}
      className={`text-sm px-2 py-1 rounded ${
        isCompleted
          ? 'bg-gray-500 hover:bg-gray-600 text-white'
          : 'bg-green-500 hover:bg-green-700 text-white'
      }`}
    >
      {isCompleted ? '未完了にする' : '完了にする'}
    </button>
  )
}
'@

# --- src/components/DeleteButton.tsx ---
Write-ProjectFile "src\todo-app-client\src\components\DeleteButton.tsx" @'
interface DeleteButtonProps {
  onClick: () => void
  confirmMessage?: string
}

export default function DeleteButton({
  onClick,
  confirmMessage = 'このタスクを削除してもよろしいですか？',
}: DeleteButtonProps) {
  const handleClick = () => {
    if (window.confirm(confirmMessage)) {
      onClick()
    }
  }

  return (
    <button
      onClick={handleClick}
      className="text-sm px-2 py-1 rounded bg-red-500 hover:bg-red-700 text-white"
    >
      削除
    </button>
  )
}
'@

# --- src/components/EmptyState.tsx ---
Write-ProjectFile "src\todo-app-client\src\components\EmptyState.tsx" @'
export default function EmptyState() {
  return (
    <div className="text-center py-8 text-gray-500">
      <p className="text-lg">タスクがありません。</p>
      <p className="text-sm mt-2">新しいタスクを追加してください。</p>
    </div>
  )
}
'@

# --- src/components/TodoRow.tsx ---
Write-ProjectFile "src\todo-app-client\src\components\TodoRow.tsx" @'
import { Link } from 'react-router-dom'
import { TodoItem } from '../types/todo'
import PriorityBadge from './PriorityBadge'
import StatusToggle from './StatusToggle'
import DeleteButton from './DeleteButton'

interface TodoRowProps {
  todo: TodoItem
  onToggle: (id: number) => void
  onDelete: (id: number) => void
}

function formatDate(dateStr: string | null): string {
  if (!dateStr) return '-'
  const date = new Date(dateStr)
  const y = date.getFullYear()
  const m = String(date.getMonth() + 1).padStart(2, '0')
  const d = String(date.getDate()).padStart(2, '0')
  return `${y}/${m}/${d}`
}

export default function TodoRow({ todo, onToggle, onDelete }: TodoRowProps) {
  return (
    <tr className={todo.isCompleted ? 'bg-gray-50' : ''}>
      <td className="border border-gray-300 px-3 py-2.5">
        <Link to={`/todos/${todo.id}`} className="text-blue-500 hover:underline">
          {todo.isCompleted ? (
            <span className="line-through text-gray-400">{todo.title}</span>
          ) : (
            todo.title
          )}
        </Link>
      </td>
      <td className="border border-gray-300 px-3 py-2.5">
        {formatDate(todo.dueDate)}
      </td>
      <td className="border border-gray-300 px-3 py-2.5 text-center">
        <PriorityBadge priority={todo.priority} priorityText={todo.priorityText} />
      </td>
      <td className="border border-gray-300 px-3 py-2.5 text-center">
        <StatusToggle isCompleted={todo.isCompleted} onClick={() => onToggle(todo.id)} />
      </td>
      <td className="border border-gray-300 px-3 py-2.5 text-center">
        <DeleteButton onClick={() => onDelete(todo.id)} />
      </td>
    </tr>
  )
}
'@

# --- src/components/TodoTable.tsx ---
Write-ProjectFile "src\todo-app-client\src\components\TodoTable.tsx" @'
import { TodoItem } from '../types/todo'
import TodoRow from './TodoRow'

interface TodoTableProps {
  todos: TodoItem[]
  onToggle: (id: number) => void
  onDelete: (id: number) => void
}

export default function TodoTable({ todos, onToggle, onDelete }: TodoTableProps) {
  return (
    <div className="overflow-x-auto">
      <table className="w-full border-collapse">
        <thead>
          <tr>
            <th className="bg-gray-100 font-semibold border border-gray-300 px-3 py-2.5 text-left">タイトル</th>
            <th className="bg-gray-100 font-semibold border border-gray-300 px-3 py-2.5 text-left">期限</th>
            <th className="bg-gray-100 font-semibold border border-gray-300 px-3 py-2.5 text-center">優先度</th>
            <th className="bg-gray-100 font-semibold border border-gray-300 px-3 py-2.5 text-center">状態</th>
            <th className="bg-gray-100 font-semibold border border-gray-300 px-3 py-2.5 text-center">操作</th>
          </tr>
        </thead>
        <tbody>
          {todos.map((todo) => (
            <TodoRow key={todo.id} todo={todo} onToggle={onToggle} onDelete={onDelete} />
          ))}
        </tbody>
      </table>
    </div>
  )
}
'@

# --- src/components/DetailCard.tsx ---
Write-ProjectFile "src\todo-app-client\src\components\DetailCard.tsx" @'
import { TodoItem } from '../types/todo'
import PriorityBadge from './PriorityBadge'

interface DetailCardProps {
  todo: TodoItem
}

function formatDateTime(dateStr: string | null): string {
  if (!dateStr) return '-'
  const date = new Date(dateStr)
  const y = date.getFullYear()
  const m = String(date.getMonth() + 1).padStart(2, '0')
  const d = String(date.getDate()).padStart(2, '0')
  const hh = String(date.getHours()).padStart(2, '0')
  const mm = String(date.getMinutes()).padStart(2, '0')
  return `${y}/${m}/${d} ${hh}:${mm}`
}

export default function DetailCard({ todo }: DetailCardProps) {
  return (
    <div className="bg-white border border-gray-300 rounded-lg p-6 shadow-sm">
      <h2 className="text-xl font-bold mb-4">
        {todo.isCompleted ? (
          <span className="line-through text-gray-400">{todo.title}</span>
        ) : (
          todo.title
        )}
      </h2>
      <dl className="grid grid-cols-1 gap-3">
        <div>
          <dt className="font-semibold text-sm text-gray-500">説明</dt>
          <dd className="mt-1 whitespace-pre-wrap">{todo.description || '（なし）'}</dd>
        </div>
        <div>
          <dt className="font-semibold text-sm text-gray-500">作成日時</dt>
          <dd className="mt-1">{formatDateTime(todo.createdAt)}</dd>
        </div>
        <div>
          <dt className="font-semibold text-sm text-gray-500">期限日時</dt>
          <dd className="mt-1">{formatDateTime(todo.dueDate)}</dd>
        </div>
        <div>
          <dt className="font-semibold text-sm text-gray-500">優先度</dt>
          <dd className="mt-1">
            <PriorityBadge priority={todo.priority} priorityText={todo.priorityText} />
          </dd>
        </div>
        <div>
          <dt className="font-semibold text-sm text-gray-500">状態</dt>
          <dd className="mt-1">
            {todo.isCompleted ? (
              <span className="text-green-600 font-semibold">完了</span>
            ) : (
              <span className="text-yellow-600 font-semibold">未完了</span>
            )}
          </dd>
        </div>
      </dl>
    </div>
  )
}
'@

# --- src/components/TodoForm.tsx ---
Write-ProjectFile "src\todo-app-client\src\components\TodoForm.tsx" @'
import { useState, useEffect, FormEvent } from 'react'
import { TodoItem, CreateTodoDto, UpdateTodoDto } from '../types/todo'

interface TodoFormProps {
  initialData?: TodoItem
  onSubmit: (data: CreateTodoDto | UpdateTodoDto) => Promise<void>
  onCancel: () => void
  isEdit: boolean
}

export default function TodoForm({ initialData, onSubmit, onCancel, isEdit }: TodoFormProps) {
  const [title, setTitle] = useState('')
  const [description, setDescription] = useState('')
  const [dueDate, setDueDate] = useState('')
  const [priority, setPriority] = useState(1)
  const [errors, setErrors] = useState<Record<string, string>>({})
  const [isSubmitting, setIsSubmitting] = useState(false)

  useEffect(() => {
    if (initialData) {
      setTitle(initialData.title)
      setDescription(initialData.description || '')
      if (initialData.dueDate) {
        const date = new Date(initialData.dueDate)
        const y = date.getFullYear()
        const m = String(date.getMonth() + 1).padStart(2, '0')
        const d = String(date.getDate()).padStart(2, '0')
        const hh = String(date.getHours()).padStart(2, '0')
        const mm = String(date.getMinutes()).padStart(2, '0')
        setDueDate(`${y}-${m}-${d}T${hh}:${mm}`)
      }
      setPriority(initialData.priority)
    }
  }, [initialData])

  const handleSubmit = async (e: FormEvent) => {
    e.preventDefault()
    setErrors({})

    const trimmedTitle = title.trim()
    if (!trimmedTitle) {
      setErrors({ title: 'タイトルは必須です。' })
      return
    }

    setIsSubmitting(true)
    try {
      const data: CreateTodoDto | UpdateTodoDto = {
        title: trimmedTitle,
        description: description.trim() || undefined,
        dueDate: dueDate || undefined,
        priority,
      }
      await onSubmit(data)
    } catch (err) {
      if (err && typeof err === 'object' && 'errors' in err) {
        const apiError = err as { errors: Record<string, string[]> }
        const fieldErrors: Record<string, string> = {}
        for (const [key, messages] of Object.entries(apiError.errors)) {
          fieldErrors[key.toLowerCase()] = messages[0]
        }
        setErrors(fieldErrors)
      } else {
        setErrors({ general: '保存に失敗しました。' })
      }
    } finally {
      setIsSubmitting(false)
    }
  }

  return (
    <form onSubmit={handleSubmit} className="space-y-4">
      {errors.general && (
        <div className="bg-red-100 text-red-700 border border-red-300 p-3 rounded">
          {errors.general}
        </div>
      )}

      <div>
        <label htmlFor="title" className="block font-semibold mb-1">
          タイトル <span className="text-red-500">*</span>
        </label>
        <input
          type="text"
          id="title"
          value={title}
          onChange={(e) => setTitle(e.target.value)}
          className="w-full px-2.5 py-2 border border-gray-300 rounded focus:outline-none focus:ring-2 focus:ring-blue-500"
          placeholder="タスクのタイトルを入力"
        />
        {errors.title && <span className="text-red-500 text-sm">{errors.title}</span>}
      </div>

      <div>
        <label htmlFor="description" className="block font-semibold mb-1">説明</label>
        <textarea
          id="description"
          value={description}
          onChange={(e) => setDescription(e.target.value)}
          rows={4}
          className="w-full px-2.5 py-2 border border-gray-300 rounded focus:outline-none focus:ring-2 focus:ring-blue-500"
          placeholder="タスクの説明を入力（任意）"
        />
      </div>

      <div>
        <label htmlFor="dueDate" className="block font-semibold mb-1">期限日時</label>
        <input
          type="datetime-local"
          id="dueDate"
          value={dueDate}
          onChange={(e) => setDueDate(e.target.value)}
          className="w-full px-2.5 py-2 border border-gray-300 rounded focus:outline-none focus:ring-2 focus:ring-blue-500"
        />
      </div>

      <div>
        <label htmlFor="priority" className="block font-semibold mb-1">優先度</label>
        <select
          id="priority"
          value={priority}
          onChange={(e) => setPriority(Number(e.target.value))}
          className="w-full px-2.5 py-2 border border-gray-300 rounded focus:outline-none focus:ring-2 focus:ring-blue-500 bg-white"
        >
          <option value={0}>低</option>
          <option value={1}>中</option>
          <option value={2}>高</option>
        </select>
      </div>

      <div className="flex gap-3 pt-2">
        <button
          type="submit"
          disabled={isSubmitting}
          className="bg-blue-500 hover:bg-blue-700 text-white font-semibold px-4 py-2 rounded disabled:opacity-50"
        >
          {isSubmitting ? '保存中...' : isEdit ? '更新' : '作成'}
        </button>
        <button
          type="button"
          onClick={onCancel}
          className="bg-gray-500 hover:bg-gray-600 text-white font-semibold px-4 py-2 rounded"
        >
          キャンセル
        </button>
      </div>
    </form>
  )
}
'@

# --- src/pages/TodoListPage.tsx ---
Write-ProjectFile "src\todo-app-client\src\pages\TodoListPage.tsx" @'
import { useState, useEffect, useCallback } from 'react'
import { Link, useSearchParams } from 'react-router-dom'
import { TodoItem } from '../types/todo'
import { todoApi } from '../api/todoApi'
import FilterBar from '../components/FilterBar'
import TodoTable from '../components/TodoTable'
import EmptyState from '../components/EmptyState'

export default function TodoListPage() {
  const [todos, setTodos] = useState<TodoItem[]>([])
  const [loading, setLoading] = useState(true)
  const [searchParams, setSearchParams] = useSearchParams()

  const status = searchParams.get('status') || ''
  const priority = searchParams.get('priority') || ''
  const sortField = searchParams.get('sortField') || 'createdAt'
  const sortDirection = searchParams.get('sortDirection') || 'DESC'

  const fetchTodos = useCallback(async () => {
    setLoading(true)
    try {
      const params = {
        status: status || undefined,
        priority: priority || undefined,
        sortField: sortField || undefined,
        sortDirection: sortDirection || undefined,
      }
      const data = await todoApi.getAll(params)
      setTodos(data)
    } catch {
      setTodos([])
    } finally {
      setLoading(false)
    }
  }, [status, priority, sortField, sortDirection])

  useEffect(() => {
    fetchTodos()
  }, [fetchTodos])

  const updateParams = (key: string, value: string) => {
    const newParams = new URLSearchParams(searchParams)
    if (value) {
      newParams.set(key, value)
    } else {
      newParams.delete(key)
    }
    setSearchParams(newParams)
  }

  const handleToggle = async (id: number) => {
    try {
      await todoApi.toggleComplete(id)
    } catch { /* silent */ }
    fetchTodos()
  }

  const handleDelete = async (id: number) => {
    try {
      await todoApi.delete(id)
    } catch { /* silent */ }
    fetchTodos()
  }

  return (
    <div>
      <div className="flex justify-between items-center mb-4">
        <h2 className="text-xl font-bold">タスク一覧</h2>
        <Link
          to="/todos/new"
          className="bg-blue-500 hover:bg-blue-700 text-white font-semibold px-4 py-2 rounded"
        >
          新しいタスクを追加
        </Link>
      </div>

      <FilterBar
        status={status}
        priority={priority}
        sortField={sortField}
        sortDirection={sortDirection}
        onStatusChange={(v) => updateParams('status', v)}
        onPriorityChange={(v) => updateParams('priority', v)}
        onSortFieldChange={(v) => updateParams('sortField', v)}
        onSortDirectionChange={(v) => updateParams('sortDirection', v)}
      />

      {loading ? (
        <div className="text-center py-8 text-gray-500">読み込み中...</div>
      ) : todos.length === 0 ? (
        <EmptyState />
      ) : (
        <TodoTable todos={todos} onToggle={handleToggle} onDelete={handleDelete} />
      )}
    </div>
  )
}
'@

# --- src/pages/TodoDetailPage.tsx ---
Write-ProjectFile "src\todo-app-client\src\pages\TodoDetailPage.tsx" @'
import { useState, useEffect } from 'react'
import { useParams, useNavigate, Link } from 'react-router-dom'
import { TodoItem } from '../types/todo'
import { todoApi } from '../api/todoApi'
import DetailCard from '../components/DetailCard'

export default function TodoDetailPage() {
  const { id } = useParams<{ id: string }>()
  const navigate = useNavigate()
  const [todo, setTodo] = useState<TodoItem | null>(null)
  const [loading, setLoading] = useState(true)

  useEffect(() => {
    const fetchTodo = async () => {
      if (!id) {
        navigate('/')
        return
      }
      try {
        const data = await todoApi.getById(Number(id))
        setTodo(data)
      } catch {
        navigate('/')
      } finally {
        setLoading(false)
      }
    }
    fetchTodo()
  }, [id, navigate])

  const handleToggle = async () => {
    if (!todo) return
    try {
      const updated = await todoApi.toggleComplete(todo.id)
      setTodo(updated)
    } catch { /* silent */ }
  }

  const handleDelete = async () => {
    if (!todo) return
    if (window.confirm('本当に削除しますか？')) {
      try {
        await todoApi.delete(todo.id)
        navigate('/')
      } catch { /* silent */ }
    }
  }

  if (loading) {
    return <div className="text-center py-8 text-gray-500">読み込み中...</div>
  }

  if (!todo) {
    return null
  }

  return (
    <div>
      <div className="mb-4">
        <Link to="/" className="text-blue-500 hover:underline">
          ← 一覧に戻る
        </Link>
      </div>

      <DetailCard todo={todo} />

      <div className="flex gap-3 mt-6">
        <Link
          to={`/todos/${todo.id}/edit`}
          className="bg-blue-500 hover:bg-blue-700 text-white font-semibold px-4 py-2 rounded"
        >
          編集
        </Link>
        <button
          onClick={handleToggle}
          className={`font-semibold px-4 py-2 rounded text-white ${
            todo.isCompleted
              ? 'bg-gray-500 hover:bg-gray-600'
              : 'bg-green-500 hover:bg-green-700'
          }`}
        >
          {todo.isCompleted ? '未完了にする' : '完了にする'}
        </button>
        <button
          onClick={handleDelete}
          className="bg-red-500 hover:bg-red-700 text-white font-semibold px-4 py-2 rounded"
        >
          削除
        </button>
      </div>
    </div>
  )
}
'@

# --- src/pages/TodoFormPage.tsx ---
Write-ProjectFile "src\todo-app-client\src\pages\TodoFormPage.tsx" @'
import { useState, useEffect } from 'react'
import { useParams, useNavigate } from 'react-router-dom'
import { TodoItem, CreateTodoDto, UpdateTodoDto } from '../types/todo'
import { todoApi } from '../api/todoApi'
import TodoForm from '../components/TodoForm'

export default function TodoFormPage() {
  const { id } = useParams<{ id: string }>()
  const navigate = useNavigate()
  const isEdit = !!id
  const [initialData, setInitialData] = useState<TodoItem | undefined>(undefined)
  const [loading, setLoading] = useState(isEdit)

  useEffect(() => {
    if (isEdit && id) {
      const fetchTodo = async () => {
        try {
          const data = await todoApi.getById(Number(id))
          setInitialData(data)
        } catch {
          navigate('/')
        } finally {
          setLoading(false)
        }
      }
      fetchTodo()
    }
  }, [id, isEdit, navigate])

  const handleSubmit = async (data: CreateTodoDto | UpdateTodoDto) => {
    if (isEdit && id) {
      await todoApi.update(Number(id), data as UpdateTodoDto)
    } else {
      await todoApi.create(data as CreateTodoDto)
    }
    navigate('/')
  }

  const handleCancel = () => {
    if (isEdit && id) {
      navigate(`/todos/${id}`)
    } else {
      navigate('/')
    }
  }

  if (loading) {
    return <div className="text-center py-8 text-gray-500">読み込み中...</div>
  }

  return (
    <div>
      <h2 className="text-xl font-bold mb-4">
        {isEdit ? 'タスクを編集' : '新しいタスクを追加'}
      </h2>
      <TodoForm
        initialData={initialData}
        onSubmit={handleSubmit}
        onCancel={handleCancel}
        isEdit={isEdit}
      />
    </div>
  )
}
'@

# ============================================
# POST-SETUP
# ============================================
Write-Host "`n[Phase 4] Post-setup..." -ForegroundColor Yellow

# Copy legacy DB if available
$legacyDb = Join-Path $root "legacy-src\TodoApp\App_Data\TodoApp.db"
$targetDb = Join-Path $root "src\TodoApp.Api\TodoApp.db"
if ((Test-Path $legacyDb) -and (-not (Test-Path $targetDb))) {
    Copy-Item $legacyDb $targetDb
    Write-Host "  Copied legacy database: TodoApp.db"
} else {
    Write-Host "  Legacy DB not found or already exists. Seeder will create new data."
}

Write-Host "`n=== Setup Complete! ===" -ForegroundColor Green
Write-Host @"

Next steps:
  1. Backend build:
     cd src\TodoApp.Api
     dotnet restore
     dotnet build

  2. Frontend build:
     cd src\todo-app-client
     npm install
     npm run build

  3. Run the app:
     cd src\TodoApp.Api
     dotnet run

  App will be available at http://localhost:5000
"@ -ForegroundColor Cyan
