using Finanzauto.Plaza.Application.Contracts.Services;
using Finanzauto.Plaza.Domain;
using Finanzauto.Plaza.Domain.Common;

using Microsoft.EntityFrameworkCore;

namespace Finanzauto.Plaza.Infrastructure.Persistence
{
    public class PlazaDbContext : DbContext
    {
        private readonly ICurrentUserService _currentUserService;

        public PlazaDbContext(DbContextOptions<PlazaDbContext> options, ICurrentUserService currentUserService) : base(options)
        {
            _currentUserService = currentUserService;
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasDefaultSchema("P");

            modelBuilder.Entity<Vehicle>().HasKey(v => new { v.VehicleId });
            modelBuilder.Entity<Vehicle>().Ignore(v => v.Id);

            modelBuilder.Entity<ColserautoVehicle>()
                .HasKey(ap => new { ap.ColserautoId, ap.VehicleId });

            modelBuilder.Entity<ColserautoVehicle>()
                .HasOne(ap => ap.Colserauto)
                .WithMany(p => p.ColserautoVehicles)
                .HasForeignKey(ap => ap.ColserautoId);

            modelBuilder.Entity<ColserautoVehicle>()
               .HasOne(ap => ap.Vehicle)
               .WithMany(p => p.ColserautoVehicles)
               .HasForeignKey(ap => ap.VehicleId);

            modelBuilder.Entity<ColserautoVehicle>()
                .Ignore(ap => ap.Id);

            modelBuilder.Entity<Alert>()
              .HasKey(ap => new { ap.UserSenderId, ap.RequestId });

            modelBuilder.Entity<Alert>()
               .HasOne(ap => ap.Request)
               .WithMany(p => p.Alerts)
               .HasForeignKey(ap => ap.RequestId);

            modelBuilder.Entity<Alert>()
                .Ignore(ap => ap.Id);

            modelBuilder.Entity<SurveyClient>().HasKey(v => new { v.SurveyClientId });
            modelBuilder.Entity<SurveyClient>().Ignore(v => v.Id);

            modelBuilder.Entity<SurveyClient>()
                .HasOne(sc => sc.Survey)
                .WithMany()
                .HasForeignKey(sc => sc.SurveyId);

            modelBuilder.Entity<HistoryLog>(b =>
            {
                b.ToTable("HistoryLogs");
            });

            modelBuilder.Entity<VehicleDocument>(b =>
            {
                b.ToTable("VehicleDocuments");
                b.HasOne(d => d.Vehicle)
                    .WithMany()
                    .HasForeignKey(d => d.VehicleId);
            });

            modelBuilder.Entity<SystemLog>(b =>
            {
                b.ToTable("Logs");
                b.HasKey(x => x.Id);
                b.Property(x => x.Id).ValueGeneratedOnAdd();
                b.Property(x => x.Message).HasColumnType("nvarchar(max)");
                b.Property(x => x.Level).HasColumnType("nvarchar(max)");
                b.Property(x => x.Exception).HasColumnType("nvarchar(max)");
                b.Property(x => x.LogEvent).HasColumnType("nvarchar(max)");
                b.Property(x => x.UserName).HasMaxLength(200);
                b.Property(x => x.RequestMethod).HasMaxLength(50);
                b.Property(x => x.RequestUrl).HasMaxLength(1000);
                b.Property(x => x.RequestPath).HasMaxLength(800);
                b.Property(x => x.ClientIp).HasMaxLength(45);
                b.HasIndex(x => x.TimeStamp);
                b.HasIndex(x => x.ClientIp);
                b.HasIndex(x => x.UserId);
                b.HasIndex(x => x.UserName);
                b.HasIndex(x => x.StatusCode);
            });
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var currentUserId = _currentUserService.GetCurrentUserId();

            foreach (var entry in ChangeTracker.Entries<BaseDomainModel>())
            {
                switch (entry.State)
                {
                    case EntityState.Added:
                        entry.Entity.CreatedBy = currentUserId?.ToString() ?? "system";
                        entry.Entity.CreatedDate = DateTime.Now;
                        break;
                    case EntityState.Modified:
                        entry.Entity.LastModifiedBy = currentUserId?.ToString() ?? "system";
                        entry.Entity.LastModifiedDate = DateTime.Now;
                        break;
                }
            }

            return base.SaveChangesAsync(cancellationToken);
        }
        public DbSet<City> Cities { get; set; }
        public DbSet<Condition> Conditions { get; set; }
        public DbSet<Domain.Configuration> Configurations { get; set; }
        public DbSet<Feature> Features { get; set; }
        public DbSet<Image> Images { get; set; }
        public DbSet<Office> Offices { get; set; }
        public DbSet<Origin> Origins { get; set; }
        public DbSet<Service> Services { get; set; }
        public DbSet<StatusVehicle> StatusVehicles { get; set; }
        public DbSet<Term> Terms { get; set; }
        public DbSet<TypeBodywork> TypeBodyworks { get; set; }
        public DbSet<TypeFuel> TypeFuels { get; set; }
        public DbSet<TypeTransmission> TypeTransmissions { get; set; }
        public DbSet<Vehicle> Vehicles { get; set; }
        public DbSet<TypeTraction> TypeTractions { get; set; }
        public DbSet<Colserauto> Colserautos { get; set; }
        public DbSet<ColserautoVehicle> ColserautoVehicles { get; set; }
        public DbSet<DetailRequest> DetailRequests { get; set; }
        public DbSet<Observation> Observations { get; set; }
        public DbSet<Request> Request { get; set; }
        public DbSet<TypeRequest> TypeRequests { get; set; }
        public DbSet<TypeVisit> TypeVisits { get; set; }
        public DbSet<UserTypeRequest> UsersTypeRequest { get; set; }
        public DbSet<TypeEstimate> TypeEstimates { get; set; }
        public DbSet<Alert> Alerts { get; set; }
        public DbSet<Rate> Rates { get; set; }
        public DbSet<Tax> Taxes { get; set; }
        public DbSet<DetailRequestTax> DetailRequestTaxes { get; set; }
        public DbSet<PercentInsuranceVehicle> PercentInsuranceVehicles { get; set; }
        public DbSet<Campaign> Campaigns { get; set; }
        public DbSet<CampaignResponse> CampaignResponses { get; set; }
        public DbSet<Survey> Surveys { get; set; }
        public DbSet<SurveyClient> SurveyClients { get; set; }
        public DbSet<HistoryLog> HistoryLogs { get; set; }
        public DbSet<VehicleDocument> VehicleDocuments { get; set; }
        public DbSet<SystemLog> SystemLogs { get; set; }
    }
}
