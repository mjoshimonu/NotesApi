using NotesApi.Domain;
using Microsoft.EntityFrameworkCore;

namespace NotesApi.Infrastructure.Data;

public class NotesDbContext : DbContext
{
    public NotesDbContext(DbContextOptions<NotesDbContext> options) : base(options) { }

    public DbSet<Note> Notes => Set<Note>();
}
