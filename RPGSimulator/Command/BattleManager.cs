using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RPGSimulator.Command
{
    public class BattleManager
    {
        private List<GameCommand> _commandHistory = new List<GameCommand>();

        public void ExecuteCommand(GameCommand command)
        {
            command.Execute();
            _commandHistory.Add(command);
        }

        public void UndoLastTurn()
        {
            if (_commandHistory.Count > 0)
            {
                var lastCommand = _commandHistory.Last();
                lastCommand.Undo();
                _commandHistory.Remove(lastCommand);
            }
        }
    }
}
