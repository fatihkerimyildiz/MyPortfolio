using Microsoft.EntityFrameworkCore;
using MyPortfolio.DataAccessLayer.Entities;

namespace MyPortfolio.DataAccessLayer.Context
{
    public class MyPortfolioContext : DbContext
    {
        // override o metodun işlemi aynı kalsın, ama bizim istediğimiz formatta çalışsın anlamına geliyor.
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                "Server=FATIH\\SQLEXPRESS;Initial Catalog=MyPortfolioDb;Integrated Security=True;Encrypt=False;"
            );
        }
        public DbSet<About> Abouts { get; set; }
        public DbSet<Contact> Contacts { get; set; }
        public DbSet<Experience> Experiences { get; set; }
        public DbSet<Feature> Features { get; set; }
        public DbSet<Message> Messages { get; set; }
        public DbSet<Portfolio> Portfolios { get; set; }
        public DbSet<Skill> Skills { get; set; }
        public DbSet<SocialMedia> SocialMedias { get; set; }
        public DbSet<Testimonial> Testimonials { get; set; }
        public DbSet<ToDoList> ToDoLists { get; set; }
    }
}
