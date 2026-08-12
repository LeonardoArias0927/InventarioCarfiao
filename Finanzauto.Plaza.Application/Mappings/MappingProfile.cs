using AutoMapper;

using Finanzauto.Plaza.Application.Features.Alerts.Commands.UploadTypeRequestAlert;
using Finanzauto.Plaza.Application.Features.Campaigns.Commands.AddCampaignResponse;
using Finanzauto.Plaza.Application.Features.Colserautos.Command.CreateColserauto;
using Finanzauto.Plaza.Application.Features.Colserautos.Command.CreateColserautoVehicle;
using Finanzauto.Plaza.Application.Features.Colserautos.Command.UpdateColserauto;
using Finanzauto.Plaza.Application.Features.Colserautos.Command.UpdateColserautoVehicle;
using Finanzauto.Plaza.Application.Features.Images.Commands.UploadImages;
using Finanzauto.Plaza.Application.Features.Images.Commands.UploadImagesDetailsRequests;
using Finanzauto.Plaza.Application.Features.Requests.Command.CreateRequest;
using Finanzauto.Plaza.Application.Features.Requests.Command.UpdateRequest;
using Finanzauto.Plaza.Application.Features.Requests.Queries.GetRequestsByFilters;
using Finanzauto.Plaza.Application.Features.Requests.Queries.GetStatusRequestGPS;
using Finanzauto.Plaza.Application.Features.Shared.VMs;
using Finanzauto.Plaza.Application.Features.TypeEstimates.Command.CreateTypeEstimate;
using Finanzauto.Plaza.Application.Features.TypeEstimates.Command.UpdateTypeEstimate;
using Finanzauto.Plaza.Application.Features.VehicleFeatures.Common.UpdateVehicleFeature;
using Finanzauto.Plaza.Application.Features.Vehicles.Commands.CreateVehicle;
using Finanzauto.Plaza.Application.Features.Vehicles.Commands.CreateVehicles;
using Finanzauto.Plaza.Application.Features.Vehicles.Commands.UpdateVehicle;
using Finanzauto.Plaza.Application.Features.Vehicles.Commands.UpdateVehicleStatus;
using Finanzauto.Plaza.Application.Features.Vehicles.Queries.PaginationVehiclesByFilters;
using Finanzauto.Plaza.Application.Models.Services.CreditSimulator;
using Finanzauto.Plaza.Application.Models.Services.CreditSimulator.Request;
using Finanzauto.Plaza.Application.Specifications.Requests;
using Finanzauto.Plaza.Application.Specifications.Vehicles;
using Finanzauto.Plaza.Domain;

