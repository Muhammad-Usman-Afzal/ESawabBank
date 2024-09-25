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

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);


            modelBuilder.Entity<AppUsers>().Navigation(x => x.Duas).AutoInclude();
            modelBuilder.Entity<AppUsers>().Navigation(x => x.Lawahikeens).AutoInclude();
            modelBuilder.Entity<AppUsers>().Navigation(x => x.sawabRequests).AutoInclude();
            modelBuilder.Entity<AppUsers>().Navigation(x => x.UserTasks).AutoInclude();

            modelBuilder.Entity<EssaleSawab>().Navigation(x => x.Esawab).AutoInclude();
            modelBuilder.Entity<EssaleSawab>().Navigation(x => x.CreatedBy).AutoInclude();

            modelBuilder.Entity<EsawabSubCategory>().Navigation(x => x.Cat).AutoInclude();
            
            modelBuilder.Entity<EsawabDetails>().Navigation(x => x.Cat).AutoInclude();
            modelBuilder.Entity<EsawabDetails>().Navigation(x => x.SubCat).AutoInclude();


        }

        public DbSet<Models.AppUsers> AppUsers { get; set; } = default!;
        public DbSet<Models.Dua> Dua { get; set; } = default!;
        public DbSet<Models.EsawabDetails> EsawabDetails { get; set; } = default!;
        public DbSet<Models.EsawabCategory> EsawabCategories { get; set; } = default!;
        public DbSet<Models.EsawabSubCategory> EsawabSubCategories { get; set; } = default!;
        public DbSet<Models.EssaleSawab> EssaleSawab{ get; set; } = default!;
        public DbSet<Models.Lawahikeen> Lawahikeen { get; set; } = default!;
        public DbSet<Models.SawabRequest> SawabRequest { get; set; } = default!;
        public DbSet<Models.UserTask> UserTask { get; set; } = default!;
    }
}
