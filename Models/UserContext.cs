using System;
using Microsoft.EntityFrameworkCore;

namespace SecureAuthApp.Models
{
    public class UserContext : DbContext
    {
        public UserContext(DbContextOptions<UserContext> options) : base(options)
        {
        }
        public DbSet<UserModel> Users { get; set; } 
    }
}
