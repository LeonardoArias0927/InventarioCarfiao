using System.Reflection;

using Finanzauto.Plaza.API.Controllers;

using Microsoft.AspNetCore.Authorization;

using NUnit.Framework;

namespace Finanzauto.Plaza.Test.Test
{
    // Regresión H-03 (pentest): los endpoints anónimos son públicos, los roles solo se entregan con sesión
    public class AccountAuthorizationTests
    {
        [NUnit.Framework.Test]
        public void GetRoles_requires_authenticated_user()
        {
            var controller = typeof(AccountController);

            Assert.That(controller.GetCustomAttribute<AuthorizeAttribute>(), Is.Not.Null);
            Assert.That(controller.GetMethod(nameof(AccountController.GetRoles))!.GetCustomAttribute<AllowAnonymousAttribute>(), Is.Null);
        }
    }
}
