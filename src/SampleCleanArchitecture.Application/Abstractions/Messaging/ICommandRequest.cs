using SampleCleanArchitecture.SharedKernel;
using MediatR;

namespace SampleCleanArchitecture.Application.Abstractions.Messaging;

public interface ICommandRequest : IRequest<Result>, IBaseCommandRequest;

public interface ICommandRequest<TResponse> : IRequest<Result<TResponse>>, IBaseCommandRequest;

public interface IBaseCommandRequest;
