using SampleCleanArchitecture.SharedKernel;

namespace SampleCleanArchitecture.Infrastructure;

internal class SequentialGuidGenerator : ISequentialGuidGenerator
{
	public Guid NewId() => SequentialGuid.GuidV7.NewGuid();
}