namespace Finanzauto.Plaza.Application.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            #region Queries
            CreateMap<Vehicle, VehicleVM>().ForMember(dest => dest.CodeFasecolda, opt => opt.MapFrom(src => src.CodeFasecolda))
                .ForMember(dest => dest.VehicleId, opt => opt.MapFrom(src => src.VehicleId))
                .ForMember(dest => dest.LicencePlate, opt => opt.MapFrom(src => src.LicencePlate))
                .ForMember(dest => dest.BrandId, opt => opt.MapFrom(src => src.BrandId))
                .ForMember(dest => dest.ClassId, opt => opt.MapFrom(src => src.ClassId))
                .ForMember(dest => dest.LineId, opt => opt.MapFrom(src => src.LineId))
                .ForMember(dest => dest.ModelId, opt => opt.MapFrom(src => src.ModelId))
                .ForMember(dest => dest.ConditionId, opt => opt.MapFrom(src => src.ConditionId))
                .ForMember(dest => dest.MainColor, opt => opt.MapFrom(src => src.MainColor))
                .ForMember(dest => dest.SecondaryColor, opt => opt.MapFrom(src => src.SecondaryColor))
                .ForMember(dest => dest.TypeFuelId, opt => opt.MapFrom(src => src.TypeFuelId))
                .ForMember(dest => dest.TypeFuel, opt => opt.MapFrom(src => src.TypeFuel.Name))
                .ForMember(dest => dest.OfficeId, opt => opt.MapFrom(src => src.OfficeId))
                .ForMember(dest => dest.Office, opt => opt.MapFrom(src => src.Office.Name))
                .ForMember(dest => dest.Engine, opt => opt.MapFrom(src => src.Engine))
                .ForMember(dest => dest.TypeTransmissionId, opt => opt.MapFrom(src => src.TypeTransmissionId))
                .ForMember(dest => dest.TypeTransmission, opt => opt.MapFrom(src => src.TypeTransmission.Name))
                .ForMember(dest => dest.Mileage, opt => opt.MapFrom(src => src.Mileage))
                .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
                .ForMember(dest => dest.GrossValue, opt => opt.MapFrom(src => src.GrossValue))
                .ForMember(dest => dest.RealValue, opt => opt.MapFrom(src => src.RealValue))
                .ForMember(dest => dest.Discount, opt => opt.MapFrom(src => src.Discount))
                .ForMember(dest => dest.Origin, opt => opt.MapFrom(src => src.Origin))
                .ForMember(dest => dest.OriginId, opt => opt.MapFrom(src => src.OriginId))
                .ForMember(dest => dest.StatusVehicleId, opt => opt.MapFrom(src => src.StatusVehicleId));
            CreateMap<VehicleVM, Vehicle>();
            CreateMap<Condition, ConditionVM>();
            CreateMap<Origin, OriginVM>();
            CreateMap<TypeFuel, TypeFuelVM>();
            CreateMap<TypeBodywork, TypeBodyworkVM>();
            CreateMap<TypeTransmission, TypeTransmissionVM>();
            CreateMap<StatusVehicle, StatusVehicleVM>();
            CreateMap<Image, ImageVM>();
            CreateMap<Configuration, ConfigurationVM>();
            CreateMap<Term, TermVM>();
            CreateMap<Feature, FeatureVM>();
            CreateMap<TypeTraction, TypeTractionVM>();
            CreateMap<Office, OfficeVM>();
            CreateMap<Service, ServiceVM>();
            CreateMap<Colserauto, ColserautoVM>();
            CreateMap<ColserautoVM, Colserauto>();
            CreateMap<ColserautoVehicle, ColserautoVehicleResponseVM>()
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Colserauto.Name));
            CreateMap<ColserautoVehicleVM, ColserautoVehicle>();
            CreateMap<Request, RequestVM>();
            CreateMap<DetailRequest, DetailRequestVM>();
            CreateMap<DetailRequestVM, DetailRequest>();
            CreateMap<TypeRequest, TypeRequestVM>();
            CreateMap<TypeEstimate, TypeEstimateVM>();
            CreateMap<TypeVisit, TypeVisitVM>();
            CreateMap<ObservationVM, Observation>();
            CreateMap<Observation, ObservationVM>();
            CreateMap<UserTypeRequest, UserTypeRequestVM>();
            CreateMap<ModuleAlertVM, Alert>();
            CreateMap<Alert, ModuleAlertVM>();
            CreateMap<City, CityVM>();
            CreateMap<DetailRequestTaxVM, DetailRequestTax>();
            CreateMap<DetailRequestTax, DetailRequestTaxVM>();
            CreateMap<Tax, TaxVM>();
            CreateMap<TypeEstimateVM, TypeEstimate>();
            CreateMap<Campaign, CampaignVM>();
            CreateMap<CreditSimulatorSettings, CreditSimulatorRequest>();
            CreateMap<Survey, SurveyVM>();
            CreateMap<SurveyClient, SurveyClientVM>();
            #endregion

            #region Commands
            CreateMap<CreateVehicleCommand, Vehicle>()
                .ForMember(dest => dest.Mileage, opt => opt.MapFrom(src => string.IsNullOrWhiteSpace(src.Mileage) ? (decimal?)null : decimal.Parse(src.Mileage)));
            CreateMap<CreateVehiclesCommand, Vehicle>();
            CreateMap<CreateColserautoCommand, ColserautoVM>();
            CreateMap<CreateColserautoVehicleCommand, ColserautoVehicle>();
            CreateMap<CreateRequestCommand, Request>();
            CreateMap<UpdateVehicleCommand, Vehicle>().MapOnlyIfChanged();
            CreateMap<UpdateRequestCommand, Request>();
            CreateMap<UpdateVehicleStatusCommand, Vehicle>();
            CreateMap<UpdateVehicleFeatureCommand, Feature>();
            CreateMap<UpdateColserautoCommand, Colserauto>();
            CreateMap<UpdateColserautoVehicleCommand, ColserautoVehicle>();
            CreateMap<UploadImagesVehicleCommand, ImageVehicleVM>();
            CreateMap<UploadImagesDetailRequestCommand, ImageVehicleVM>();
            CreateMap<UploadAlertCommand, Alert>();
            CreateMap<UpdateTypeEstimateCommand, TypeEstimate>();
            CreateMap<CreateTypeEstimateCommand, TypeEstimate>();
            CreateMap<AddCampaignResponseCommand, CampaignResponse>();
            #endregion

            #region Specifications
            CreateMap<PaginationVehiclesByFiltersQuery, VehiclesWithRelatedDataSpecificationParams>()
                .ForMember(dest => dest.StatusVehicleIds, opt => opt.MapFrom(src => ToIntArray(src.StatusVehicleIds)))
                .ForMember(dest => dest.ClassIds, opt => opt.MapFrom(src => ToStringArray(src.ClassIds)))
                .ForMember(dest => dest.LicencePlatesExclude, opt => opt.MapFrom(src => ToStringArray(src.LicencePlatesExclude)))
                .ForMember(dest => dest.PagingEnable, opt => opt.MapFrom(src => true));

            CreateMap<GetRequestsByFiltersQuery, RequestsWithRelatedDataSpecificationParams>()
                .ForMember(dest => dest.PagingEnable, opt => opt.MapFrom(src => true));

            CreateMap<GetStatusRequestGPSQuery, RequestsWithRelatedDataSpecificationParams>()
                .ForMember(dest => dest.PagingEnable, opt => opt.MapFrom(src => true));

            #endregion
        }

        private static int[] ToIntArray(string @value)
        {
            if (String.IsNullOrEmpty(@value))
                return Array.Empty<int>();
            return @value.Split(',').Select(i => int.Parse(i)).ToArray();
        }

        private static string[] ToStringArray(string @value)
        {
            if (String.IsNullOrEmpty(@value))
                return Array.Empty<string>();
            return @value.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(s => s.Trim()).ToArray();
        }

    }
}
