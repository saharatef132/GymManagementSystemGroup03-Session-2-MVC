using GymManagementSystemGroup03.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace GymManagementSystemGroup03.Configurations
{
    public class GymUserConfiguration<T> : IEntityTypeConfiguration<T> where T : GymUser
    {
        public void Configure(EntityTypeBuilder<T> builder)
        {
            builder.Property(x => x.Name).HasColumnType("nvarchar(100)").HasMaxLength(100);
            builder.Property(x => x.Phone).HasColumnType("nvarchar(100)").HasMaxLength(11);
            builder.HasIndex(x => x.Email).IsUnique();
            builder.HasIndex(x => x.Phone).IsUnique();
            builder.ToTable(T =>


               {
                   T.HasCheckConstraint("EmailFormats", "Email like '_%@%._%'");
                   T.HasCheckConstraint("PhoneFormats", "len(Phone) = 11 AND Phone like '011%'or Phone like '012%'or Phone like '015%'or Phone like '010%'");
               }
           );
            builder.ComplexProperty(x => x.Address);
        }
    
    }
}
