using System;
using SmartBuyShared.Models;
using Microsoft.EntityFrameworkCore;
using SmartBuyShared.Enumerations;

namespace SmartBuyBackend.Data;

public class AppDataContext : DbContext
{
    public AppDataContext(DbContextOptions<AppDataContext> options) : base(options)
    {
        
    }
    public DbSet<Category> Categories {get; set;}
    public DbSet<SecondCategory> SecondCategories {get; set;}
    public DbSet<Comment> Comments {get; set;}
    public DbSet<AttributeProduct> Attributes {get; set;}
    public DbSet<AttributesProduct> AttributesOnProduct {get; set;}
    public DbSet<Datalogs> UserDatalogs {get; set;}
    public DbSet<District> Districts {get; set;}
    public DbSet<Town> Towns {get; set;}
    public DbSet<Street> Streets {get; set;}
    public DbSet<Product> Products {get; set;}
    public DbSet<ProductImage> ProductImages {get; set;}
    public DbSet<Option> Options {get; set;}
    public DbSet<UsersOptions> UserOptions {get; set;}
    public DbSet<User> Users {get; set;}
    public DbSet<Order> Orders {get; set;}
    public DbSet<CommentsAboutProduct> CommentsAboutProduct {get; set;}
    public DbSet<ProductInCart> ProductInCarts {get; set;}
    public DbSet<CardsUser> CardsUsers {get; set;}
    
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<Category>().ToTable("category");
        modelBuilder.Entity<SecondCategory>().ToTable("second_category");
        modelBuilder.Entity<Comment>().ToTable("comment");
        modelBuilder.Entity<AttributeProduct>().ToTable("attribute");
        modelBuilder.Entity<AttributesProduct>().ToTable("attributes_product").HasKey(ap => new {ap.IdProduct, ap.IdAttribute});
        modelBuilder.Entity<Datalogs>().ToTable("datalogs");
        modelBuilder.Entity<District>().ToTable("district");
        modelBuilder.Entity<Town>().ToTable("town");
        modelBuilder.Entity<Street>().ToTable("street");
        modelBuilder.Entity<Product>().ToTable("product");
        modelBuilder.Entity<ProductImage>().ToTable("image");
        modelBuilder.Entity<Option>().ToTable("option");
        modelBuilder.Entity<UsersOptions>().ToTable("users_options").HasKey(ap => new {ap.IdOption, ap.IdUser});
        modelBuilder.Entity<User>().ToTable("users");
        modelBuilder.Entity<Order>().ToTable("orders");
        modelBuilder.Entity<CommentsAboutProduct>().ToTable("comment_product").HasKey(ap => new {ap.IdComment, ap.IdProduct, ap.IdUser});
        modelBuilder.Entity<ProductInCart>().ToTable("product_in_cart").HasKey(ap => new {ap.IdOrder, ap.IdProduct, ap.IdUser});
        modelBuilder.Entity<CardsUser>().ToTable("cards_user");

        modelBuilder.HasPostgresEnum<CommentStatusEnum>("comment_status");
        modelBuilder.HasPostgresEnum<CommentTypeEnum>("comment_type");
        modelBuilder.HasPostgresEnum<NunitEnum>("nunit");
        modelBuilder.HasPostgresEnum<PaymentSystemEnum>("payment_status");
        modelBuilder.HasPostgresEnum<CardTypeEnum>("card_type");
        modelBuilder.HasPostgresEnum<CardStatusEnum>("card_status");

        modelBuilder.HasPostgresEnum<AccountStatusEnum>("account_status");
        modelBuilder.HasPostgresEnum<OrderStatusEnum>("order_status");
        modelBuilder.HasPostgresEnum<TypeDeliveryEnum>("type_delivery");
        modelBuilder.HasPostgresEnum<TypePaymentEnum>("type_payment");
        modelBuilder.HasPostgresEnum<RoleEnum>("role");

    }   
}
