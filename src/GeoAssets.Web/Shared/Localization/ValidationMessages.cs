using Microsoft.AspNetCore.Mvc.ModelBinding.Metadata;
using Microsoft.Extensions.Localization;

namespace GeoAssets.Web.Shared.Localization;

/// <summary>
/// Replaces ASP.NET Core's built-in English model-binding messages with resource texts (BR-22, AX-6).
/// The localizer is asked on every message, so the text follows the request's language.
/// </summary>
public static class ValidationMessages
{
    public static void Localize(DefaultModelBindingMessageProvider provider, IStringLocalizer t)
    {
        provider.SetMissingBindRequiredValueAccessor(name => t["Validation.MissingValueFor", name]);
        provider.SetMissingKeyOrValueAccessor(() => t["Validation.ValueRequired"]);
        provider.SetMissingRequestBodyRequiredValueAccessor(() => t["Validation.ValueRequired"]);
        provider.SetValueMustNotBeNullAccessor(value => t["Validation.ValueInvalid", value]);
        provider.SetAttemptedValueIsInvalidAccessor((value, name) => t["Validation.ValueInvalidFor", value, name]);
        provider.SetNonPropertyAttemptedValueIsInvalidAccessor(value => t["Validation.ValueInvalid", value]);
        provider.SetUnknownValueIsInvalidAccessor(name => t["Validation.SuppliedValueInvalidFor", name]);
        provider.SetNonPropertyUnknownValueIsInvalidAccessor(() => t["Validation.SuppliedValueInvalid"]);
        provider.SetValueIsInvalidAccessor(value => t["Validation.ValueInvalid", value]);
        provider.SetValueMustBeANumberAccessor(name => t["Validation.MustBeNumber", name]);
        provider.SetNonPropertyValueMustBeANumberAccessor(() => t["Validation.MustBeNumberNoName"]);
    }
}
