using Application.DTOs;
using Application.Features.CallPickups.Queries;
using Application.ResultPattern;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.CallPickups.Handlers.QueryHandlers
{
    internal class GetCallPickupListQueryHandler : IRequestHandler<GetCallPickupListQuery, Result<List<CallPickupDto>>>
    {


        public GetCallPickupListQueryHandler()
        {
            
        }

        public async Task<Result<List<CallPickupDto>>> Handle(GetCallPickupListQuery request, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }
    }
}
