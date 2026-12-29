using SampleCleanArchitecture.Core.TodoItems;

namespace SampleCleanArchitecture.Core.TodoItems;

public record TodoItemCreated(
	Guid Id,
	Guid UserId,
	string Description,
	DateTimeOffset? DueDate,
	IEnumerable<string> Labels,
	Priority Priority);
