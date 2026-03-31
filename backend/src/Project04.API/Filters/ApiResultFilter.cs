using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Project04.API.Filters;

public class ApiResultFilter : IAsyncResultFilter
{
    public async Task OnResultExecutionAsync(ResultExecutingContext context, ResultExecutionDelegate next)
    {
        if (context.Result is ObjectResult objectResult && objectResult.Value != null)
        {
            var valueType = objectResult.Value.GetType();
            if (valueType.IsGenericType && valueType.GetGenericTypeDefinition().Name.StartsWith("Result"))
            {
                var isSuccess = (bool)valueType.GetProperty("IsSuccess")!.GetValue(objectResult.Value)!;
                var statusCode = (int)valueType.GetProperty("StatusCode")!.GetValue(objectResult.Value)!;
                objectResult.StatusCode = statusCode;
            }
        }

        await next();
    }
}
