using EduHub.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EduHub.Infrastructure.Persistence;

public class EduHubDbContext(DbContextOptions<EduHubDbContext> options) : DbContext(options)
{
    public DbSet<Member> Members => Set<Member>();
    public DbSet<Club> Clubs => Set<Club>();
    public DbSet<Event> Events => Set<Event>();
    public DbSet<Registration> Registrations => Set<Registration>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Member>(b =>
        {
            b.ToTable("members");
            b.HasKey(m => m.Id);
            b.Property(m => m.StudentId).IsRequired().HasMaxLength(20);
            b.Property(m => m.FullName).IsRequired().HasMaxLength(150);
            b.Property(m => m.Email).IsRequired().HasMaxLength(200);
            b.HasIndex(m => m.StudentId).IsUnique();
            b.HasIndex(m => m.Email).IsUnique();
        });

        modelBuilder.Entity<Club>(b =>
        {
            b.ToTable("clubs");
            b.HasKey(c => c.Id);
            b.Property(c => c.Name).IsRequired().HasMaxLength(150);
            b.Property(c => c.Description).HasMaxLength(1000);
        });

        modelBuilder.Entity<Event>(b =>
        {
            b.ToTable("events");
            b.HasKey(e => e.Id);
            b.Property(e => e.Name).IsRequired().HasMaxLength(200);
            b.Property(e => e.Description).HasMaxLength(2000);
            b.Property(e => e.Location).HasMaxLength(200);
            b.Property(e => e.Capacity).HasDefaultValue(100);
            b.HasOne<Club>()
                .WithMany()
                .HasForeignKey(e => e.ClubId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Registration>(b =>
        {
            b.ToTable("registrations");
            b.HasKey(r => r.Id);
            b.Property(r => r.Status).IsRequired().HasMaxLength(20);
            b.HasOne<Member>()
                .WithMany()
                .HasForeignKey(r => r.MemberId)
                .OnDelete(DeleteBehavior.Cascade);
            b.HasOne<Event>()
                .WithMany()
                .HasForeignKey(r => r.EventId)
                .OnDelete(DeleteBehavior.Cascade);
            b.HasIndex(r => new { r.MemberId, r.EventId }).IsUnique();
        });
    }

    public async Task SeedAsync(CancellationToken ct = default)
    {
        if (await Clubs.AnyAsync(ct))
            return;

        var clubIt = Club.Create("CLB Công nghệ thông tin", "Chia sẻ kiến thức lập trình, AI và phát triển phần mềm.");
        var clubMusic = Club.Create("CLB Âm nhạc", "Giao lưu biểu diễn acoustic và sáng tác nhạc.");
        var clubEnglish = Club.Create("CLB Tiếng Anh", "Thực hành giao tiếp và kỹ năng thuyết trình tiếng Anh.");

        var eventWorkshop = Event.Create(
            "Workshop EF Core & PostgreSQL",
            clubIt.Id,
            DateTime.UtcNow.AddDays(7),
            2,
            "Thực hành Entity Framework Core 10 với PostgreSQL",
            "Phòng B201");

        var eventAcoustic = Event.Create(
            "Đêm nhạc Acoustic Chào Tân Sinh Viên",
            clubMusic.Id,
            DateTime.UtcNow.AddDays(14),
            50,
            "Giao lưu âm nhạc cuối tuần",
            "Hội trường A");

        var members = new[]
        {
            Member.Create("SV001", "Nguyễn Văn An", "an.sv001@eduhub.edu.vn"),
            Member.Create("SV002", "Trần Thị Bình", "binh.sv002@eduhub.edu.vn"),
            Member.Create("SV003", "Lê Hoàng Cường", "cuong.sv003@eduhub.edu.vn")
        };

        Clubs.AddRange(clubIt, clubMusic, clubEnglish);
        Events.AddRange(eventWorkshop, eventAcoustic);
        Members.AddRange(members);

        await SaveChangesAsync(ct);
    }
}
