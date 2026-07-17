using GymManagement.DAL.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.DAL.Configurations
{
    public class GymUserConfiguration<T>
        : IEntityTypeConfiguration<T> where T : GymUser
    {
        public void Configure(EntityTypeBuilder<T> builder)
        {
            builder.Property(g => g.Name)
                .HasColumnType("varchar")
                .HasMaxLength(50);

            builder.Property(g => g.Email)
                .HasColumnType("varchar")
                .HasMaxLength(100);

            builder.HasIndex(g => g.Email)
                .IsUnique();

            builder.HasIndex(g => g.Phone)
                .IsUnique();

            builder.ToTable(tb => {
            tb.HasCheckConstraint("EmailCheck", "Email LIKE '_%@_%._%'");
            tb.HasCheckConstraint("PhoneCheck", "Phone LIKE '010%' or Phone LIKE '011%'  or Phone LIKE '012%'");
        });

            builder.OwnsOne(g => g.Address, address =>
            {
                address.Property(a => a.Street)
                    .HasColumnName("Street")
                    .HasColumnType("varchar")
                    .HasMaxLength(30);

                address.Property(a => a.City)
                    .HasColumnName("City")
                    .HasColumnType("varchar")
                    .HasMaxLength(30);
            }

            );

            //builder.Property(g => g.Phone)
            //    .HasColumnType("varchar")
            //    .HasMaxLength(11);
        }
    }
}
