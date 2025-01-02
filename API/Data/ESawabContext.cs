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
        public ESawabContext(DbContextOptions<ESawabContext> options)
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


            #region Seed EsawabCategory
            modelBuilder.Entity<EsawabCategory>().HasData(
               new EsawabCategory { Id = 1, Name = "The Holly Quran" },
               new EsawabCategory { Id = 2, Name = "Wazaif" }
               );

            #endregion

            #region Seed EsawabSubCategory
            modelBuilder.Entity<EsawabSubCategory>().HasData(
               new EsawabSubCategory { Id = 1, CatId = 1, SubCatName = "Whole Quran (پورا قرآن)" },
               new EsawabSubCategory { Id = 2, CatId = 1, SubCatName = "Sipara (سیپرا)" },
               new EsawabSubCategory { Id = 3, CatId = 1, SubCatName = "Surah (سورہ)" },
               new EsawabSubCategory { Id = 4, CatId = 1, SubCatName = "Ruko (رکوع)" },
               new EsawabSubCategory { Id = 5, CatId = 1, SubCatName = "Manzil (منزل)" },
               new EsawabSubCategory { Id = 6, CatId = 2, SubCatName = "By Quran (بذریعہ قرآن)" },
               new EsawabSubCategory { Id = 7, CatId = 2, SubCatName = "By Hadees (بذریعہ حدیث)" }
               );

            #endregion

            #region Seed EsawabDetails
            modelBuilder.Entity<EsawabDetails>().HasData(
               new EsawabDetails { Id = 1, Name = "Alif Lam Meem (الم)", CatId = 1, SubCatId = 2 },
               new EsawabDetails { Id = 2, Name = "Sayaqool (سیقول)", CatId = 1, SubCatId = 2 },
               new EsawabDetails { Id = 4, Name = "Lan Tanaalu (لن تنالوا)", CatId = 1, SubCatId = 2 },
               new EsawabDetails { Id = 3, Name = "Tilkal Rusul (تلك الرسل)", CatId = 1, SubCatId = 2 },
               new EsawabDetails { Id = 5, Name = "Wal Mohsanat (والمحصنات)", CatId = 1, SubCatId = 2 },
               new EsawabDetails { Id = 6, Name = "La Yuhibbullah (لا يحب الله)", CatId = 1, SubCatId = 2 },
               new EsawabDetails { Id = 7, Name = "Wa Iza Samiu (وإذا سمعوا)", CatId = 1, SubCatId = 2 },
               new EsawabDetails { Id = 8, Name = "Wa Lau Annana (ولو أننا)", CatId = 1, SubCatId = 2 },
               new EsawabDetails { Id = 9, Name = "Qad Aflaha (قد أفلح)", CatId = 1, SubCatId = 2 },
               new EsawabDetails { Id = 10, Name = "Wa A'lamu(واعلموا)", CatId = 1, SubCatId = 2 },
               new EsawabDetails { Id = 11, Name = "Yatazeroon (يعتذرون)", CatId = 1, SubCatId = 2 },
               new EsawabDetails { Id = 12, Name = "Wa Mamin Da'aba(وما من دابة)", CatId = 1, SubCatId = 2 },
               new EsawabDetails { Id = 13, Name = "Wa Ma Ubrioo (وما أبرئ)", CatId = 1, SubCatId = 2 },
               new EsawabDetails { Id = 14, Name = "Rubama (ربما)", CatId = 1, SubCatId = 2 },
               new EsawabDetails { Id = 15, Name = "Subhana (سبحان)", CatId = 1, SubCatId = 2 },
               new EsawabDetails { Id = 16, Name = "Qal Alam (قال ألم)", CatId = 1, SubCatId = 2 },
               new EsawabDetails { Id = 17, Name = "Aqtarabat (اقتربت)", CatId = 1, SubCatId = 2 },
               new EsawabDetails { Id = 18, Name = "Qadd Aflaha (قد أفلح)", CatId = 1, SubCatId = 2 },
               new EsawabDetails { Id = 19, Name = "Wa Qalallazina (وقال الذين)", CatId = 1, SubCatId = 2 },
               new EsawabDetails { Id = 20, Name = "A'man Khalaq(أمن خلق)", CatId = 1, SubCatId = 2 },
               new EsawabDetails { Id = 21, Name = "Utlu Ma Oohi (اتل ما أوحي)", CatId = 1, SubCatId = 2 },
               new EsawabDetails { Id = 22, Name = "Wa Manyaqnut (ومن يقنت)", CatId = 1, SubCatId = 2 },
               new EsawabDetails { Id = 23, Name = "Wa Mali (وما لي)", CatId = 1, SubCatId = 2 },
               new EsawabDetails { Id = 24, Name = "Faman Azlam (فمن أظلم)", CatId = 1, SubCatId = 2 },
               new EsawabDetails { Id = 25, Name = "Elahe Yuruddu (إليه يرد)", CatId = 1, SubCatId = 2 },
               new EsawabDetails { Id = 26, Name = "Ha'a Meem(حم)", CatId = 1, SubCatId = 2 },
               new EsawabDetails { Id = 27, Name = "Qala Fama Khatbukum (قال فما خطبكم)", CatId = 1, SubCatId = 2 },
               new EsawabDetails { Id = 28, Name = "Qadd Sami Allah (قد سمع الله)", CatId = 1, SubCatId = 2 },
               new EsawabDetails { Id = 29, Name = "Tabarakallazi (تبارك الذي)", CatId = 1, SubCatId = 2 },
               new EsawabDetails { Id = 30, Name = "Amma Yatasa'aloon(عما يتساءلون)", CatId = 1, SubCatId = 2 },

               new EsawabDetails { Id = 2, Name = "Wazaif" }
               );

            #endregion

        }

        public DbSet<Models.AppUsers> AppUsers { get; set; } = default!;
        public DbSet<Models.Dua> Dua { get; set; } = default!;
        public DbSet<Models.EsawabDetails> EsawabDetails { get; set; } = default!;
        public DbSet<Models.EsawabCategory> EsawabCategories { get; set; } = default!;
        public DbSet<Models.EsawabSubCategory> EsawabSubCategories { get; set; } = default!;
        public DbSet<Models.EssaleSawab> EssaleSawab { get; set; } = default!;
        public DbSet<Models.Lawahikeen> Lawahikeen { get; set; } = default!;
        public DbSet<Models.SawabRequest> SawabRequest { get; set; } = default!;
        public DbSet<Models.UserTask> UserTask { get; set; } = default!;
    }
}
