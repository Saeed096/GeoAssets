using GeoAssets.Web.Shared.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace GeoAssets.Web.Shared.Data;

/// <summary>
/// The one EF Core context (architecture §1, D-010). Tables, constraints and indexes follow docs/03-design/data-model.md (T-04).
/// The database enforces the data rules itself; the slices check first to give friendly messages.
/// </summary>
public sealed class GeoAssetsDbContext(DbContextOptions<GeoAssetsDbContext> options) : DbContext(options)
{
    public const string AssetNumberSequence = "asset_number_seq";

    public DbSet<User> Users => Set<User>();

    public DbSet<Category> Categories => Set<Category>();

    /// <summary>Active assets only: deleted ones are hidden by the query filter (BR-5). Use IgnoreQueryFilters to see them (BR-8).</summary>
    public DbSet<Asset> Assets => Set<Asset>();

    public DbSet<KingdomBoundary> KingdomBoundaries => Set<KingdomBoundary>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasPostgresExtension("postgis");
        modelBuilder.HasPostgresExtension("pg_trgm");
        modelBuilder.HasSequence<long>(AssetNumberSequence);

        modelBuilder.Entity<User>(user =>
        {
            user.ToTable("users", table => table.HasCheckConstraint("ck_users_role", "role IN (1, 2)"));
            user.HasKey(u => u.Id).HasName("pk_users");
            user.Property(u => u.Id).HasColumnName("id");
            user.Property(u => u.Username).HasColumnName("username").HasMaxLength(50);
            user.Property(u => u.UsernameNormalized).HasColumnName("username_normalized").HasMaxLength(50);
            user.Property(u => u.PasswordHash).HasColumnName("password_hash");
            user.Property(u => u.Role).HasColumnName("role");
            // The sentinel lets an account be inserted as inactive although the column default is true.
            user.Property(u => u.IsActive).HasColumnName("is_active").HasDefaultValue(true).HasSentinel(true);
            user.Property(u => u.SecurityStamp).HasColumnName("security_stamp");
            user.Property(u => u.MustChangePassword).HasColumnName("must_change_password").HasDefaultValue(false);
            user.Property(u => u.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("now()");
            user.HasIndex(u => u.UsernameNormalized).IsUnique().HasDatabaseName("ux_users_username_normalized");
        });

        modelBuilder.Entity<Category>(category =>
        {
            category.ToTable("categories");
            category.HasKey(c => c.Id).HasName("pk_categories");
            category.Property(c => c.Id).HasColumnName("id");
            category.Property(c => c.NameAr).HasColumnName("name_ar").HasMaxLength(100);
            category.Property(c => c.NameEn).HasColumnName("name_en").HasMaxLength(100);
            category.Property(c => c.NameArNormalized).HasColumnName("name_ar_normalized").HasMaxLength(100);
            category.Property(c => c.NameEnNormalized).HasColumnName("name_en_normalized").HasMaxLength(100);
            category.HasIndex(c => c.NameArNormalized).IsUnique().HasDatabaseName("ux_categories_name_ar_normalized");
            category.HasIndex(c => c.NameEnNormalized).IsUnique().HasDatabaseName("ux_categories_name_en_normalized");
        });

        modelBuilder.Entity<Asset>(asset =>
        {
            const string activeOnly = "is_deleted = false";
            asset.ToTable("assets", table => table.HasCheckConstraint("ck_assets_status", "status IN (1, 2, 3)"));
            asset.HasKey(a => a.Id).HasName("pk_assets");
            asset.Property(a => a.Id).HasColumnName("id");
            asset.Property(a => a.AssetNumber).HasColumnName("asset_number")
                .HasDefaultValueSql($"nextval('{AssetNumberSequence}')")
                .Metadata.SetAfterSaveBehavior(PropertySaveBehavior.Throw);
            asset.Property(a => a.Name).HasColumnName("name").HasMaxLength(100);
            asset.Property(a => a.NameSearch).HasColumnName("name_search").HasMaxLength(100);
            asset.Property(a => a.CategoryId).HasColumnName("category_id");
            asset.Property(a => a.Status).HasColumnName("status");
            asset.Property(a => a.Location).HasColumnName("location").HasColumnType("geography(Point, 4326)");
            asset.Property(a => a.Notes).HasColumnName("notes").HasMaxLength(1000);
            asset.Property(a => a.PhotoFile).HasColumnName("photo_file").HasMaxLength(100);
            asset.Property(a => a.RegisteredAt).HasColumnName("registered_at").HasDefaultValueSql("now()")
                .Metadata.SetAfterSaveBehavior(PropertySaveBehavior.Throw);
            asset.Property(a => a.IsDeleted).HasColumnName("is_deleted").HasDefaultValue(false);
            asset.Property(a => a.DeletedAt).HasColumnName("deleted_at");
            asset.Property(a => a.IsSynthetic).HasColumnName("is_synthetic").HasDefaultValue(false);
            asset.Property(a => a.Version).IsRowVersion();

            asset.HasOne(a => a.Category).WithMany().HasForeignKey(a => a.CategoryId)
                .OnDelete(DeleteBehavior.Restrict).HasConstraintName("fk_assets_category");
            asset.HasQueryFilter(a => !a.IsDeleted);

            asset.HasIndex(a => a.AssetNumber).IsUnique().HasDatabaseName("ux_assets_asset_number");
            asset.HasIndex(a => a.Location).HasMethod("gist").HasDatabaseName("ix_assets_location");
            asset.HasIndex(a => new { a.CategoryId, a.Status, a.RegisteredAt })
                .HasFilter(activeOnly).HasDatabaseName("ix_assets_active_filters");
            asset.HasIndex(a => a.NameSearch).HasMethod("gin").HasOperators("gin_trgm_ops")
                .HasFilter(activeOnly).HasDatabaseName("ix_assets_active_name_search");
        });

        modelBuilder.Entity<KingdomBoundary>(boundary =>
        {
            boundary.ToTable("kingdom_boundary");
            boundary.HasKey(b => b.Id).HasName("pk_kingdom_boundary");
            boundary.Property(b => b.Id).HasColumnName("id").ValueGeneratedNever();
            boundary.Property(b => b.Source).HasColumnName("source");
            boundary.Property(b => b.Area).HasColumnName("area").HasColumnType("geography(MultiPolygon, 4326)");
            boundary.HasIndex(b => b.Area).HasMethod("gist").HasDatabaseName("ix_kingdom_boundary_area");
        });
    }
}
