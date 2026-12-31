using System.Text.Json.Serialization;
using SampleCleanArchitecture.Core.TodoItems;

namespace SampleCleanArchitecture.WebApi.Controllers.TodoItems.ViewModels;

public record TodoItemCreatedViewModel(
	string Description,
	DateTimeOffset? DueDate,
	IEnumerable<string> Labels,
	[property: JsonRequired] Priority Priority);
