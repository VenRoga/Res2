using System;
using System.Collections.Generic;
using System.Runtime.InteropServices.Marshalling;
using System.Text;

namespace Res2ContractsLib.Interfaces
{
    /// <summary>
    /// Представление одного игрока
    /// </summary>
    public interface IPlayer
    {
        int Id { get; }
        string Name { get; }
        decimal Money { get; } //количество денег

        IReadOnlyList<IView> View { get; } //список зданий
        IReadOnlyList<IContract> Contract {  get; } //список завершенных сделок
    }
}
