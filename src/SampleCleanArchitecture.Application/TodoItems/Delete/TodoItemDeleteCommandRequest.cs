using SampleCleanArchitecture.Application.Abstractions.Messaging;

namespace SampleCleanArchitecture.Application.TodoItems.Delete;

public record TodoItemDeleteCommandRequest(
	Guid Id) : ICommandRequest;
