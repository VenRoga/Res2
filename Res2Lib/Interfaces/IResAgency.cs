using Res2ContractsLib.Dtos.Agency;

namespace Res2ContractsLib.Interfaces
{
    /// <summary>
    /// Реализация запроса и ответа агентсва пока затычка
    /// </summary>
    public interface IResAgency
    {
        AgencyResponseDto Distribute(AgencyRequestDto request);
    }
}
