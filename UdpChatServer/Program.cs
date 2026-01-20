using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;

namespace UdpChatServer
{
    public class User
    {
        public string Username { get; set; }
        public IPEndPoint EndPoint { get; set; }
        public string Status { get; set; } = "Online";
        public DateTime LastActivity { get; set; } = DateTime.Now;
    }

    public class ChatMessage
    {
        public string Sender { get; set; }
        public string Content { get; set; }
        public DateTime Timestamp { get; set; }
        public MessageType Type { get; set; }
        public string Target { get; set; } // Для приватных/групповых сообщений
    }

    public enum MessageType
    {
        Public,
        Private,
        Group,
        Broadcast,
        StatusUpdate,
        UserList,
        BlacklistUpdate
    }

    public class Server
    {
        private readonly UdpClient _udpServer;
        private readonly int _port = 12345;
        private readonly Dictionary<string, User> _users = new Dictionary<string, User>();
        private readonly Dictionary<string, List<string>> _blacklists = new Dictionary<string, List<string>>();
        private readonly Dictionary<string, List<string>> _groups = new Dictionary<string, List<string>>();
        private readonly List<ChatMessage> _messageHistory = new List<ChatMessage>();
        private readonly int _maxHistory = 1000;

        public Server()
        {
            _udpServer = new UdpClient(_port);
            _groups.Add("General", new List<string>());

            Console.WriteLine($"Сервер запущен на порту {_port}");
            Console.WriteLine("Ожидание сообщений...");
        }

        public void Start()
        {
            Thread receiveThread = new Thread(ReceiveMessages);
            receiveThread.Start();

            Thread cleanupThread = new Thread(CleanupInactiveUsers);
            cleanupThread.Start();

            while (true)
            {
                Console.ReadLine();
            }
        }

