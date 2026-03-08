using Infrastructure.Persistence.EFC.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.EFC.Configurations;

public sealed class SessionEntityConfiguration : IEntityTypeConfiguration<SessionEntity>
{
    public void Configure(EntityTypeBuilder<SessionEntity> builder)
    {
        builder.ToTable("Sessions");

        builder.HasKey(s => s.Id);

        builder.Property(s => s.Id)
            .IsRequired();

        builder.Property(s => s.SessionOwnerId)
            .IsRequired();

        builder.Property(s => s.Location)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(s => s.CourtDescription)
            .HasMaxLength(200);

        builder.Property(s => s.PlayerLevel)
            .HasMaxLength(50);

        builder.Property(s => s.SportType)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(s => s.TotalPrice)
            .HasColumnType("decimal(10,2)");

        builder.Property(s => s.CreatedAt)
            .IsRequired();
    }
}
