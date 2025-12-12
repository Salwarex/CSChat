using System;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace CSChat
{
    public class Connection
    {
        private Room _room;
        private CommandHandler _handler = new CommandHandler(
                (entrace, args) =>
                {
                    if (entrace[0] != '/')
                    {
                        CsClient.GetConnection().SendMessage(entrace);
                        return 1;
                    }

                    var command = entrace.Substring(1, entrace.Length - 1);

                    switch (command)
                    {
                        default: Logger.Error(1, $"Can't find command \"{command}\". Please try again!"); break;
                    }
                    
                    return 0;
                }
        );
        private UdpClient _client;
        private readonly string _username;
        private readonly SHA256 _sha;

        public Connection(string username, Room room)
        {
            _sha = SHA256.Create();
            _username = username;
            _room = room;
            Connect();
        }

        private void Connect()
        {
            try
            {
                _client = new UdpClient();
                _client.Connect(_room.GetIpAddress, _room.GetPort);
                
                var roomName =  SendMessage("ping", true);
                
                _room.SetName(roomName);
                
                Logger.Warning($"Successfully connected to " +
                               $"{_room.GetIpAddress}:{_room.GetPort} ({roomName})");

                var checkingThread = new Thread(() => StillAlivePing());
                checkingThread.Start();
            }
            catch (SocketException e)
            {
                Logger.Error(0, "Can't connect to the server!");
            }
        }
        private string SendMessage(string text, bool needResponse = false)
        {
            try
            {
                var bytes = Encoding.UTF8.GetBytes($"{_username}:{text}");
                return Encoding.UTF8.GetString(SendBytes(bytes, needResponse));
            }catch (SocketException e)
            {
                Logger.Error(2, $"Message delivery error: {e.Message}");
            }
            return "";
        }

        private byte[] SendBytes(byte[] bytes, bool waitResponse = true)
        {
            try
            {
                _client.Send(bytes, bytes.Length);
                var endPoint = new IPEndPoint(_room.GetIpAddress, _room.GetPort);
                if (waitResponse) return _client.Receive(ref endPoint);
                return new byte[1];
            }catch (SocketException e)
            {
                Logger.Error(2, $"Bytes delivery error: {e.Message}");
            }
            return new byte[1];
        }

        public async Task<byte[]> SendAsync(byte[] data, CancellationToken ct)
        {
            try
            {
                await _client.SendAsync(data, data.Length);
                var result = await _client.ReceiveAsync();
                return result.Buffer;
            }
            catch (SocketException e)
            {
                Logger.Error(2, $"Async bytes delivery error: {e.Message}");
            }
            return new byte[1];
        }

        public async void StillAlivePing()
        {
            while (_client != null && _room != null)
            {
                var shaRequest = Encoding.UTF8.GetBytes($"{_username}:ping");

                using(var token = new CancellationTokenSource(TimeSpan.FromSeconds(10))){
                    try
                    {
                        var response = await SendAsync(shaRequest, token.Token);
                        if (response.Length <= 1)
                        {
                            CsClient.Disconnect();
                        }
                        Thread.Sleep(10000);
                    }
                    catch (OperationCanceledException)
                    {
                        Logger.Error(0, "Timeout: no response from server. Disconnecting...");
                        CsClient.Disconnect();
                        break;
                    }
                }
            }
        }

        public void CloseConnection()
        {
            try
            {
                _client.Close();
                _client = null;
                Logger.Warning($"Connection to {_room.GetIpAddress}:{_room.GetPort} is closed!");
            }
            catch (SocketException e)
            {
                Logger.Error(3, "Close connection error.");
                throw;
            }
        }
        
        public void CommandHandle(string command, string[] args)
        {
            _handler.Handle(command, args);
        }
    }
}