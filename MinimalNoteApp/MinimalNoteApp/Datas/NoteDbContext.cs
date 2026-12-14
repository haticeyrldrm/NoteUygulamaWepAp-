using Microsoft.EntityFrameworkCore;
using MinimalNoteApp.Models;

namespace MinimalNoteApp.Datas
{
    public class NoteDbContext:DbContext
    {
        public NoteDbContext( DbContextOptions<NoteDbContext> options):base(options)
        {      
        }

        public  DbSet<Note> Notes { get; set; }
        public  DbSet<User> Users { get; set; }


        //veri tabanına gönderilen bilgileri istediğimiz kriterlerde gitsin diye burda düzenlene işlemi yaporuz 
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            
            modelBuilder.Entity<Note>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Title).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Content).IsRequired().HasMaxLength(1000);
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("getDate()");
                entity.Property(e => e.UpdatedAt).IsRequired(false);

                entity.HasOne(n=>n.User)
                .WithMany(User=>User.Notes)
                .HasForeignKey(n=>n.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            });


            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.UserName).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Email).IsRequired().HasMaxLength(100);
                entity.Property(e => e.PasswordHash).IsRequired();
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("getDate()");
            });

            base.OnModelCreating(modelBuilder);


        }

    }
}
