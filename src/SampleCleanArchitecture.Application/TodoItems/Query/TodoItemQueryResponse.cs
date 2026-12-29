using SampleCleanArchitecture.Core.TodoItems;

namespace SampleCleanArchitecture.Application.TodoItems.Query;

public record TodoItemQueryResponse(
	Guid Id,
	Guid UserId,
	string Description,
	DateTimeOffset? DueDate,
	IReadOnlyCollection<string> Labels,
	sbyte IsCompleted,
	DateTimeOffset CreatedAt,
	DateTimeOffset? CompletedAt,
	Priority Priority);
