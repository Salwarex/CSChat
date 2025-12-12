using System;
using System.Linq;
using System.Net;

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
                    return 1;
                }

                switch (command)
                {
                    case "connect":
                    {
                        if(args.Length < 2)
                        {
                            Logger.LocalMessage("Usage: connect <ip> <port>"); return 0;
                        }

                        IPAddress ip;
                        try
                        {
                            ip = IPAddress.Parse(args[0]);
                        }
                        catch
                        {
                            Logger.Error(1, $"Argument Exception (IpAddress): {args[0]}");
                            return -1;
                        }

                        var success = Int32.TryParse(args[1], out var port);
                        if (success)
                        {
                            Logger.LocalMessage($"Trying connect to {ip}:{port}..."); 
                            _connection = new Connection(username, new Room(ip, port));
                        }
                        else
                        {
                            Logger.Error(1, $"Argument Exception (Port): {args[1]}");
                        }
                        
                    }; break;

                    case "username":
                    {
                        if(args.Length < 1)
                        {
                            Logger.LocalMessage("Usage: username <string>"); return 0;
                        }
                        username = args[0];
                        Logger.Message($"Name successfully changed to \"{username}\"");
                        Logger.LocalMessage($"Username: @{username}");
                    }; break;
                    default: Logger.Error(1, $"Can't find command \"{command}\". Please try again!"); break;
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
            Logger.SetFrom("client");
            Logger.LocalMessage("Menu:");
            Logger.LocalMessage("    connect <ip> <port> - Connect to server");
            Logger.LocalMessage("    disconnect - Disconnect from server");
            Logger.LocalMessage("    username <name> - Change username");

            username = Guid.NewGuid().ToString();
            
            Logger.LocalMessage($"Username: @{username}");
            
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