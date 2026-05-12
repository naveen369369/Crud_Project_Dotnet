using User.DTOs;

namespace User.Interfaces
{
    public interface IDetailService
    {
        Task<DetailsDto> AddDetails(DetailsDto details);

    }
}