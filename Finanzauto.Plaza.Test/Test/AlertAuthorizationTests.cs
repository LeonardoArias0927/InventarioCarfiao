using System.Reflection;

using Finanzauto.Plaza.API.Controllers;

using Microsoft.AspNetCore.Authorization;

using NUnit.Framework;

namespace Finanzauto.Plaza.Test.Test
{
    // Sin apiKey, las alertas de un usuario solo quedan protegidas por el JWT
    public class AlertAuthorizationTests
    {
        [NUnit.Framework.Test]
        public void GetAlertsByUser_requires_authenticated_user()
        {
            var controller = typeof(AlertController);

            Assert.That(controller.GetCustomAttribute<AuthorizeAttribute>(), Is.Not.Null);
            Assert.That(controller.GetCustomAttribute<AllowAnonymousAttribute>(), Is.Null);
            Assert.That(controller.GetMethod(nameof(AlertController.GetAlertsByUser))!.GetCustomAttribute<AllowAnonymousAttribute>(), Is.Null);
        }
    }
}
