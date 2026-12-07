using Microsoft.AspNetCore.Mvc.ModelBinding;
using Northgate.Domain.Policies;

namespace Northgate.Api.Modules.Policies.Search;

public sealed class PolicyStatusQueryBinder : IModelBinder
{
    public Task BindModelAsync(ModelBindingContext context)
    {
        var value = context.ValueProvider.GetValue(context.ModelName);
        if (value == ValueProviderResult.None) return Task.CompletedTask;
        context.ModelState.SetModelValue(context.ModelName, value);
        if (value.Values.Count == 1 && value.FirstValue is "active" or "cancelled" or "expired")
            context.Result = ModelBindingResult.Success(Enum.Parse<PolicyStatus>(value.FirstValue, ignoreCase: true));
        else
            context.ModelState.TryAddModelError(context.ModelName, "Choose active, cancelled, or expired.");
        return Task.CompletedTask;
    }
}
