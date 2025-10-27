using Microsoft.EntityFrameworkCore;
using TrainJwtIdentity.Model;

namespace TrainJwtIdentity.Context
{
    public class UserContext(DbContextOptions<UserContext> options) : DbContext(options)
    {
        public DbSet<User> Users { get; set; }
    }
}
