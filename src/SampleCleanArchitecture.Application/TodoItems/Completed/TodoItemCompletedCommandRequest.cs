using SampleCleanArchitecture.Application.Abstractions.Messaging;

namespace SampleCleanArchitecture.Application.TodoItems.Completed;

public record TodoItemCompletedCommandRequest(
	Guid Id) : ICommandRequest;
