namespace Res2ContractsLib.Rules
{
    /// <summary>
    /// правила задержки строительства
    /// </summary>
    public class DelayRules 
    {
        public double DelayVer { get; } //вероятность задержки

        public DelayRules(double delayVer)
        {
            DelayVer = delayVer;
        }
    }
}
