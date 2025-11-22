

using NotesApi.Application.Interfaces;
using NotesApi.Infrastructure.Data;
using NotesApi.Infrastructure.Repositories;
using NotesApi.Endpoints;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// EF + SQLite
builder.Services.AddDbContext<NotesDbContext>(options =>
    options.UseInMemoryDatabase("NotesDb"));

// DI
builder.Services.AddScoped<INoteRepository, NoteRepository>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();
app.MapNotesEndpoints();

app.Run();