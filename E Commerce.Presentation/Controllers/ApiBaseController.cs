using System;
using System.Collections.Generic;
using E_Commerce.Shared.CommenResult;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace E_Commerce.Presentation.Controllers
{
    [ApiController]
    [Route("api/[Controller]")]
    public class ApiBaseController : ControllerBase
    {
       
        protected IActionResult HandleResult(Result result)
        {
            if (result.IsSuccess)
                return NoContent();

            return HandleProblem(result.Errors);
        }

       
        protected ActionResult<TValue> HandleResult<TValue>(Result<TValue> result)
        {
            if (result.IsSuccess)
                return Ok(result.Value);

            return HandleProblem(result.Errors);
        }

      
        private ActionResult HandleProblem(IReadOnlyList<Error> errors)
        {
            if (errors == null || errors.Count == 0)
                return Problem(statusCode: StatusCodes.Status500InternalServerError, title: "Unknown error");

            if (errors.All(e => e.Type == ErrorType.Validation))
                return HandleErrorValidationProblem(errors);

            if (errors.Count == 1)
                return HandleSingleErrorProblem(errors[0]);

          
            return HandleSingleErrorProblem(errors[0]);
        }

        // Handle single error
        private ActionResult HandleSingleErrorProblem(Error error)
        {
            return Problem(
                title: error.Code,
                detail: error.Description,
                type: error.Type.ToString(),
                statusCode: MapErrorTypeToStatusCode(error.Type)
            );
        }

        // Map Errors to HTTP Status Codes
        private static int MapErrorTypeToStatusCode(ErrorType errorType) => errorType switch
        {
            ErrorType.NotFound => StatusCodes.Status404NotFound,
            ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
            ErrorType.Forbidden => StatusCodes.Status403Forbidden,
            ErrorType.Validation => StatusCodes.Status400BadRequest,
            ErrorType.InvalidCredentials => StatusCodes.Status401Unauthorized,
            ErrorType.Failure => StatusCodes.Status500InternalServerError,
            _ => StatusCodes.Status500InternalServerError
        };

        // Handle Validation Errors (ModelState)
        private ActionResult HandleErrorValidationProblem(IReadOnlyList<Error> errors)
        {
            var modelState = new ModelStateDictionary();

            foreach (var error in errors)
            {
                modelState.AddModelError(error.Code, error.Description);
            }

            return ValidationProblem(modelState);
        }
    }
}
