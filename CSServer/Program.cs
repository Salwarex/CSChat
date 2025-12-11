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
            Console.WriteLine($"[{DateTime.Now}] Server is running!");
            
            var commandReceiver = new Thread(() => { HandleCommands(); });
            commandReceiver.Start();
            
            _serverThread.Join();
            Console.WriteLine($"[{DateTime.Now}] Server stopped. Please type any key to cancel process.");
            
            Console.ReadKey();
        }

        private static void HandleCommands()
        {
            while (_active)
            {
                var command = Console.ReadLine();
                Console.WriteLine($"[{DateTime.Now}] CONSOLE: /{command}");
                switch (command)
                {
                    case "stop": _active = false; _server.Stop(); break;
                    default: Console.WriteLine($"[{DateTime.Now}] Can't find command {{0}}. Please try again!", command); break;
                }
            }
            Thread.CurrentThread.Abort();
        }
    }
}

