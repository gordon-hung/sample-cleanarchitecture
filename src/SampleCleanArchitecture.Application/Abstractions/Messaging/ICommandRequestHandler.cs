using SampleCleanArchitecture.SharedKernel;
using MediatR;

namespace SampleCleanArchitecture.Application.Abstractions.Messaging;

public interface ICommandRequestHandler<in TCommand>
	: IRequestHandler<TCommand, Result>
	where TCommand : ICommandRequest;

public interface ICommandRequestHandler<in TCommand, TResponse>
	: IRequestHandler<TCommand, Result<TResponse>>
	where TCommand : ICommandRequest<TResponse>;
