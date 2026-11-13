using System;
using System.Collections.Generic;
using System.Runtime.ConstrainedExecution;
using System.Text;
using Res2ContractsLib;

namespace Res2ContractsLib.Interfaces.BaseContext
{
    /// <summary>
    /// Представление конца игры
    /// </summary>
    public interface IGameResult
    {
        int CurrentTime { get; }
        int Time { get;  } //сколько прошло времени
        bool IsFinished { get; } 
        IGameContext GameContext { get; }

        void RunTime();//начать ход
        void Run(); //сделать дейсвтие
        IReadOnlyList<Result> GetResult(); 

    }
}
