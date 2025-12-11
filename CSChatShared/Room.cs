using System.Net;

namespace CSChat
{
    public class Room
    {
        private readonly IPAddress _ipAddress;
        private readonly int _port;
    
        private string _name;
        private bool _connected;
    
        public Room(IPAddress ipAddress, int port)
        {
            _ipAddress = ipAddress;
            _port = port;
        }
    
        public IPAddress GetIpAddress => _ipAddress;
    
        public int GetPort => _port;
    
        public bool IsConnected => _connected;
    
        public string GetName => _name;
    
        public void SetName(string name)
        {
            _name = name;
            _connected = true;
        }
    }   
}