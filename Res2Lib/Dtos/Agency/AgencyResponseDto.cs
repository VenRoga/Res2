namespace Res2ContractsLib.Dtos.Agency
{
    //перепроверить  супермаркеты
    /// <summary>
    /// ответ агенства на запрос в этом месяце
    /// </summary>
    public class AgencyResponseDto
    {
        public IReadOnlyList<SaleResultDto> Sales { get; }

        public AgencyResponseDto(IReadOnlyList<SaleResultDto> sales)
        {
            Sales = sales;
        }
    }
}
