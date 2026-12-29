using SampleCleanArchitecture.Core.Users;

namespace SampleCleanArchitecture.Application.Abstractions.Authentication;

public interface ITokenProvider
{
	string Create(UserInfo user);
}
