using SampleCleanArchitecture.Application.Abstractions.Messaging;
using SampleCleanArchitecture.Core.TodoItems;

namespace SampleCleanArchitecture.Application.TodoItems.Created;

public record TodoItemCreatedCommandRequest(
	string Description,
	DateTimeOffset? DueDate,
	IEnumerable<string> Labels,
	Priority Priority) : ICommandRequest<Guid>;
