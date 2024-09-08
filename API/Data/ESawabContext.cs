using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Models;

namespace API.Data
{
    public class ESawabContext : DbContext
    {
        public ESawabContext (DbContextOptions<ESawabContext> options)
            : base(options)
        {
        }

        public DbSet<Models.AppUsers> AppUsers { get; set; } = default!;
    }
}
