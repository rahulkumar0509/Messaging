using Domain.Entity;
using Microsoft.EntityFrameworkCore;

public class MessagingDbContext: DbContext
{
    public DbSet<User> Users {get; set;}
    public MessagingDbContext(DbContextOptions<MessagingDbContext> option): base(option)
    {
        
    }
}