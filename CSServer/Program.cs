using System;
using System.Threading;

namespace CSChat
{
    class CsServer
    {
        private static bool _active;
        private static Server _server;
        private static Thread _serverThread;
        
        public static void Main()
        {
            Logger.SetFrom("server");
            _server = new Server(5001);
            _serverThread = new Thread(() => {
                    try
                    {
                        _server.Run();
                    }
                    catch
                    {
                        return;
                    }
                }
            );

            _serverThread.Start();
            _active = true;
            Logger.Message("Server is running!");
            
            var commandReceiver = new Thread(() => { HandleCommands(); });
            commandReceiver.Start();
            
            _serverThread.Join();
            Logger.LocalMessage("Server stopped. Please type any key to cancel process.");
            
            Console.ReadKey();
        }

        private static void HandleCommands()
        {
            while (_active)
            {
                var command = Console.ReadLine();
                Logger.Message($"CONSOLE: /{command}");
                switch (command)
                {
                    case "stop": _active = false; _server.Stop(); break;
                    default: Logger.Error(1, $"Can't find command {command}. Please try again!"); break;
                }
            }
            Thread.CurrentThread.Abort();
        }
    }
}

