using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Threading;

namespace CSChat
{
    public class Server
    {
        private UdpClient _client;
        private bool isRunning;
        private readonly Room _room;
        private readonly SHA256 sha;
        private Dictionary<IPEndPoint, long> _endPoints = new Dictionary<IPEndPoint, long>();
    
        public Server(int port)
        {
            _room = new Room(IPAddress.Parse("127.0.0.1"), port);
            _room.SetName("main");
            sha = SHA256.Create();
        }

        public void Stop()
        {
            Logger.Message($"Stopping server...");
            isRunning = false;
            _client?.Close();
        }

        public void Run()
        {
            isRunning = true;
            var checkingThread = new Thread(() => CheckStillAlive());
            checkingThread.Start();
            
            using (_client = new UdpClient(_room.GetPort))
            {
                while (isRunning)
                {
                    try
                    {
                        var endPoint = new IPEndPoint(IPAddress.Any, 0);
                        var receivedData = _client.Receive(ref endPoint);
                        var receivedString = Encoding.UTF8.GetString(receivedData);

                        var receivedArgs =  receivedString.Split(':');

                        if(receivedArgs.Length < 2) {
                            Logger.Error(101, $"Received wrong format string: {receivedString}");
                            continue; 
                        }
                        var username = receivedArgs[0];
                        var content = receivedArgs[1];
                        
                        if (content.Equals("ping"))
                        {
                            var time = DateTime.Now.Ticks / TimeSpan.TicksPerMillisecond;

                            if (_endPoints.ContainsKey(endPoint))
                            {
                                _endPoints[endPoint] = time;
                                var response = Encoding.UTF8.GetBytes($"{_room.GetName}:pong");
                                _client.Send(response, response.Length, endPoint);  
                            }
                            else
                            {
                                _endPoints.Add(endPoint, time);
                                Logger.Message($"{username} ({endPoint.Address}:{endPoint.Port}) connected!");
                                var response = Encoding.UTF8.GetBytes($"{_room.GetName}:pong");
                                _client.Send(response, response.Length, endPoint);  
                            }
                        }
                        else
                        {
                            Logger.Message($"{username} : {content}");
                        }

                        foreach (var ep in _endPoints.Keys)
                        {
                            //if (ep.Address.Equals(endPoint.Address)) continue;
                            
                            var response = Encoding.UTF8.GetBytes($"{username}:{content}");
                            _client.Send(response, response.Length, endPoint);  
                        }
                    }
                    catch (SocketException ex) when (ex.SocketErrorCode == SocketError.Interrupted)
                    {
                        break; 
                    }
                    catch (Exception ex)
                    {
                        Logger.Error(100, $"Error: {ex}");
                    }
                }
            }
        }

        public void CheckStillAlive()
        {
            while (isRunning)
            {
                Dictionary<IPEndPoint, long> stillAlive = new Dictionary<IPEndPoint, long>();
                var time = DateTime.Now.Ticks / TimeSpan.TicksPerMillisecond;
                
                foreach (var ep in _endPoints.Keys)
                {
                    long diff = time - _endPoints[ep];
                    if (diff <= 30000)
                    {
                        stillAlive.Add(ep, _endPoints[ep]);
                    }
                    else
                    {
                        Logger.Message($"{ep.Address} disconnected!");
                    }
                }
                
                _endPoints = stillAlive;
                
                Thread.Sleep(10000);
            }
        }
    }   
}