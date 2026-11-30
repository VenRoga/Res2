namespace Res2ContractsLib.Interfaces.BaseContext
{
    /// <summary>
    /// Представление конца игры
    /// </summary>
    public interface IGameResult
    {
        int CurrentTime { get; } //текущее время   
        int TotalTime { get;  } //сколько всего времени
        int TimeCount => CurrentTime - 1; //сколько уже прошло времени
        bool IsFinished { get; } 
        IGameContext GameContext { get; }

        void RunTime();//начать ход
        void Run(); //сделать дейсвтие
        IReadOnlyList<Result> GetResult(); 

    }
}
