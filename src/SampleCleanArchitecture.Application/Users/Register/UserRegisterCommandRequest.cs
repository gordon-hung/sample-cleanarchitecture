using SampleCleanArchitecture.Application.Abstractions.Messaging;

namespace SampleCleanArchitecture.Application.Users.Register;

public sealed record UserRegisterCommandRequest(
	string Email,
	string FirstName,
	string LastName,
	string Password) : ICommandRequest<Guid>;
