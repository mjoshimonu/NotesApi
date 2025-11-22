using NotesApi.Domain;

namespace NotesApi.Application.Interfaces;

public interface INoteRepository
{
    Task<Note> AddAsync(Note note);
    Task<IEnumerable<Note>> GetAllAsync();
    Task<Note?> GetByIdAsync(int id);
    Task<bool> DeleteAsync(int id);
    Task<Note?> UpdateAsync(Note note);
}