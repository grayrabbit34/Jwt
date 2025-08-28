using System;
using System.Collections.Generic;

namespace Jwt.Context
{
    public class JwtContext : IdentityDbContext
    {
        public JwtContext(DbContextOptions<IdentityDbContext> options) : base(options)
        {

        }
        public DbSet<UserEntity> Users { get; set; }
    }
}

