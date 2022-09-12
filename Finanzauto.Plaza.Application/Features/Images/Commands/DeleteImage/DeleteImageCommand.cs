using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Finanzauto.Plaza.Application.Features.Images.Commands.DeleteImage
{
    public class DeleteImageCommand : IRequest<string>
    {
        public int Id { get; set; }

        public DeleteImageCommand(int id)
        {
            Id = id;
        }
    }
}
