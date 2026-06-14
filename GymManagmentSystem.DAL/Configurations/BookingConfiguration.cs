using GymManagmentSystem.DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagmentSystem.DAL.Configurations
{
    public class BookingConfiguration : IEntityTypeConfiguration<Booking>
    {
        public void Configure(EntityTypeBuilder<Booking> builder)
        {
            //builder.Ignore(b => b.Id);
            

            builder.Property(b => b.CreatedAt)
                .HasColumnName("BookingDate")
                .HasDefaultValueSql("GETDATE()");

            #region Relationships
            builder.HasOne(x => x.Session)
                .WithMany(x => x.SessionMembers)
                .HasForeignKey(x => x.SessionId)
                 .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(x=>x.Member)
                .WithMany(x=>x.MemberSessions)
                .HasForeignKey(x=>x.MemberId)
                .OnDelete(DeleteBehavior.NoAction);


            // index for fast search 
            builder.HasIndex(x => new { x.MemberId, x.SessionId });
                
            #endregion
        }
    }
}
