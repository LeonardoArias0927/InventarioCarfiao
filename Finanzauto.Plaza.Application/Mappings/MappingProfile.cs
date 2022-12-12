using AutoMapper;
using Finanzauto.Plaza.Application.Features.Colserautos.Command.CreateColserauto;
using Finanzauto.Plaza.Application.Features.Colserautos.Command.CreateColserautoVehicle;
using Finanzauto.Plaza.Application.Features.Colserautos.Command.UpdateColserauto;
using Finanzauto.Plaza.Application.Features.Colserautos.Command.UpdateColserautoVehicle;
using Finanzauto.Plaza.Application.Features.Images.Commands.UploadImages;
using Finanzauto.Plaza.Application.Features.Requests.Command.CreateRequest;
using Finanzauto.Plaza.Application.Features.Requests.Command.UpdateRequest;
using Finanzauto.Plaza.Application.Features.Requests.Queries.GetRequestsByFilters;
using Finanzauto.Plaza.Application.Features.Shared.VMs;
using Finanzauto.Plaza.Application.Features.VehicleFeatures.Common.UpdateVehicleFeature;
using Finanzauto.Plaza.Application.Features.Vehicles.Commands.CreateVehicle;
using Finanzauto.Plaza.Application.Features.Vehicles.Commands.UpdateVehicle;
using Finanzauto.Plaza.Application.Features.Vehicles.Commands.UpdateVehicleStatus;
using Finanzauto.Plaza.Application.Features.Vehicles.Queries.PaginationVehiclesByFilters;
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
            CreateMap<Vehicle, VehicleVM>();
            CreateMap<Condition, ConditionVM>();
            CreateMap<Origin, OriginVM>();
            CreateMap<TypeFuel, TypeFuelVM>();
            CreateMap<TypeBodywork, TypeBodyworkVM>();
            CreateMap<TypeTransmission, TypeTransmissionVM>();
            CreateMap<StatusVehicle, StatusVehicleVM>();
            CreateMap<Image, ImageVM>();
            CreateMap<Configuration,ConfigurationVM>();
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
            CreateMap<Request,RequestVM>();
            CreateMap<DetailRequest,DetailRequestVM>();
            CreateMap<DetailRequestVM, DetailRequest>();
            CreateMap<TypeRequest, TypeRequestVM>();
            CreateMap<TypeVisit, TypeVisitVM>();
            CreateMap<ObservationVM, Observation>();
            CreateMap<Observation, ObservationVM>();
            CreateMap<UserTypeRequest, UserTypeRequestVM>();
            //CreateMap<UserTypeRequestVM, UserTypeRequest>();
            #endregion

            #region Commands
            CreateMap<CreateVehicleCommand, Vehicle>();
            CreateMap<CreateColserautoCommand, ColserautoVM>();
            CreateMap<CreateColserautoVehicleCommand, ColserautoVehicle>();
            CreateMap<CreateRequestCommand, Request>();
            CreateMap<UpdateVehicleCommand, Vehicle>().ReverseMap();
            CreateMap<UpdateRequestCommand, Request>();
            CreateMap<UpdateVehicleStatusCommand, Vehicle>();
            CreateMap<UpdateVehicleFeatureCommand, Feature>();
            CreateMap<UpdateColserautoCommand, Colserauto>();
            CreateMap<UpdateColserautoVehicleCommand, ColserautoVehicle>();
            CreateMap<UploadImagesCommand, ImageVehicleVM>();
            #endregion

            #region Specifications
            CreateMap<PaginationVehiclesByFiltersQuery, VehiclesWithRelatedDataSpecificationParams>()
                .ForMember(dest => dest.PagingEnable, opt => opt.MapFrom(src => true));

            CreateMap<GetRequestsByFiltersQuery, RequestsWithRelatedDataSpecificationParams>()
                .ForMember(dest => dest.PagingEnable, opt => opt.MapFrom(src => true));
            #endregion
        }
    }
}
