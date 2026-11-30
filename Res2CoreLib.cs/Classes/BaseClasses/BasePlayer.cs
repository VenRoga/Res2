using Res2ContractsLib.Interfaces;

namespace Res2CoreLib.Classes.BaseClasses
{
    /// <summary>
    /// Хранит состояние, список объектов, сделок и стратегия игрока 
    /// </summary>
    public class BasePlayer : IPlayer
    {
        public int Id { get; }
        public string Name { get; }
        public decimal Money { get; set; }

        public decimal PendingIncome { get; set; } //для того чтобы не сразу начислялись деньги

        public IPlayerStrategy Strategy { get;}
        public List<Project> Projects { get; }
        public List<PastSale> PastSales { get; }

        public IReadOnlyList<IView> View => Projects;
        public IReadOnlyList<IContract> Contract => PastSales;
        public BasePlayer(int id, string name, decimal money, IPlayerStrategy strategy)
        {
            Id = id;
            Name = name;
            Money = money;
            PendingIncome = 0;
            Strategy = strategy;
            Projects = new List<Project>();
            PastSales = new List<PastSale>();
        }


        public void AddProject(Project project)
        {
            Projects.Add(project);
        }

        public void AddPastSale(PastSale pastSale)
        {
            PastSales.Add(pastSale);
        }
    }
}
