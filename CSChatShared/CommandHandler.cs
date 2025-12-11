using System;

namespace CSChat
{
    public class CommandHandler
    {
        private Func<string, string[], int> _handler;
        
        public CommandHandler(Func<string, string[], int> handler)
        {
            _handler = handler;
        }
        
        public void Handle(string command, string[] args)
        {
            _handler(command, args);
        }
    }
}