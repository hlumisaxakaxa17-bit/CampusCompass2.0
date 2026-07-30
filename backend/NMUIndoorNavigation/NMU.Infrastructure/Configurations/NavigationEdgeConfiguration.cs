using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NMU.Core.Entities;

namespace NMU.Infrastructure.Data.Configurations;

public class NavigationEdgeConfiguration : IEntityTypeConfiguration<NavigationEdge>
{
    public void Configure(EntityTypeBuilder<NavigationEdge> builder)
    {
        builder.HasKey(e => e.Id);

        builder.Property(e => e.Distance)
               .IsRequired();

        builder.HasOne(e => e.FromNode)
               .WithMany(n => n.SourceEdges)
               .HasForeignKey(e => e.FromNodeId)
               .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(e => e.ToNode)
               .WithMany(n => n.DestinationEdges)
               .HasForeignKey(e => e.ToNodeId)
               .OnDelete(DeleteBehavior.NoAction);
    }
}
