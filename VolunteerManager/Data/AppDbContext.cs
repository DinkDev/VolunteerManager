using Microsoft.EntityFrameworkCore;
using VolunteerManager.Models;

namespace VolunteerManager.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Person> Persons => Set<Person>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Friendship> Friendships => Set<Friendship>();
    public DbSet<EventSeries> EventSeries => Set<EventSeries>();
    public DbSet<Event> Events => Set<Event>();
    public DbSet<EventAssignment> EventAssignments => Set<EventAssignment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Person - email is optional (a managed Person may have none) but unique when present.
        modelBuilder.Entity<Person>()
            .HasIndex(p => p.Email)
            .IsUnique();

        // Full-text-friendly: store Notes as TEXT (default in SQLite)
        modelBuilder.Entity<Person>()
            .Property(p => p.Notes)
            .HasColumnType("TEXT");

        // Person <-> User form a cycle (Person.ManagedByUserId/LinkedUserId -> User,
        // User.PersonId -> Person). None of these may cascade-delete, both to avoid
        // SQLite's "multiple cascade paths" restriction and because deleting a User
        // or Person here should always be an explicit, considered action.
        modelBuilder.Entity<Person>()
            .HasOne(p => p.ManagedByUser)
            .WithMany(u => u.ManagedPersons)
            .HasForeignKey(p => p.ManagedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Person>()
            .HasOne(p => p.LinkedUser)
            .WithMany()
            .HasForeignKey(p => p.LinkedUserId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<User>()
            .HasIndex(u => u.Email)
            .IsUnique();

        modelBuilder.Entity<User>()
            .HasOne(u => u.Person)
            .WithMany()
            .HasForeignKey(u => u.PersonId)
            .OnDelete(DeleteBehavior.Restrict);

        // Friendship: one-way grant from OwnerUser to FriendPerson, at most one row per pair.
        modelBuilder.Entity<Friendship>()
            .HasIndex(f => new { f.OwnerUserId, f.FriendPersonId })
            .IsUnique();

        modelBuilder.Entity<Friendship>()
            .HasOne(f => f.OwnerUser)
            .WithMany(u => u.Friendships)
            .HasForeignKey(f => f.OwnerUserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Friendship>()
            .HasOne(f => f.FriendPerson)
            .WithMany(p => p.FriendOf)
            .HasForeignKey(f => f.FriendPersonId)
            .OnDelete(DeleteBehavior.Restrict);

        // EventAssignment unique constraint: one person per event
        modelBuilder.Entity<EventAssignment>()
            .HasIndex(a => new { a.EventId, a.PersonId })
            .IsUnique();

        modelBuilder.Entity<EventAssignment>()
            .HasOne(a => a.Event)
            .WithMany(e => e.Assignments)
            .HasForeignKey(a => a.EventId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<EventAssignment>()
            .HasOne(a => a.Person)
            .WithMany(p => p.Assignments)
            .HasForeignKey(a => a.PersonId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Event>()
            .HasOne(e => e.EventSeries)
            .WithMany(s => s.Events)
            .HasForeignKey(e => e.EventSeriesId)
            .OnDelete(DeleteBehavior.SetNull);

        // Seed data
        modelBuilder.Entity<EventSeries>().HasData(
            new EventSeries
            {
                Id = 1,
                Name = "Community Outreach 2025",
                Description = "Monthly community service events throughout the year",
                Location = "Downtown Community Center",
                Organizer = "Jane Smith",
                IsActive = true,
                CreatedAt = new DateTime(2025, 1, 1)
            }
        );

        modelBuilder.Entity<Event>().HasData(
            new Event
            {
                Id = 1,
                EventSeriesId = 1,
                EventNumber = "001",
                Name = "Food Bank Drive",
                Day = "Monday",
                EventDate = new DateTime(2025, 3, 15),
                StartTime = new TimeSpan(9, 0, 0),
                EndTime = new TimeSpan(13, 0, 0),
                Location = "Main St Food Bank",
                VolunteersNeeded = 10,
                CreatedAt = new DateTime(2025, 1, 1)
            },
            new Event
            {
                Id = 2,
                EventSeriesId = 1,
                EventNumber = "002",
                Name = "Park Cleanup",
                Day = "Sunday",
                EventDate = new DateTime(2025, 4, 20),
                StartTime = new TimeSpan(8, 0, 0),
                EndTime = new TimeSpan(12, 0, 0),
                Location = "Riverside Park",
                VolunteersNeeded = 15,
                CreatedAt = new DateTime(2025, 1, 1)
            },
            new Event
            {
                Id = 3,
                EventSeriesId = null,
                EventNumber = null,
                Name = "Annual Gala Setup",
                Day = "Friday",
                EventDate = new DateTime(2025, 6, 5),
                StartTime = new TimeSpan(14, 0, 0),
                EndTime = new TimeSpan(20, 0, 0),
                Location = "Grand Ballroom",
                VolunteersNeeded = 8,
                CreatedAt = new DateTime(2025, 1, 1)
            }
        );

        // Two self-managed Persons (each linked to their own User), plus one
        // managed Person with no login of her own, to demonstrate the model.
        // ManagedByUserId/LinkedUserId are left null here — Person and User seed
        // rows would otherwise form an insert cycle (Person needs User's id,
        // User needs Person's id) that EF's migration generator can't order.
        // The migration for this seed patches those two columns in with a
        // follow-up UPDATE, mirroring the two-step bootstrap real signups need.
        modelBuilder.Entity<Person>().HasData(
            new Person
            {
                Id = 1,
                FirstName = "Alex",
                LastName = "Johnson",
                Email = "alex.johnson@example.com",
                CellPhone = "555-0101",
                Notes = "Very reliable, prefers morning shifts",
                CreatedAt = new DateTime(2025, 1, 1),
                UpdatedAt = new DateTime(2025, 1, 1)
            },
            new Person
            {
                Id = 2,
                FirstName = "Maria",
                LastName = "Garcia",
                Email = "maria.garcia@example.com",
                CellPhone = "555-0102",
                Notes = "Bilingual (Spanish/English), great with kids",
                CreatedAt = new DateTime(2025, 1, 1),
                UpdatedAt = new DateTime(2025, 1, 1)
            },
            new Person
            {
                Id = 3,
                FirstName = "Jamie",
                LastName = "Johnson",
                Email = null,
                CellPhone = null,
                Notes = "Alex's kid — no login of their own yet",
                CreatedAt = new DateTime(2025, 1, 1),
                UpdatedAt = new DateTime(2025, 1, 1)
            }
        );

        modelBuilder.Entity<User>().HasData(
            new User
            {
                Id = 1,
                Email = "alex.johnson@example.com",
                PersonId = 1,
                CreatedAt = new DateTime(2025, 1, 1)
            },
            new User
            {
                Id = 2,
                Email = "maria.garcia@example.com",
                PersonId = 2,
                CreatedAt = new DateTime(2025, 1, 1)
            }
        );

        // Alex trusts Maria to change Alex's own volunteer assignments.
        // NotifiedAt is left null so the "you've been granted trust" login
        // notice is still pending for Maria.
        modelBuilder.Entity<Friendship>().HasData(
            new Friendship
            {
                Id = 1,
                OwnerUserId = 1,
                FriendPersonId = 2,
                IsTrusted = true,
                CreatedAt = new DateTime(2025, 1, 1),
                TrustGrantedAt = new DateTime(2025, 1, 1),
                NotifiedAt = null
            }
        );
    }
}
