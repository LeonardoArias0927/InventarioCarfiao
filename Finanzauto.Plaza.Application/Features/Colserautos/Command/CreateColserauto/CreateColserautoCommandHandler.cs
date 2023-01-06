using AutoMapper;
using Finanzauto.Plaza.Application.Contracts.Persistence;
using Finanzauto.Plaza.Domain;
using MediatR;

namespace Finanzauto.Plaza.Application.Features.Colserautos.Command.CreateColserauto
{
    public class CreateColserautoCommandHandler : IRequestHandler<CreateColserautoCommand, string>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public CreateColserautoCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<string> Handle(CreateColserautoCommand request, CancellationToken cancellationToken)
        {
            var colserautoEntity = _mapper.Map<List<Colserauto>>(request.colserautos);
            await _unitOfWork.Repository<Colserauto>().AddRangeAsync(colserautoEntity);

            return "registro exitoso.";
        }
    }
}
