using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using SampleCleanArchitecture.WebApi.Filters;

namespace SampleCleanArchitecture.WebApiTests.Filters;

public class FormatResponseExceptionFilterAttributeTests
{
	[Theory]
	[InlineData("Development", false, 500, true)]
	[InlineData("Development", true, 501, true)]
	[InlineData("Production", false, 500, false)]
	[InlineData("Production", true, 501, false)]
	public void Response_Never_Contains_The_Stack_Trace(string environment, bool notImplemented, int statusCode, bool showsMessage)
	{
		var env = Substitute.For<IWebHostEnvironment>();
		env.EnvironmentName.Returns(environment);
		var context = new ExceptionContext(new ActionContext(new DefaultHttpContext(), new RouteData(), new ActionDescriptor()), [])
		{
			Exception = Throw(notImplemented ? new NotImplementedException("boom") : new InvalidOperationException("boom"))
		};

		new FormatResponseExceptionFilterAttribute(NullLogger<FormatResponseExceptionFilterAttribute>.Instance, env).OnException(context);

		var result = Assert.IsType<JsonResult>(context.Result);
		var body = JsonSerializer.Serialize(result.Value);
		Assert.Equal(statusCode, result.StatusCode);
		Assert.DoesNotContain(nameof(Throw), body);
		Assert.Equal(showsMessage, body.Contains("boom"));
	}

	private static Exception Throw(Exception exception)
	{
		try
		{
			throw exception;
		}
		catch (Exception ex)
		{
			return ex;
		}
	}
}
