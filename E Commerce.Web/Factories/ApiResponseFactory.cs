using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.Web.Factories
{
    public static class ApiResponseFactory
    {
        public static IActionResult GenerateApiVialidationResponse(ActionContext actionContext)
        {
            var errors = actionContext.ModelState.Where(
                               x => x.Value.Errors.Count > 0).ToDictionary(X => X.Key,
                               X => X.Value.Errors.Select
                               (X => X.ErrorMessage).ToArray());

            var Problem = new ProblemDetails()
            {
                Title = "One or more validation errors occurred.",
                Status = StatusCodes.Status400BadRequest,
                Detail = "Check the 'errors' field for more details.",
                Extensions =
                        {
                            { "Errors" , errors}
                        }
            };
            return new BadRequestObjectResult(Problem)
            {
                ContentTypes = { "application/json" }
            };
        }
    }
}
