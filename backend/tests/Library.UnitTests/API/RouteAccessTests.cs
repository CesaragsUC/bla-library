using System.Reflection;
using Library.API.Controllers;
using Library.Domain.Users;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Routing;

namespace Library.UnitTests.API;

public class RouteAccessTests
{
    // Who can call each route. A new route fails this test until someone decides its access here.
    private static readonly string[] ExpectedAccess =
    [
        "AuthController.Login: public",
        "AuthController.Me: signed in",
        "AuthController.Register: public",
        "BooksController.Create: librarian",
        "BooksController.Delete: librarian",
        "BooksController.GetById: signed in",
        "BooksController.GetPage: signed in",
        "BooksController.Update: librarian",
    ];

    [Fact]
    public void EveryRoute_HasTheExpectedAccess()
    {
        var actualAccess = typeof(ApiControllerBase).Assembly.GetTypes()
            .Where(type => type.IsSubclassOf(typeof(ControllerBase)) && !type.IsAbstract)
            .SelectMany(controller => controller.GetMethods()
                .Where(method => method.IsDefined(typeof(HttpMethodAttribute)))
                .Select(action => $"{controller.Name}.{action.Name}: {AccessOf(controller, action)}"))
            .Order();

        Assert.Equal(ExpectedAccess, actualAccess);
    }

    private static string AccessOf(Type controller, MethodInfo action)
    {
        var authorize = controller.GetCustomAttributes<AuthorizeAttribute>()
            .Concat(action.GetCustomAttributes<AuthorizeAttribute>())
            .ToList();

        if (authorize.Count == 0
            || controller.IsDefined(typeof(AllowAnonymousAttribute))
            || action.IsDefined(typeof(AllowAnonymousAttribute)))
        {
            return "public";
        }

        return authorize.Any(attribute => attribute.Roles == nameof(UserRole.Admin)) ? "librarian" : "signed in";
    }
}
