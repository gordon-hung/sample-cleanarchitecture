using SampleCleanArchitecture.Application.Abstractions.Messaging;

namespace SampleCleanArchitecture.Application.TodoItems.Query;

public sealed record TodoItemQueryRequest : IQueryRequest<IReadOnlyCollection<TodoItemQueryResponse>>;
