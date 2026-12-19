
using AVPS.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace AVPS.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    // Database tables
    public DbSet<Video> Videos => Set<Video>();

    public DbSet<ProcessingJob> ProcessingJobs => Set<ProcessingJob>();

    public DbSet<ProcessingResult> ProcessingResults => Set<ProcessingResult>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Video configuration
        modelBuilder.Entity<Video>(entity =>
        {
            entity.HasKey(v => v.Id);

            entity.Property(v => v.OriginalFileName)
                .HasMaxLength(255)
                .IsRequired();

            entity.Property(v => v.StoredFileName)
                .HasMaxLength(255)
                .IsRequired();

            entity.Property(v => v.StoragePath)
                .HasMaxLength(1000)
                .IsRequired();

            entity.Property(v => v.ContentType)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(v => v.DurationSeconds)
                .HasPrecision(12, 3);

            entity.HasIndex(v => v.StoredFileName)
                .IsUnique();
        });

        // ProcessingJob configuration
        modelBuilder.Entity<ProcessingJob>(entity =>
        {
            entity.HasKey(j => j.Id);

            entity.Property(j => j.Status)
                .HasConversion<string>()
                .HasMaxLength(30);

            entity.Property(j => j.ErrorMessage)
                .HasColumnType("text");

            entity.HasOne(j => j.Video)
                .WithMany(v => v.ProcessingJobs)
                .HasForeignKey(j => j.VideoId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(j => j.VideoId);
            entity.HasIndex(j => j.Status);
        });

        // ProcessingResult configuration
        modelBuilder.Entity<ProcessingResult>(entity =>
        {
            entity.HasKey(r => r.Id);

            entity.Property(r => r.OutputPath)
                .HasMaxLength(1000)
                .IsRequired();

            entity.Property(r => r.OutputFormat)
                .HasMaxLength(50)
                .IsRequired();

            entity.HasOne(r => r.ProcessingJob)
                .WithMany(j => j.ProcessingResults)
                .HasForeignKey(r => r.ProcessingJobId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(r => r.ProcessingJobId);
        });
    }
}
