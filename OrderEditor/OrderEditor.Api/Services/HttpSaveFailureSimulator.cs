using OrderEditor.Core.Interfaces.Services;

namespace OrderEditor.Api.Services;

public class HttpSaveFailureSimulator : ISaveFailureSimulator
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public HttpSaveFailureSimulator(
        IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public bool ShouldFail()
    {
        var headerValue = _httpContextAccessor.HttpContext?
            .Request.Headers["X-Simulate-Failure"].FirstOrDefault();

        return bool.TryParse(headerValue, out var shouldFail)
            && shouldFail;
    }
}