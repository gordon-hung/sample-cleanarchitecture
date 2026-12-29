using SampleCleanArchitecture.Application.Abstractions.Messaging;

namespace SampleCleanArchitecture.Application.TodoItems.Get;

public record TodoItemGetQueryRequest(
	Guid Id) : IQueryRequest<TodoItemGetResponse>;
