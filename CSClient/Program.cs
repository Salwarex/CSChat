using System;
using System.Linq;
using System.Net;
using System.Xml;

namespace CSChat
{
    class CsClient
    {
        private static string username;
        private static Connection _connection;
        private static CommandHandler _handler = new CommandHandler(
            (command, args) =>
            {
                if (_connection != null)
                {
                    switch (command)
                    {
                        case "disconnect":
                        {
                            Disconnect();
                            return 1;
                        }
                    }
                    _connection?.CommandHandle(command, args);
                }

                switch (command)
                {
                    case "connect":
                    {
                        if(args.Length < 2)
                        {
                            Console.WriteLine("Usage: connect <ip> <port>"); return 0;
                        }

                        IPAddress ip;
                        try
                        {
                            ip = IPAddress.Parse(args[0]);
                        }
                        catch
                        {
                            Console.WriteLine("Argument Exception (IpAddress): {0}", args[0]);
                            return -1;
                        }

                        var success = Int32.TryParse(args[1], out var port);
                        if (success)
                        {
                            Console.WriteLine($"[{DateTime.Now}] Trying connect to {ip}:{port}");
                            _connection = new Connection(username, new Room(ip, port));
                        }
                        else
                        {
                            Console.WriteLine("Argument Exception (Port): {0}", args[1]);
                        }
                        
                    }; break;

                    case "username":
                    {
                        if(args.Length < 1)
                        {
                            Console.WriteLine($"Usage: username <string>"); return 0;
                        }
                        username = args[0];
                        Console.WriteLine($"[{DateTime.Now}] Name successfully changed to \"{username}\"");
                        Console.WriteLine($"Username: @{username}");
                    }; break;
                    default: Console.WriteLine($"[{DateTime.Now}] Can't find command \"{command}\". Please try again!"); break;
                }
                
                return 0;
            }
        );

        public static void Disconnect()
        {
            _connection.CloseConnection();
            _connection = null;
        }
        
        public static void Main()
        {
            Console.WriteLine("Menu:");
            Console.WriteLine("    connect <ip> <port> - Connect to server");
            Console.WriteLine("    disconnect - Disconnect from server");
            Console.WriteLine("    username <name> - Change username");

            username = Guid.NewGuid().ToString();
            
            Console.WriteLine($"Username: @{username}");
            
            while (true)
            {
                var input = Console.ReadLine();
                var inputs = input?.Split(' ');
                var command = inputs?.FirstOrDefault();
                var args = inputs?.Skip(1).ToArray();
                
                _handler.Handle(command, args);
            }
        }
        
        
        public static Connection GetConnection() =>  _connection;
    }
}