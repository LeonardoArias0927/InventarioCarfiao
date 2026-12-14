using System.Security.Claims;


using Finanzauto.Plaza.Application.Features.Shared.Queries;
using Finanzauto.Plaza.API.Controllers;
using Finanzauto.Plaza.Application.Features.Shared.VMs;
using Finanzauto.Plaza.Application.Features.Vehicles.Queries.GetVehicleById;
using Finanzauto.Plaza.Application.Features.Vehicles.Queries.PaginationVehiclesByFilters;

using MediatR;

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

using NSubstitute;

using NUnit.Framework;

namespace Finanzauto.Plaza.Test.Test
{
    public class VehicleSensitiveFieldsTests
    {
        private static VehicleVM Vehicle() => new()
        {
            ChassisNumber = "c", VinNumber = "v", Engine = "e", Serie = "s",
            PurchasePrice = 1, GrossValueInitial = 2, GrossValue = 3, LicencePlate = "ABC123",
            CreatedBy = "u", LastModifiedBy = "u", CreatedDate = DateTime.Now, LastModifiedDate = DateTime.Now
        };

        private static VehicleController Controller(IMediator mediator, string? authenticationType) => new(mediator, null!, null!)
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { User = new ClaimsPrincipal(new ClaimsIdentity(authenticationType)) }
            }
        };

        private static void AssertFields(VehicleVM vehicle, bool visible)
        {
            object?[] internalFields =
            {
                vehicle.ChassisNumber, vehicle.VinNumber, vehicle.Engine, vehicle.Serie, vehicle.PurchasePrice,
                vehicle.GrossValueInitial, vehicle.CreatedBy, vehicle.LastModifiedBy, vehicle.CreatedDate, vehicle.LastModifiedDate
            };

            Assert.That(internalFields, visible ? Has.All.Not.Null : Has.All.Null);
            Assert.That(vehicle.GrossValue, Is.EqualTo(3));
            Assert.That(vehicle.LicencePlate, Is.EqualTo("ABC123"));
        }

        [TestCase(null, false)]
        [TestCase("Bearer", true)]
        public async Task GetVehicleById_shows_internal_fields_only_with_session(string? authenticationType, bool visible)
        {
            var mediator = Substitute.For<IMediator>();
            mediator.Send(Arg.Any<GetVehicleByIdQuery>(), Arg.Any<CancellationToken>()).Returns(Vehicle());

            var result = await Controller(mediator, authenticationType).GetVehicleById(Guid.NewGuid());

            AssertFields(result.Value!, visible);
        }

        [TestCase(null, false)]
        [TestCase("Bearer", true)]
        public async Task GetVehiclesByFilters_shows_internal_fields_only_with_session(string? authenticationType, bool visible)
        {
            var mediator = Substitute.For<IMediator>();
            mediator.Send(Arg.Any<PaginationVehiclesByFiltersQuery>(), Arg.Any<CancellationToken>())
                .Returns(new PaginationVM<VehicleVM> { Data = new List<VehicleVM> { Vehicle() } });

            var result = await Controller(mediator, authenticationType).GetVehiclesByFiters(new PaginationVehiclesByFiltersQuery());

            AssertFields(result.Value!.Data[0], visible);
        }
    }
}
