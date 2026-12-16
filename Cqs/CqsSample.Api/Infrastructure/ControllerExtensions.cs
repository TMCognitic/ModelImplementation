using Microsoft.AspNetCore.Mvc;
using Tools.Patterns.Results;

namespace CqsSample.Api.Infrastructure
{
    internal static class ControllerExtensions
    {
        extension(ControllerBase controller)
        {
            internal IActionResult FromResult(Result result)
            {
                return result.IsSuccess ? controller.NoContent() : controller.BadRequest(result.Error);
            }

            internal IActionResult FromResult<T>(Result<T> result)
            {
                return result.IsSuccess ? controller.Ok(result.Value) : controller.BadRequest(result.Error);
            }
        }
    }
}
