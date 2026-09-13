using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using OkrDotnetApp.Contracts;
using OkrDotnetApp.Data;
using OkrDotnetApp.Entities;

namespace OkrDotnetApp.Endpoints;

public static class ObjectiveEndpoints
{
    public static IEndpointRouteBuilder MapObjectiveEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/objectives").WithTags("Objectives");

        group.MapGet("/", GetAll).WithName("GetObjectives");
        group.MapGet("/{id:guid}", GetById).WithName("GetObjectiveById");
        group.MapPost("/", Create).WithName("CreateObjective");
        group.MapDelete("/{id:guid}", Delete).WithName("DeleteObjective");

        return app;
    }

    private static async Task<Ok<List<ObjectiveResponse>>> GetAll(AppDbContext db, CancellationToken ct)
    {
        var objectives = await db.Objectives
            .AsNoTracking()
            .OrderByDescending(o => o.CreatedAt)
            .Select(o => new ObjectiveResponse(o.Id, o.Title, o.Description, o.CreatedAt))
            .ToListAsync(ct);

        return TypedResults.Ok(objectives);
    }

    private static async Task<Results<Ok<ObjectiveResponse>, NotFound>> GetById(Guid id, AppDbContext db, CancellationToken ct)
    {
        var objective = await db.Objectives
            .AsNoTracking()
            .Where(o => o.Id == id)
            .Select(o => new ObjectiveResponse(o.Id, o.Title, o.Description, o.CreatedAt))
            .FirstOrDefaultAsync(ct);

        return objective is null ? TypedResults.NotFound() : TypedResults.Ok(objective);
    }

    private static async Task<CreatedAtRoute<ObjectiveResponse>> Create(CreateObjectiveRequest request, AppDbContext db, CancellationToken ct)
    {
        var objective = new Objective
        {
            Id = Guid.CreateVersion7(),
            Title = request.Title.Trim(),
            Description = request.Description?.Trim(),
            CreatedAt = DateTime.UtcNow
        };

        db.Objectives.Add(objective);
        await db.SaveChangesAsync(ct);

        var response = new ObjectiveResponse(objective.Id, objective.Title, objective.Description, objective.CreatedAt);
        return TypedResults.CreatedAtRoute(response, "GetObjectiveById", new { id = objective.Id });
    }

    private static async Task<Results<NoContent, NotFound>> Delete(Guid id, AppDbContext db, CancellationToken ct)
    {
        var deleted = await db.Objectives.Where(o => o.Id == id).ExecuteDeleteAsync(ct);
        return deleted == 0 ? TypedResults.NotFound() : TypedResults.NoContent();
    }
}
