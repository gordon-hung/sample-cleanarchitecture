using FluentValidation;

namespace SampleCleanArchitecture.Application.TodoItems.Delete;

internal sealed class TodoItemDeleteCommandRequestValidator : AbstractValidator<TodoItemDeleteCommandRequest>
{
	public TodoItemDeleteCommandRequestValidator()
	{
		RuleFor(c => c.Id).NotEmpty();
	}
}
