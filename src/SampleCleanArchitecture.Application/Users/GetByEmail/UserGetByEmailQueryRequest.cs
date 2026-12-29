using SampleCleanArchitecture.Application.Abstractions.Messaging;

namespace SampleCleanArchitecture.Application.Users.GetByEmail;

public record UserGetByEmailQueryRequest(
	string Email) : IQueryRequest<UserGetByEmailQueryResponse>;
