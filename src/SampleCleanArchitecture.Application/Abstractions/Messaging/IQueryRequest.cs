using SampleCleanArchitecture.SharedKernel;
using MediatR;

namespace SampleCleanArchitecture.Application.Abstractions.Messaging;

public interface IQueryRequest<TResponse> : IRequest<Result<TResponse>>;
