using NotesApi.Application.Interfaces;
using NotesApi.Domain;
using NotesApi.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace NotesApi.Infrastructure.Repositories;

public class NoteRepository : INoteRepository
{
    private readonly NotesDbContext _context;

    public NoteRepository(NotesDbContext context)
    {
        _context = context;
    }

    public async Task<Note> AddAsync(Note note)
    {
        _context.Add(note);
        await _context.SaveChangesAsync();
        return note;
    }

    public async Task<IEnumerable<Note>> GetAllAsync()
        => await _context.Notes.ToListAsync();

    public async Task<Note?> GetByIdAsync(int id)
        => await _context.Notes.FindAsync(id);

    public async Task<bool> DeleteAsync(int id)
    {
        var note = await _context.Notes.FindAsync(id);
        if (note == null) return false;

        _context.Remove(note);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<Note?> UpdateAsync(Note updated)
    {
        var note = await _context.Notes.FindAsync(updated.Id);
        if (note == null) return null;

        note.Title = updated.Title;
        note.Content = updated.Content;

        await _context.SaveChangesAsync();
        return note;
    }
}
