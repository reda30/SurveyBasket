using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using SurveyBasket.Api.Extensions;
using System.Reflection;
using System.Security.Claims;

namespace SurveyBasket.Api.Presistence
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext>options, IHttpContextAccessor httpContextAccessor)
        :IdentityDbContext<ApplicationUser>(options)
    {
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        public DbSet<Poll> Polls { get; set; }
        public DbSet<Question> Questions{ get; set; }
        public DbSet<Answer> Answers { get; set; }
        public DbSet<Vote> Votes { get; set; }
        public DbSet<VoteAnswer> VoteAnswers { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // scan all project(Assembly) and register  any class that implement IEntityTypeConfiguration
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

            var CascadeFKs = modelBuilder.Model
                .GetEntityTypes()
                .SelectMany(t => t.GetForeignKeys())
                .Where(fk => fk.DeleteBehavior == DeleteBehavior.Cascade && !fk.IsOwnership);

            foreach (var fk in CascadeFKs)
            {
                fk.DeleteBehavior = DeleteBehavior.Restrict;
            }

            base.OnModelCreating(modelBuilder);
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var entities = ChangeTracker.Entries<AuditableEntity>();
            foreach (var entryentity in entities)
            {
                var currentUserId = _httpContextAccessor.HttpContext?.User.GetUserId();

                if (entryentity.State == EntityState.Added)
                {
                    entryentity.Property(x => x.CreatedById).CurrentValue = currentUserId!;
 
                }
                else if (entryentity.State == EntityState.Modified)
                {
                    entryentity.Property(x => x.UpdatedById).CurrentValue = currentUserId;
                    entryentity.Property(x => x.UpdatedOn).CurrentValue = DateTime.UtcNow;

                      
                }

            }
            return base.SaveChangesAsync(cancellationToken);

        }
    }
}
