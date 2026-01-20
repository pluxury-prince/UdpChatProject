using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;

namespace UdpChatForms
{
    public class ChatClient
    {
        public event Action<string, string, string, string>? MessageReceived;
        public event Action<List<string>>? UserListUpdated;
        public event Action<string, string>? StatusUpdated;

        private readonly UdpClient _udpClient;
        private readonly IPEndPoint _serverEndPoint;
        private readonly string _username;
        private bool _isRunning;
        private Thread? _receiveThread;
        private readonly List<string> _blacklist = new List<string>();

        public ChatClient(string serverIp, int serverPort, string username)
        {
            _udpClient = new UdpClient();
            _serverEndPoint = new IPEndPoint(IPAddress.Parse(serverIp), serverPort);
            _username = username;
        }

        public void Connect()
        {
            SendToServer($"REGISTER|{_username}");
            _isRunning = true;

            _receiveThread = new Thread(ReceiveMessages);
            _receiveThread.IsBackground = true;
            _receiveThread.Start();

            Thread.Sleep(500);
            RequestUserList();
        }

        public void Disconnect()
        {
            _isRunning = false;
            SendToServer($"STATUS|{_username}|Offline");
            _udpClient?.Close();
            _receiveThread?.Join(1000);
        }

        private void SendToServer(string message)
        {
            byte[] data = Encoding.UTF8.GetBytes(message);
            _udpClient.Send(data, data.Length, _serverEndPoint);
        }

        private void ReceiveMessages()
        {
            try
            {
                _udpClient.Client.ReceiveTimeout = 1000;

                while (_isRunning)
                {
                    try
                    {
                        IPEndPoint sender = new IPEndPoint(IPAddress.Any, 0);
                        byte[] data = _udpClient.Receive(ref sender);
                        string message = Encoding.UTF8.GetString(data);

                        ProcessServerMessage(message);
                    }
                    catch (SocketException ex) when (ex.SocketErrorCode == SocketError.TimedOut)
                    {
                        continue;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Œ¯Ë·Í‡ ‚ ReceiveMessages: {ex.Message}");
            }
        }

        private void ProcessServerMessage(string message)
        {
            string[] parts = message.Split('|');
            if (parts.Length < 2) return;

            string command = parts[0];

            switch (command)
            {
                case "MESSAGE":
                    if (parts.Length >= 5)
                    {
                        string sender = parts[1];
                        string type = parts[2];
                        string content = parts[3];
                        string target = parts[4];

                        if (!_blacklist.Contains(sender))
                        {
                            MessageReceived?.Invoke(sender, content, type, target);
                        }
                    }
                    break;

                case "USER_LIST":
                    if (parts.Length >= 2)
                    {
                        var users = new List<string>();
                        var userItems = parts[1].Split(',');

                        foreach (var item in userItems)
                        {
                            if (!string.IsNullOrEmpty(item))
                                users.Add(item);
                        }

                        UserListUpdated?.Invoke(users);
                    }
                    break;

                case "STATUS_UPDATE":
                    if (parts.Length >= 3)
                    {
                        string user = parts[1];
                        string status = parts[2];
                        StatusUpdated?.Invoke(user, status);
                    }
                    break;
            }
        }

        public void SendPublicMessage(string message)
        {
            SendToServer($"MESSAGE|{_username}|Public|{message}|");
        }

        public void SendPrivateMessage(string message, string target)
        {
            SendToServer($"MESSAGE|{_username}|Private|{message}|{target}");
        }

        public void SendGroupMessage(string message, string group)
        {
            SendToServer($"MESSAGE|{_username}|Group|{message}|{group}");
        }

        public void SendBroadcastMessage(string message)
        {
            SendToServer($"MESSAGE|{_username}|Broadcast|{message}|");
        }

        public void UpdateStatus(string status)
        {
            SendToServer($"STATUS|{_username}|{status}");
        }

        public void AddToBlacklist(string username)
        {
            if (!_blacklist.Contains(username))
            {
                _blacklist.Add(username);
                SendToServer($"BLACKLIST_ADD|{_username}|{username}");
            }
        }

        public void RemoveFromBlacklist(string username)
        {
            _blacklist.Remove(username);
            SendToServer($"BLACKLIST_REMOVE|{_username}|{username}");
        }

        public void RequestUserList()
        {
            SendToServer($"GET_USERS|{_username}");
        }

        public void RequestHistory()
        {
            SendToServer($"GET_HISTORY|{_username}");
        }

        public void JoinGroup(string groupName)
        {
            SendToServer($"JOIN_GROUP|{_username}|{groupName}");
        }

        public void CreateGroup(string groupName)
        {
            SendToServer($"CREATE_GROUP|{_username}|{groupName}");
        }

        public void LeaveGroup(string groupName)
        {
            SendToServer($"LEAVE_GROUP|{_username}|{groupName}");
        }
    }
}