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

        // 読み取り時に複数の日付形式に対応（レガシー形式 + ISO 8601）
        private static readonly string[] ReadFormats = new[]
        {
            "yyyy-MM-dd HH:mm:ss",
            "yyyy-MM-ddTHH:mm:ss.fffffffzzz",
            "yyyy-MM-ddTHH:mm:ss.fffffff",
            "yyyy-MM-ddTHH:mm:sszzz",
            "yyyy-MM-ddTHH:mm:ss",
            "yyyy-MM-dd",
        };

        private static DateTime ParseDateTime(string v)
        {
            if (DateTime.TryParseExact(v, ReadFormats, CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out var result))
                return result;

            // フォールバック: 汎用パース
            return DateTime.Parse(v, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind);
        }

        public TodoDbContext(DbContextOptions<TodoDbContext> options) : base(options) { }

        public DbSet<TodoItem> TodoItems { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            var dateTimeConverter = new ValueConverter<DateTime, string>(
                v => v.ToString(DateFormat, CultureInfo.InvariantCulture),
                v => ParseDateTime(v));

            var nullableDateTimeConverter = new ValueConverter<DateTime?, string?>(
                v => v.HasValue
                    ? v.Value.ToString(DateFormat, CultureInfo.InvariantCulture)
                    : null,
                v => !string.IsNullOrEmpty(v)
                    ? ParseDateTime(v)
                    : (DateTime?)null);

            modelBuilder.Entity<TodoItem>(entity =>
            {
                entity.ToTable("TodoItems");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Title).IsRequired();
                entity.Property(e => e.Priority).IsRequired();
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