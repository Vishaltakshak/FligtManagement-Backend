using FinalProjectFlightManagement.Shared.Helper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace FinalProjectFlightManagement.Shared.Filters{
    public class ValidateModelFilter : IActionFilter{
        public void OnActionExecuting(ActionExecutingContext context){
            if(!context.ModelState.IsValid){
                var errors = context.ModelState
                            .Where(x => x.Value?.Errors.Count>0)
                            .SelectMany( x => x.Value!.Errors)
                            .Select(e => e.ErrorMessage)
                            .ToList();
                var response = ApiResponse<object>.Fail("Validation failed", errors);
                context.Result = new BadRequestObjectResult(response);
            }
        }
          public void OnActionExecuted(ActionExecutedContext context) { }
    }
}