using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace RetailPOS.Data
{
    public class AuthDbContext : IdentityDbContext
    {
        public AuthDbContext(
            DbContextOptions<AuthDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            var adminRoleId = "08f6a98b-cca0-4e7c-af43-203490c1faca";
            var cashierRoleId = "9af32750-1f57-4b8e-ab75-1d57f3ea98c6";

            var roles = new List<IdentityRole>
            {
                new IdentityRole
                {
                    Id = adminRoleId,
                    ConcurrencyStamp = adminRoleId,
                    Name = "Admin",
                    NormalizedName = "ADMIN"
                },
                new IdentityRole
                {
                    Id = cashierRoleId,
                    ConcurrencyStamp = cashierRoleId,
                    Name = "Cashier",
                    NormalizedName = "CASHIER"
                }
            };

            builder.Entity<IdentityRole>().HasData(roles);
        }
    }
}