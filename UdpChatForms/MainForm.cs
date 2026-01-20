using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.VisualBasic;

namespace UdpChatForms
{
    public partial class MainForm : Form
    {
        private ChatClient? _chatClient;
        private string? _username;
        private bool _isConnected = false;

        public MainForm()
        {
            InitializeComponent();
            InitializeForm();
        }

        private void InitializeForm()
        {
            this.Text = "UDP Chat";
            this.Size = new Size(800, 600);
            chatPanel.Visible = false;
        }

        private void connectButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(usernameTextBox.Text))
            {
                MessageBox.Show("Введите имя пользователя", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _username = usernameTextBox.Text;

            try
            {
                string serverIp = serverIpTextBox.Text;
                int serverPort = int.Parse(serverPortTextBox.Text);

                _chatClient = new ChatClient(serverIp, serverPort, _username);
                _chatClient.MessageReceived += OnMessageReceived;
                _chatClient.UserListUpdated += OnUserListUpdated;
                _chatClient.StatusUpdated += OnStatusUpdated;
                _chatClient.Connect();

                _isConnected = true;

                connectionPanel.Visible = false;
                chatPanel.Visible = true;

                AddSystemMessage("Подключено к серверу");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка подключения: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void sendButton_Click(object sender, EventArgs e)
        {
            if (!_isConnected || string.IsNullOrWhiteSpace(messageTextBox.Text) || _chatClient == null)
                return;

            string message = messageTextBox.Text;

            if (privateCheckBox.Checked && !string.IsNullOrWhiteSpace(privateUserTextBox.Text))
            {
                _chatClient.SendPrivateMessage(message, privateUserTextBox.Text);
                AddMessage($"Вы -> {privateUserTextBox.Text}: {message}", Color.DarkBlue);
            }
            else if (groupCheckBox.Checked && !string.IsNullOrWhiteSpace(groupTextBox.Text))
            {
                _chatClient.SendGroupMessage(message, groupTextBox.Text);
                AddMessage($"Вы [Группа {groupTextBox.Text}]: {message}", Color.DarkGreen);
            }
            else if (broadcastCheckBox.Checked)
            {
                _chatClient.SendBroadcastMessage(message);
                AddMessage($"Вы [Всем]: {message}", Color.DarkOrange);
            }
            else
            {
                _chatClient.SendPublicMessage(message);
                AddMessage($"Вы: {message}", Color.Black);
            }

            messageTextBox.Clear();
            messageTextBox.Focus();
        }

        private void OnMessageReceived(string sender, string message, string type, string target)
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new Action(() => OnMessageReceived(sender, message, type, target)));
                return;
            }

            Color color = Color.Black;
            string prefix = "";

            switch (type)
            {
                case "Private":
                    color = Color.DarkBlue;
                    prefix = $"[Лично] ";
                    break;
                case "Group":
                    color = Color.DarkGreen;
                    prefix = $"[Группа {target}] ";
                    break;
                case "Broadcast":
                    color = Color.DarkOrange;
                    prefix = $"[Всем] ";
                    break;
            }

            AddMessage($"{prefix}{sender}: {message}", color);
        }

        private void OnUserListUpdated(List<string> users)
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new Action(() => OnUserListUpdated(users)));
                return;
            }

            usersListBox.Items.Clear();
            foreach (var user in users)
            {
                usersListBox.Items.Add(user);
            }
        }

        private void OnStatusUpdated(string user, string status)
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new Action(() => OnStatusUpdated(user, status)));
                return;
            }

            AddSystemMessage($"{user} теперь {status}");
        }

        private void AddMessage(string message, Color color)
        {
            chatRichTextBox.SelectionStart = chatRichTextBox.TextLength;
            chatRichTextBox.SelectionLength = 0;
            chatRichTextBox.SelectionColor = color;
            chatRichTextBox.AppendText($"[{DateTime.Now:HH:mm:ss}] {message}\n");
            chatRichTextBox.SelectionColor = chatRichTextBox.ForeColor;
            chatRichTextBox.ScrollToCaret();
        }

        private void AddSystemMessage(string message)
        {
            AddMessage($"[СИСТЕМА] {message}", Color.Gray);
        }

        private void messageTextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter && !string.IsNullOrWhiteSpace(messageTextBox.Text))
            {
                sendButton.PerformClick();
                e.Handled = true;
            }
        }

        private void usersListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (usersListBox.SelectedItem != null)
            {
                privateUserTextBox.Text = usersListBox.SelectedItem.ToString();
                privateCheckBox.Checked = true;
            }
        }

        private void privateCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            privateUserTextBox.Enabled = privateCheckBox.Checked;
            if (privateCheckBox.Checked)
            {
                groupCheckBox.Checked = false;
                broadcastCheckBox.Checked = false;
            }
        }

        private void groupCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            groupTextBox.Enabled = groupCheckBox.Checked;
            if (groupCheckBox.Checked)
            {
                privateCheckBox.Checked = false;
                broadcastCheckBox.Checked = false;
            }
        }

        private void broadcastCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            if (broadcastCheckBox.Checked)
            {
                privateCheckBox.Checked = false;
                groupCheckBox.Checked = false;
            }
        }

        private void statusComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isConnected && statusComboBox.SelectedItem != null && _chatClient != null)
            {
                _chatClient.UpdateStatus(statusComboBox.SelectedItem.ToString() ?? "Online");
            }
        }

        private void blacklistButton_Click(object sender, EventArgs e)
        {
            if (usersListBox.SelectedItem != null && _chatClient != null)
            {
                string selectedUser = usersListBox.SelectedItem.ToString() ?? "";
                _chatClient.AddToBlacklist(selectedUser);
                AddSystemMessage($"{selectedUser} добавлен в черный список");
            }
        }

        private void getUsersButton_Click(object sender, EventArgs e)
        {
            _chatClient?.RequestUserList();
        }

        private void historyButton_Click(object sender, EventArgs e)
        {
            _chatClient?.RequestHistory();
        }

        private void joinGroupButton_Click(object sender, EventArgs e)
        {
            string groupName = Interaction.InputBox(
                "Введите название группы:", "Присоединиться к группе", "General");

            if (!string.IsNullOrWhiteSpace(groupName))
            {
                _chatClient?.JoinGroup(groupName);
            }
        }

        private void createGroupButton_Click(object sender, EventArgs e)
        {
            string groupName = Interaction.InputBox(
                "Введите название группы:", "Создать группу", "");

            if (!string.IsNullOrWhiteSpace(groupName))
            {
                _chatClient?.CreateGroup(groupName);
            }
        }

        private void OnFormClosing(object sender, FormClosingEventArgs e)
        {
            if (_isConnected)
            {
                _chatClient?.Disconnect();
            }
        }
    }
}