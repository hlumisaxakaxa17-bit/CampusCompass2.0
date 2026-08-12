using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;
using Microsoft.EntityFrameworkCore;
using NMU.Core.Entities;

namespace NMU.Infrastructure.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Campus> Campuses => Set<Campus>();
    public DbSet<Building> Buildings => Set<Building>();
    public DbSet<Floor> Floors => Set<Floor>();
    public DbSet<Room> Rooms => Set<Room>();
    public DbSet<NavigationNode> NavigationNodes => Set<NavigationNode>();
    public DbSet<QRCode> QRCodes => Set<QRCode>();
    public DbSet<NavigationEdge> NavigationEdges => Set<NavigationEdge>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<NavigationNode>()
            .HasOne(n => n.Building)
            .WithMany()
            .HasForeignKey(n => n.BuildingId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<NavigationNode>()
            .HasOne(n => n.Floor)
            .WithMany()
            .HasForeignKey(n => n.FloorId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<NavigationNode>()
            .HasOne(n => n.Room)
            .WithMany()
            .HasForeignKey(n => n.RoomId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<NavigationEdge>()
            .HasOne(e => e.FromNode)
            .WithMany()
            .HasForeignKey(e => e.FromNodeId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<NavigationEdge>()
            .HasOne(e => e.ToNode)
            .WithMany()
            .HasForeignKey(e => e.ToNodeId)
            .OnDelete(DeleteBehavior.NoAction);
Builder.Entity<QRCode>()
            .HasOne(q => q.NavigationNode)
            .WithMany(n => n.QRCodes)
            .HasForeignKey(q => q.NavigationNodeId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
