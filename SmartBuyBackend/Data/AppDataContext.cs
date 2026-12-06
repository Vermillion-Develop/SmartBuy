using System;
using SmartBuyShared.Models;
using Microsoft.EntityFrameworkCore;

namespace SmartBuyBackend.Data;

public class AppDataContext : DbContext
{
    public AppDataContext(DbContextOptions<AppDataContext> options) : base(options)
    {
        
    }
    public DbSet<Category> Categories {get; set;}
    public DbSet<SecondCategory> SecondCategories {get; set;}
    
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<Category>().ToTable("category");
        modelBuilder.Entity<SecondCategory>().ToTable("second_category");
        
    }   
}
