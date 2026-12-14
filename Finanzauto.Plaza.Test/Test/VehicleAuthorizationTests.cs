using System.Reflection;

using Finanzauto.Plaza.API.Controllers;

using Microsoft.AspNetCore.Authorization;

using NUnit.Framework;

namespace Finanzauto.Plaza.Test.Test
{
    // El listado por POST exige sesión; el GET sigue público para el sitio web
    public class VehicleAuthorizationTests
    {
        [NUnit.Framework.Test]
        public void GetVehiclesByFilters_post_requires_authenticated_user()
        {
            var controller = typeof(VehicleController);

            Assert.That(controller.GetCustomAttribute<AuthorizeAttribute>(), Is.Not.Null);
            Assert.That(controller.GetCustomAttribute<AllowAnonymousAttribute>(), Is.Null);
            Assert.That(controller.GetMethod(nameof(VehicleController.GetVehiclesByFitersPost))!.GetCustomAttribute<AllowAnonymousAttribute>(), Is.Null);
        }
    }
}
