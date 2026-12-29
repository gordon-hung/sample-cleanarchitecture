using SampleCleanArchitecture.Core.TodoItems;

namespace SampleCleanArchitecture.WebApi.Controllers.TodoItems.ViewModels;

public record TodoItemCreatedViewModel(
	string Description,
	DateTimeOffset? DueDate,
	IEnumerable<string> Labels,
	Priority Priority);
