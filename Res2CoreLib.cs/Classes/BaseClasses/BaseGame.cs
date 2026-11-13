using System;
using System.Collections.Generic;
using System.Text;
using Res2ContractsLib.Interfaces.BaseContext;
using Res2ContractsLib;

namespace Res2CoreLib.Classes.BaseClasses
{
    //пока затычка
    public class BaseGame : IGameResult
    {
        public int CurrentTime => throw new NotImplementedException();

        public int Time => throw new NotImplementedException();

        public bool IsFinished => throw new NotImplementedException();

        public IGameContext GameContext => throw new NotImplementedException();

        public IReadOnlyList<Result> GetResult()
        {
            throw new NotImplementedException();
        }

        public void Run()
        {
            throw new NotImplementedException();
        }

        public void RunTime()
        {
            throw new NotImplementedException();
        }
    }
}
