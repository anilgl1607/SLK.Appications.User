using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SLK.EfCore.Entities;
using SLK.EfCore.Mappings;

namespace SLK.EfCore
{
    public class UserContext : DbContext
    {
        private readonly string _connectionString = string.Empty;
        private readonly ILoggerFactory _factory;

        public DbSet<UserEntity> Users { get; set; } = null!;
        public DbSet<UserLoginEntity> UserLogins { get; set; } = null!;
        public DbSet<RoleEntity> Roles { get; set; } = null!;
        public DbSet<RolePermissionsEntity> RolePermissions { get; set; } = null!;
        public DbSet<BranchEntity> Branches { get; set; } = null!;
        public DbSet<BranchAssigningEntity> BranchAssignings { get; set; } = null!;
        public DbSet<PermissionsEntity> Permissions { get; set; } = null!;
        public DbSet<SystemConfigEntity> SystemConfigs { get; set; } = null!;
        public DbSet<LoginTokenEntity> LoginTokens { get; set; } = null!;
        public DbSet<CategoryEntity> Categories { get; set; } = null!;
        public DbSet<CategoryItemEntity> CategoryItems { get; set; } = null!;
        public DbSet<ItemGroupEntity> ItemGroups { get; set; } = null!;
        public DbSet<ColumnConfigEntity> ColumnConfigs { get; set; }

        public UserContext(string connectionString, ILoggerFactory factory)
        {
            _connectionString = connectionString;
            _factory = factory;
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);

            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseNpgsql(_connectionString, options =>
                {
                    options.EnableRetryOnFailure(
                        maxRetryCount: 5,
                        maxRetryDelay: TimeSpan.FromSeconds(10),
                        errorCodesToAdd: null
                    );
                });

                optionsBuilder.UseLoggerFactory(_factory);
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            //modelBuilder.ApplyConfigurationsFromAssembly(typeof(UserContext).Assembly);

            modelBuilder.ApplyConfiguration(new UserConfigMap());
            modelBuilder.ApplyConfiguration(new UserLoginConfigMap());
            modelBuilder.ApplyConfiguration(new RoleConfigMap());
            modelBuilder.ApplyConfiguration(new BranchConfigMap());
            modelBuilder.ApplyConfiguration(new BranchAssigningConfigMap());
            modelBuilder.ApplyConfiguration(new PermissionsConfigMap());
            modelBuilder.ApplyConfiguration(new RolePermissionsConfig());
            modelBuilder.ApplyConfiguration(new SystemConfigMap());
            modelBuilder.ApplyConfiguration(new LoginTokenConfigMap());
            modelBuilder.ApplyConfiguration(new CategoryConfigMap());
            modelBuilder.ApplyConfiguration(new CategoryItemConfigMap());
            modelBuilder.ApplyConfiguration(new ItemGroupConfigMap());
            modelBuilder.ApplyConfiguration(new ColumnsConfigMap());
        }
    }
}
