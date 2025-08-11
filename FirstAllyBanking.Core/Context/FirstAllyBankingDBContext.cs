using FirstAllyBanking.Core.Entities;
using FirstAllyBanking.Core.Helpers;
using Microsoft.EntityFrameworkCore;

namespace FirstAllyBanking.Core.Context
{
    public class FirstAllyBankingDBContext : DbContext
    {
        private readonly ICryptographyService _crypto;
        private readonly AuditInterceptor _auditInterceptor;
        public FirstAllyBankingDBContext(ICryptographyService crypto, DbContextOptions<FirstAllyBankingDBContext> options, AuditInterceptor auditInterceptor) : base(options)
        {
            _crypto = crypto ?? throw new ArgumentNullException(nameof(crypto));
            _auditInterceptor = auditInterceptor ?? throw new ArgumentNullException(nameof(auditInterceptor));
        }

        public DbSet<Account> Account { get; set; }
        public DbSet<CustomerInformation> CustomerInformation { get; set; }
        //public DbSet<AccountStatement> AccountStatement { get; set; }
        public DbSet<AuditLog> AuditLog { get; set; }
        public DbSet<Transactions> TransactionInformation { get; set; }
        public DbSet<TableAuditLog> TableAuditLog { get; set; }
        public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            var crypto = _crypto; 

            modelBuilder.Entity<CustomerInformation>(entity =>
            {
                entity.Property(e => e.address)
                    .IsRequired()
                    .HasColumnType("nvarchar(max)")
                    .HasConversion(
                    v => crypto.Encrypt(v),
                    v => crypto.Decrypt(v)
                    );
                //.HasConversion(new EncryptedConverter(crypto));

                entity.Property(e => e.email)
                    .IsRequired()
                    .HasColumnType("nvarchar(max)")
                    .HasConversion(
                    v => crypto.Encrypt(v),
                    v => crypto.Decrypt(v)
                    );

                entity.Property(e => e.phone_number)
                    .IsRequired()
                    .HasColumnType("nvarchar(max)")
                    .HasConversion(
                    v => crypto.Encrypt(v),
                    v => crypto.Decrypt(v)
                    );

                entity.Property(e => e.id_number)
                    .IsRequired()
                    .HasColumnType("nvarchar(max)")
                    .HasConversion(
                    v => crypto.Encrypt(v),
                    v => crypto.Decrypt(v)
                    );

                entity.Property(e => e.mothers_maiden_name)
                    .IsRequired()
                    .HasColumnType("nvarchar(max)")
                    .HasConversion(
                    v => crypto.Encrypt(v),
                    v => crypto.Decrypt(v)
                    );

                entity.Property(e => e.bvn_number)
                    .IsRequired()
                    .HasColumnType("nvarchar(max)")
                    .HasConversion(
                    v => crypto.Encrypt(v),
                    v => crypto.Decrypt(v)
                    );
            });
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.AddInterceptors(_auditInterceptor);
        }


    }
}
