
using G_NET_12_EF04.Models;
using G_NET_12_EF04.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace G_NET_12_EF04.Configurations
{
    public class CustomerAccountConfig : IEntityTypeConfiguration<CustomerAccount>
    {
        public void Configure(EntityTypeBuilder<CustomerAccount> builder)
        {
            builder.HasKey(x => new { x.CustomerId, x.AccountId });

            builder.HasOne(x => x.Customer)
                   .WithMany(c => c.CustomerAccounts)
                   .HasForeignKey(x => x.CustomerId);

            builder.HasOne(x => x.Account)
                   .WithMany(a => a.CustomerAccounts)
                   .HasForeignKey(x => x.AccountId);
        }
    }
}