using Application.DTOs;
using Application.ResultPattern;
using MediatR;


namespace Application.Features.CallPickups.Queries
{
    public class GetCallPickupListQuery : IRequest<Result<List<CallPickupDto>>>
    {
        public int CityId { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public int PickupTypeId { get; set; }
        public int StatusId { get; set; }
    }
}
