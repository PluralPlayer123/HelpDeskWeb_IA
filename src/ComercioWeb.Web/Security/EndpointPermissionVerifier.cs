using System.Reflection;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Infrastructure;

namespace ComercioWeb.Web.Security;

public sealed class EndpointPermissionVerifier(IActionDescriptorCollectionProvider actionDescriptorProvider)
{
    public IReadOnlyCollection<string> GetInvalidEndpoints()
    {
        return actionDescriptorProvider.ActionDescriptors.Items
            .OfType<ControllerActionDescriptor>()
            .Where(action => !HasExplicitAccessMetadata(action))
            .Select(GetActionName)
            .ToArray();
    }

    public void EnsureValid()
    {
        IReadOnlyCollection<string> invalidEndpoints = GetInvalidEndpoints();
        if (invalidEndpoints.Count > 0)
        {
            throw new InvalidOperationException(
                $"Endpoints sin metadata de autorización explícita: {string.Join(", ", invalidEndpoints)}");
        }
    }

    private static bool HasExplicitAccessMetadata(ControllerActionDescriptor action)
    {
        return action.EndpointMetadata.OfType<IAuthorizeData>().Any()
            || action.EndpointMetadata.OfType<IAllowAnonymous>().Any()
            || HasInheritedAccessMetadata(action);
    }

    private static bool HasInheritedAccessMetadata(ControllerActionDescriptor action)
    {
        return action.MethodInfo.GetCustomAttributes(inherit: true).OfType<IAuthorizeData>().Any()
            || action.MethodInfo.GetCustomAttributes(inherit: true).OfType<IAllowAnonymous>().Any()
            || action.ControllerTypeInfo.GetCustomAttributes(inherit: true).OfType<IAuthorizeData>().Any()
            || action.ControllerTypeInfo.GetCustomAttributes(inherit: true).OfType<IAllowAnonymous>().Any();
    }

    private static string GetActionName(ControllerActionDescriptor action)
    {
        return $"{action.ControllerName}.{action.ActionName}";
    }
}
