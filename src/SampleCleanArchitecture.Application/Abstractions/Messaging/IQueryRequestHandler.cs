using SampleCleanArchitecture.SharedKernel;
using MediatR;

namespace SampleCleanArchitecture.Application.Abstractions.Messaging;

public interface IQueryRequestHandler<in TQuery, TResponse> : IRequestHandler<TQuery, Result<TResponse>>
	where TQuery : IQueryRequest<TResponse>;
