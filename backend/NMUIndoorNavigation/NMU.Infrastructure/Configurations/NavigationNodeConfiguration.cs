using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NMU.Core.Entities;

namespace NMU.Infrastructure.Data.Configurations;

public class NavigationNodeConfiguration : IEntityTypeConfiguration<NavigationNode>
{
    public void Configure(EntityTypeBuilder<NavigationNode> builder)
    {
        builder.HasKey(n => n.Id);

        builder.Property(n => n.Name)
               .HasMaxLength(100)
               .IsRequired();

        builder.Property(n => n.Type)
               .IsRequired();

        builder.HasOne(n => n.Building)
               .WithMany()
               .HasForeignKey(n => n.BuildingId)
               .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(n => n.Floor)
               .WithMany()
               .HasForeignKey(n => n.FloorId)
               .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(n => n.Room)
               .WithMany()
               .HasForeignKey(n => n.RoomId)
               .OnDelete(DeleteBehavior.NoAction);
    }
}