        private void ReceiveMessages()
        {
            try
            {
                while (true)
                {
                    IPEndPoint clientEndPoint = new IPEndPoint(IPAddress.Any, 0);
                    byte[] data = _udpServer.Receive(ref clientEndPoint);
                    string message = Encoding.UTF8.GetString(data);

                    ProcessMessage(message, clientEndPoint);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при приеме сообщений: {ex.Message}");
            }
        }

        private void ProcessMessage(string message, IPEndPoint senderEndPoint)
        {
            try
            {
                string[] parts = message.Split('|');
                if (parts.Length < 2) return;

                string command = parts[0];
                string username = parts[1];

                switch (command)
                {
                    case "REGISTER":
                        RegisterUser(username, senderEndPoint);
                        break;
                    case "MESSAGE":
                        if (parts.Length >= 4)
                        {
                            HandleMessage(username, parts[2], parts[3], parts.Length > 4 ? parts[4] : "");
                        }
                        break;
                    case "STATUS":
                        if (parts.Length >= 3)
                        {
                            UpdateUserStatus(username, parts[2]);
                        }
                        break;
                    case "BLACKLIST_ADD":
                        if (parts.Length >= 3)
                        {
                            AddToBlacklist(username, parts[2]);
                        }
                        break;
                    case "BLACKLIST_REMOVE":
                        if (parts.Length >= 3)
                        {
                            RemoveFromBlacklist(username, parts[2]);
                        }
                        break;
                    case "GET_USERS":
                        SendUserList(username);
                        break;
                    case "GET_HISTORY":
                        SendMessageHistory(username);
                        break;
                    case "JOIN_GROUP":
                        if (parts.Length >= 3)
                        {
                            JoinGroup(username, parts[2]);
                        }
                        break;
                    case "LEAVE_GROUP":
                        if (parts.Length >= 3)
                        {
                            LeaveGroup(username, parts[2]);
                        }
                        break;
                    case "CREATE_GROUP":
                        if (parts.Length >= 3)
                        {
                            CreateGroup(username, parts[2]);
                        }
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка обработки сообщения: {ex.Message}");
            }
        }

        private void RegisterUser(string username, IPEndPoint endPoint)
        {
            if (!_users.ContainsKey(username))
            {
                _users[username] = new User
                {
                    Username = username,
                    EndPoint = endPoint,
                    Status = "Online"
                };

                // Добавляем в группу General по умолчанию
                if (_groups.ContainsKey("General"))
                {
                    _groups["General"].Add(username);
                }

                Console.WriteLine($"Пользователь {username} подключился");

                // Уведомляем всех о новом пользователе
                BroadcastUserStatus(username, "Online");
                SendUserListToAll();
            }
            else
            {
                // Обновляем endpoint для существующего пользователя
                _users[username].EndPoint = endPoint;
                _users[username].LastActivity = DateTime.Now;
                _users[username].Status = "Online";
            }

            // Отправляем подтверждение регистрации
            SendToUser(username, $"REGISTER_OK|{username}");
        }

        private void HandleMessage(string sender, string type, string content, string target)
        {
            var message = new ChatMessage
            {
                Sender = sender,
                Content = content,
                Timestamp = DateTime.Now,
                Type = (MessageType)Enum.Parse(typeof(MessageType), type),
                Target = target
            };

            // Добавляем в историю
            _messageHistory.Add(message);
            if (_messageHistory.Count > _maxHistory)
            {
                _messageHistory.RemoveAt(0);
            }

            switch (message.Type)
            {
                case MessageType.Public:
                    BroadcastMessage(message);
                    break;
                case MessageType.Private:
                    SendPrivateMessage(message);
                    break;
                case MessageType.Group:
                    SendGroupMessage(message);
                    break;
                case MessageType.Broadcast:
                    BroadcastToAll(message);
                    break;
            }

            Console.WriteLine($"[{message.Timestamp}] {sender} -> {type}: {content}");
        }

        private void BroadcastMessage(ChatMessage message)
        {
            foreach (var user in _users.Values)
            {
                if (user.Username != message.Sender &&
                    !IsBlacklisted(user.Username, message.Sender))
                {
                    SendToUser(user.Username,
                        $"MESSAGE|{message.Sender}|{message.Type}|{message.Content}|Public");
                }
            }
        }

        private void SendPrivateMessage(ChatMessage message)
        {
            if (_users.ContainsKey(message.Target) &&
                !IsBlacklisted(message.Target, message.Sender))
            {
                SendToUser(message.Target,
                    $"MESSAGE|{message.Sender}|{message.Type}|{message.Content}|Private");
            }
        }

        private void SendGroupMessage(ChatMessage message)
        {
            if (_groups.ContainsKey(message.Target))
            {
                foreach (var username in _groups[message.Target])
                {
                    if (username != message.Sender &&
                        _users.ContainsKey(username) &&
                        !IsBlacklisted(username, message.Sender))
                    {
                        SendToUser(username,
                            $"MESSAGE|{message.Sender}|{message.Type}|{message.Content}|{message.Target}");
                    }
                }
            }
        }

        private void BroadcastToAll(ChatMessage message)
        {
            foreach (var user in _users.Values)
            {
                if (!IsBlacklisted(user.Username, message.Sender))
                {
                    SendToUser(user.Username,
                        $"MESSAGE|{message.Sender}|{message.Type}|{message.Content}|Broadcast");
                }
            }
        }

        private void UpdateUserStatus(string username, string status)
        {
            if (_users.ContainsKey(username))
            {
                _users[username].Status = status;
                _users[username].LastActivity = DateTime.Now;

                BroadcastUserStatus(username, status);
            }
        }

        private void BroadcastUserStatus(string username, string status)
        {
            var statusMessage = $"STATUS_UPDATE|{username}|{status}";
            foreach (var user in _users.Values)
            {
                if (user.Username != username)
                {
                    SendToUser(user.Username, statusMessage);
                }
            }
        }

        private void AddToBlacklist(string username, string blockedUser)
        {
            if (!_blacklists.ContainsKey(username))
            {
                _blacklists[username] = new List<string>();
            }

            if (!_blacklists[username].Contains(blockedUser))
            {
                _blacklists[username].Add(blockedUser);
                SendToUser(username, $"BLACKLIST_UPDATED|{blockedUser}|added");
            }
        }

        private void RemoveFromBlacklist(string username, string unblockedUser)
        {
            if (_blacklists.ContainsKey(username))
            {
                _blacklists[username].Remove(unblockedUser);
                SendToUser(username, $"BLACKLIST_UPDATED|{unblockedUser}|removed");
            }
        }

        private bool IsBlacklisted(string username, string sender)
        {
            return _blacklists.ContainsKey(username) &&
                   _blacklists[username].Contains(sender);
        }

        private void SendUserList(string username)
        {
            var userList = string.Join(",", _users.Values
                .Select(u => $"{u.Username}:{u.Status}"));
            SendToUser(username, $"USER_LIST|{userList}");
        }

        private void SendUserListToAll()
        {
            var userList = string.Join(",", _users.Values
                .Select(u => $"{u.Username}:{u.Status}"));

            foreach (var user in _users.Values)
            {
                SendToUser(user.Username, $"USER_LIST|{userList}");
            }
        }

        private void SendMessageHistory(string username)
        {
            var recentMessages = _messageHistory
                .Where(m => m.Type == MessageType.Public ||
                           (m.Type == MessageType.Private &&
                            (m.Sender == username || m.Target == username)) ||
                           (m.Type == MessageType.Group &&
                            _groups.ContainsKey(m.Target) &&
                            _groups[m.Target].Contains(username)))
                .Take(50)
                .Select(m => $"{m.Timestamp}|{m.Sender}|{m.Type}|{m.Content}|{m.Target}");

            var history = string.Join(";", recentMessages);
            SendToUser(username, $"HISTORY|{history}");
        }

        private void JoinGroup(string username, string groupName)
        {
            if (_groups.ContainsKey(groupName) &&
                !_groups[groupName].Contains(username))
            {
                _groups[groupName].Add(username);
                SendToUser(username, $"GROUP_JOINED|{groupName}");
            }
        }

        private void LeaveGroup(string username, string groupName)
        {
            if (_groups.ContainsKey(groupName))
            {
                _groups[groupName].Remove(username);
                SendToUser(username, $"GROUP_LEFT|{groupName}");
            }
        }

        private void CreateGroup(string username, string groupName)
        {
            if (!_groups.ContainsKey(groupName))
            {
                _groups[groupName] = new List<string> { username };
                SendToUser(username, $"GROUP_CREATED|{groupName}");
            }
        }

        private void SendToUser(string username, string message)
        {
            if (_users.ContainsKey(username))
            {
                byte[] data = Encoding.UTF8.GetBytes(message);
                _udpServer.Send(data, data.Length, _users[username].EndPoint);
            }
        }

        private void CleanupInactiveUsers()
        {
            while (true)
            {
                Thread.Sleep(60000); // Каждую минуту

                var inactiveUsers = _users
                    .Where(u => (DateTime.Now - u.Value.LastActivity).TotalMinutes > 30) 
                    .ToList();

                foreach (var user in inactiveUsers)
                {
                    Console.WriteLine($"Пользователь {user.Key} отключен по таймауту(30м)");
                    _users.Remove(user.Key);

                    // Удаляем из всех групп
                    foreach (var group in _groups.Values)
                    {
                        group.Remove(user.Key);
                    }

                    // Уведомляем остальных
                    BroadcastUserStatus(user.Key, "Offline");
                }

                if (inactiveUsers.Any())
                {
                    SendUserListToAll();
                }
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "UDP Chat Server";
            Server server = new Server();
            server.Start();
        }
    }
}