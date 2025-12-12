using BlogContent.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BlogContent.Data
{
  public class AppDbContext: IdentityDbContext<IdentityUser>
    //public class AppDbContext:DbContext// that is first
    {

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {
        
        
        }

        public DbSet<Post> Posts { get; set; }
        public DbSet<Category> Categories { get; set; }

        public DbSet<Comment> Comments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Category>().HasData(
                new Category { CategoryId = 1, CategoryName = "Plant" },
                new Category { CategoryId = 2, CategoryName = "Technology" },
                new Category { CategoryId = 3, CategoryName = "Health" });

            modelBuilder.Entity<Post>().HasData(
                new Post { PostId = 1,
                    PostTitle = "Plant Post 1",
                    PostContent="Content of Plant Post 1",
                    PostAuthor="John Dee",
                    PostPublishedDate=new DateTime(2020,2,1),
                    CategoryId=1,
                    PostFeatureImagePath= "plant_post_one.jpg",
                    


                },
                new Post
                {
                    PostId=2,
                    PostTitle="Technology Post 1",
                    PostContent="Content of Technology Post 1",
                    PostAuthor="Dee Morgan",
                    PostPublishedDate=new DateTime(2019,4,3),
                    CategoryId=2,
                    PostFeatureImagePath= "tech_post_one.jpg",
                },
                new Post
                {
                    PostId = 3,
                    PostTitle = "Health Post 1",
                    PostContent = "Content of Health Post 1",
                    PostAuthor = "Dr May Yi Win",
                    PostPublishedDate = new DateTime(2023, 1, 7),
                    CategoryId = 3,
                    PostFeatureImagePath = "heal_post_one.jpg",
                }
               
                );
        }
    }
}
