using SampleCleanArchitecture.Application.Abstractions.Messaging;

namespace SampleCleanArchitecture.Application.Users.Login;

public sealed record UserLoginCommandRequest(string Email, string Password) : ICommandRequest<string>;
