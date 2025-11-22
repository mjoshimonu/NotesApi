using NotesApi.Application.DTOs;
using NotesApi.Application.Interfaces;
using NotesApi.Domain;

namespace NotesApi.Endpoints;

public static class NotesEndpoints
{
public static void MapNotesEndpoints(this WebApplication app)
{
        app.MapPost("/notes", async (CreateNoteDto dto, INoteRepository repo) =>
        {
            if (string.IsNullOrWhiteSpace(dto.Title) || dto.Title.Length > 100)
                return Results.BadRequest(new { message = "Title is required and max 100 chars." });

            var note = new Note { Title = dto.Title.Trim(), Content = dto.Content };

            var created = await repo.AddAsync(note);
            return Results.Created($"/notes/{created.Id}", created);
        });

        // Get all notes (with optional keyword search)
        app.MapGet("/notes", async (INoteRepository repo, string? keyword) =>
        {
            var notes = await repo.GetAllAsync();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                notes = notes.Where(n =>
                    n.Title.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                    (n.Content != null && n.Content.Contains(keyword, StringComparison.OrdinalIgnoreCase)));
            }

            return Results.Ok(notes);
        });

        // Get note by ID
        app.MapGet("/notes/{id}", async (int id, INoteRepository repo) =>
        {
            var note = await repo.GetByIdAsync(id);
            return note is null
                ? Results.NotFound(new { message = "Note not found." })
                : Results.Ok(note);
        });

        // Delete note
        app.MapDelete("/notes/{id}", async (int id, INoteRepository repo) =>
        {
            var deleted = await repo.DeleteAsync(id);
            return deleted
                ? Results.Ok(new { message = "Note deleted successfully." })
                : Results.NotFound(new { message = "Note not found." });
        });

        // Optional Update
        app.MapPut("/notes/{id}", async (int id, UpdateNoteDto dto, INoteRepository repo) =>
        {
            if (string.IsNullOrWhiteSpace(dto.Title) || dto.Title.Length > 100)
                return Results.BadRequest(new { message = "Invalid title." });

            var updatedNote = new Note
            {
                Id = id,
                Title = dto.Title,
                Content = dto.Content
            };

            var result = await repo.UpdateAsync(updatedNote);

            return result is null
                ? Results.NotFound(new { message = "Note not found." })
                : Results.Ok(result);
        });

    }

}