using SampleCleanArchitecture.Application.Abstractions.Messaging;

namespace SampleCleanArchitecture.Application.Users.GetById;

public record UserGetByIdQueryRequest(
	Guid Id) : IQueryRequest<UserGetByIdQueryResponse>;
