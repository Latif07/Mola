using Microsoft.AspNetCore.Mvc;

namespace Mola.Api.Validation;

// Field rules carry their own Turkish messages. This words the parts written by the framework
// (the summary and unreadable or missing bodies); status, keys and response shape are unchanged.
public static class TurkishValidationResponse
{
    private const string Title = "Gönderilen bilgiler geçersiz.";
    private const string Unreadable = "Gönderilen veri okunamadı.";

    public static void Apply(ApiBehaviorOptions options)
    {
        var createDefault = options.InvalidModelStateResponseFactory;
        options.InvalidModelStateResponseFactory = context =>
        {
            var result = createDefault(context);
            if (result is ObjectResult { Value: ValidationProblemDetails problem })
            {
                problem.Title = Title;
                // Body errors are keyed "" (empty), "$..." (bad JSON) or by the action parameter name.
                var parameters = context.ActionDescriptor.Parameters.Select(p => p.Name).ToHashSet();
                foreach (var key in problem.Errors.Keys.ToList())
                    if (key.Length == 0 || key.StartsWith('$') || parameters.Contains(key))
                        problem.Errors[key] = [Unreadable];
            }
            return result;
        };
    }
}
