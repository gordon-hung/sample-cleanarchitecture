namespace SampleCleanArchitecture.Core.TodoItems;

public record TodoItemCompleted(
	Guid Id,
	Guid UserId);
