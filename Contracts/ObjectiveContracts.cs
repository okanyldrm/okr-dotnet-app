using System.ComponentModel.DataAnnotations;

namespace OkrDotnetApp.Contracts;

public record CreateObjectiveRequest(
    [property: Required, StringLength(200, MinimumLength = 1)] string Title,
    [property: StringLength(1000)] string? Description);

public record ObjectiveResponse(Guid Id, string Title, string? Description, DateTime CreatedAt);
