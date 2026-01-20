namespace UdpChatForms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        private Panel connectionPanel;
        private Panel chatPanel;

        // Панель подключения
        private TextBox usernameTextBox;
        private TextBox serverIpTextBox;
        private TextBox serverPortTextBox;
        private Button connectButton;
        private Label label1;
        private Label label2;
        private Label label3;

        // Панель чата
        private RichTextBox chatRichTextBox;
        private TextBox messageTextBox;
        private Button sendButton;
        private ListBox usersListBox;

        // Элементы управления
        private CheckBox privateCheckBox;
        private TextBox privateUserTextBox;
        private CheckBox groupCheckBox;
        private TextBox groupTextBox;
        private CheckBox broadcastCheckBox;

        // Кнопки
        private Button blacklistButton;
        private Button getUsersButton;
        private Button historyButton;
        private Button joinGroupButton;
        private Button createGroupButton;

        // Статус
        private ComboBox statusComboBox;
        private Label label4;
        private Label label5;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.connectionPanel = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.connectButton = new System.Windows.Forms.Button();
            this.serverPortTextBox = new System.Windows.Forms.TextBox();
            this.serverIpTextBox = new System.Windows.Forms.TextBox();
            this.usernameTextBox = new System.Windows.Forms.TextBox();
            this.chatPanel = new System.Windows.Forms.Panel();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.statusComboBox = new System.Windows.Forms.ComboBox();
            this.createGroupButton = new System.Windows.Forms.Button();
            this.joinGroupButton = new System.Windows.Forms.Button();
            this.historyButton = new System.Windows.Forms.Button();
            this.getUsersButton = new System.Windows.Forms.Button();
            this.blacklistButton = new System.Windows.Forms.Button();
            this.usersListBox = new System.Windows.Forms.ListBox();
            this.sendButton = new System.Windows.Forms.Button();
            this.messageTextBox = new System.Windows.Forms.TextBox();
            this.chatRichTextBox = new System.Windows.Forms.RichTextBox();
            this.broadcastCheckBox = new System.Windows.Forms.CheckBox();
            this.groupTextBox = new System.Windows.Forms.TextBox();
            this.groupCheckBox = new System.Windows.Forms.CheckBox();
            this.privateUserTextBox = new System.Windows.Forms.TextBox();
            this.privateCheckBox = new System.Windows.Forms.CheckBox();
            this.connectionPanel.SuspendLayout();
            this.chatPanel.SuspendLayout();
            this.SuspendLayout();

            // connectionPanel
            this.connectionPanel.Controls.Add(this.label3);
            this.connectionPanel.Controls.Add(this.label2);
            this.connectionPanel.Controls.Add(this.label1);
            this.connectionPanel.Controls.Add(this.connectButton);
            this.connectionPanel.Controls.Add(this.serverPortTextBox);
            this.connectionPanel.Controls.Add(this.serverIpTextBox);
            this.connectionPanel.Controls.Add(this.usernameTextBox);
            this.connectionPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.connectionPanel.Location = new System.Drawing.Point(0, 0);
            this.connectionPanel.Name = "connectionPanel";
            this.connectionPanel.Size = new System.Drawing.Size(784, 561);
            this.connectionPanel.TabIndex = 0;

            // label1
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(250, 150);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(103, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Имя пользователя:";

            // usernameTextBox
            this.usernameTextBox.Location = new System.Drawing.Point(359, 147);
            this.usernameTextBox.Name = "usernameTextBox";
            this.usernameTextBox.Size = new System.Drawing.Size(150, 20);
            this.usernameTextBox.TabIndex = 1;

            // label2
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(250, 180);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(54, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "IP сервера:";

            // serverIpTextBox
            this.serverIpTextBox.Location = new System.Drawing.Point(359, 177);
            this.serverIpTextBox.Name = "serverIpTextBox";
            this.serverIpTextBox.Text = "127.0.0.1";
            this.serverIpTextBox.Size = new System.Drawing.Size(150, 20);
            this.serverIpTextBox.TabIndex = 3;

            // label3
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(250, 210);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(69, 13);
            this.label3.TabIndex = 4;
            this.label3.Text = "Порт сервера:";

            // serverPortTextBox
            this.serverPortTextBox.Location = new System.Drawing.Point(359, 207);
            this.serverPortTextBox.Name = "serverPortTextBox";
            this.serverPortTextBox.Text = "12345";
            this.serverPortTextBox.Size = new System.Drawing.Size(150, 20);
            this.serverPortTextBox.TabIndex = 5;

            // connectButton
            this.connectButton.Location = new System.Drawing.Point(359, 240);
            this.connectButton.Name = "connectButton";
            this.connectButton.Size = new System.Drawing.Size(150, 30);
            this.connectButton.TabIndex = 6;
            this.connectButton.Text = "Подключиться";
            this.connectButton.UseVisualStyleBackColor = true;
            this.connectButton.Click += new System.EventHandler(this.connectButton_Click);

            // chatPanel
            this.chatPanel.Controls.Add(this.label5);
            this.chatPanel.Controls.Add(this.label4);
            this.chatPanel.Controls.Add(this.statusComboBox);
            this.chatPanel.Controls.Add(this.createGroupButton);
            this.chatPanel.Controls.Add(this.joinGroupButton);
            this.chatPanel.Controls.Add(this.historyButton);
            this.chatPanel.Controls.Add(this.getUsersButton);
            this.chatPanel.Controls.Add(this.blacklistButton);
            this.chatPanel.Controls.Add(this.usersListBox);
            this.chatPanel.Controls.Add(this.sendButton);
            this.chatPanel.Controls.Add(this.messageTextBox);
            this.chatPanel.Controls.Add(this.chatRichTextBox);
            this.chatPanel.Controls.Add(this.broadcastCheckBox);
            this.chatPanel.Controls.Add(this.groupTextBox);
            this.chatPanel.Controls.Add(this.groupCheckBox);
            this.chatPanel.Controls.Add(this.privateUserTextBox);
            this.chatPanel.Controls.Add(this.privateCheckBox);
            this.chatPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chatPanel.Location = new System.Drawing.Point(0, 0);
            this.chatPanel.Name = "chatPanel";
            this.chatPanel.Size = new System.Drawing.Size(784, 561);
            this.chatPanel.TabIndex = 1;

            // chatRichTextBox
            this.chatRichTextBox.Location = new System.Drawing.Point(12, 12);
            this.chatRichTextBox.Name = "chatRichTextBox";
            this.chatRichTextBox.ReadOnly = true;
            this.chatRichTextBox.Size = new System.Drawing.Size(560, 400);
            this.chatRichTextBox.TabIndex = 0;
            this.chatRichTextBox.Text = "";

            // messageTextBox
            this.messageTextBox.Location = new System.Drawing.Point(12, 420);
            this.messageTextBox.Name = "messageTextBox";
            this.messageTextBox.Size = new System.Drawing.Size(460, 20);
            this.messageTextBox.TabIndex = 1;
            this.messageTextBox.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.messageTextBox_KeyPress);

            // sendButton
            this.sendButton.Location = new System.Drawing.Point(478, 418);
            this.sendButton.Name = "sendButton";
            this.sendButton.Size = new System.Drawing.Size(94, 23);
            this.sendButton.TabIndex = 2;
            this.sendButton.Text = "Отправить";
            this.sendButton.UseVisualStyleBackColor = true;
            this.sendButton.Click += new System.EventHandler(this.sendButton_Click);

            // usersListBox
            this.usersListBox.FormattingEnabled = true;
            this.usersListBox.Location = new System.Drawing.Point(580, 12);
            this.usersListBox.Name = "usersListBox";
            this.usersListBox.Size = new System.Drawing.Size(192, 199);
            this.usersListBox.TabIndex = 3;
            this.usersListBox.SelectedIndexChanged += new System.EventHandler(this.usersListBox_SelectedIndexChanged);

            // privateCheckBox
            this.privateCheckBox.AutoSize = true;
            this.privateCheckBox.Location = new System.Drawing.Point(12, 450);
            this.privateCheckBox.Name = "privateCheckBox";
            this.privateCheckBox.Size = new System.Drawing.Size(79, 17);
            this.privateCheckBox.TabIndex = 4;
            this.privateCheckBox.Text = "Приватное";
            this.privateCheckBox.UseVisualStyleBackColor = true;
            this.privateCheckBox.CheckedChanged += new System.EventHandler(this.privateCheckBox_CheckedChanged);

            // privateUserTextBox
            this.privateUserTextBox.Enabled = false;
            this.privateUserTextBox.Location = new System.Drawing.Point(97, 448);
            this.privateUserTextBox.Name = "privateUserTextBox";
            this.privateUserTextBox.Size = new System.Drawing.Size(100, 20);
            this.privateUserTextBox.TabIndex = 5;

            // groupCheckBox
            this.groupCheckBox.AutoSize = true;
            this.groupCheckBox.Location = new System.Drawing.Point(12, 470);
            this.groupCheckBox.Name = "groupCheckBox";
            this.groupCheckBox.Size = new System.Drawing.Size(63, 17);
            this.groupCheckBox.TabIndex = 6;
            this.groupCheckBox.Text = "Группа";
            this.groupCheckBox.UseVisualStyleBackColor = true;
            this.groupCheckBox.CheckedChanged += new System.EventHandler(this.groupCheckBox_CheckedChanged);

            // groupTextBox
            this.groupTextBox.Enabled = false;
            this.groupTextBox.Location = new System.Drawing.Point(97, 468);
            this.groupTextBox.Name = "groupTextBox";
            this.groupTextBox.Size = new System.Drawing.Size(100, 20);
            this.groupTextBox.TabIndex = 7;

            // broadcastCheckBox
            this.broadcastCheckBox.AutoSize = true;
            this.broadcastCheckBox.Location = new System.Drawing.Point(12, 490);
            this.broadcastCheckBox.Name = "broadcastCheckBox";
            this.broadcastCheckBox.Size = new System.Drawing.Size(90, 17);
            this.broadcastCheckBox.TabIndex = 8;
            this.broadcastCheckBox.Text = "Всем (broadcast)";
            this.broadcastCheckBox.UseVisualStyleBackColor = true;
            this.broadcastCheckBox.CheckedChanged += new System.EventHandler(this.broadcastCheckBox_CheckedChanged);

            // blacklistButton
            this.blacklistButton.Location = new System.Drawing.Point(580, 220);
            this.blacklistButton.Name = "blacklistButton";
            this.blacklistButton.Size = new System.Drawing.Size(192, 30);
            this.blacklistButton.TabIndex = 9;
            this.blacklistButton.Text = "Добавить в черный список";
            this.blacklistButton.UseVisualStyleBackColor = true;
            this.blacklistButton.Click += new System.EventHandler(this.blacklistButton_Click);

            // getUsersButton
            this.getUsersButton.Location = new System.Drawing.Point(580, 260);
            this.getUsersButton.Name = "getUsersButton";
            this.getUsersButton.Size = new System.Drawing.Size(192, 30);
            this.getUsersButton.TabIndex = 10;
            this.getUsersButton.Text = "Обновить список";
            this.getUsersButton.UseVisualStyleBackColor = true;
            this.getUsersButton.Click += new System.EventHandler(this.getUsersButton_Click);

            // historyButton
            this.historyButton.Location = new System.Drawing.Point(580, 300);
            this.historyButton.Name = "historyButton";
            this.historyButton.Size = new System.Drawing.Size(192, 30);
            this.historyButton.TabIndex = 11;
            this.historyButton.Text = "История";
            this.historyButton.UseVisualStyleBackColor = true;
            this.historyButton.Click += new System.EventHandler(this.historyButton_Click);

            // joinGroupButton
            this.joinGroupButton.Location = new System.Drawing.Point(580, 340);
            this.joinGroupButton.Name = "joinGroupButton";
            this.joinGroupButton.Size = new System.Drawing.Size(94, 30);
            this.joinGroupButton.TabIndex = 12;
            this.joinGroupButton.Text = "В группу";
            this.joinGroupButton.UseVisualStyleBackColor = true;
            this.joinGroupButton.Click += new System.EventHandler(this.joinGroupButton_Click);

            // createGroupButton
            this.createGroupButton.Location = new System.Drawing.Point(678, 340);
            this.createGroupButton.Name = "createGroupButton";
            this.createGroupButton.Size = new System.Drawing.Size(94, 30);
            this.createGroupButton.TabIndex = 13;
            this.createGroupButton.Text = "Создать группу";
            this.createGroupButton.UseVisualStyleBackColor = true;
            this.createGroupButton.Click += new System.EventHandler(this.createGroupButton_Click);

            // statusComboBox
            this.statusComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.statusComboBox.FormattingEnabled = true;
            this.statusComboBox.Items.AddRange(new object[] {
            "Online",
            "Away",
            "Busy",
            "Offline"});
            this.statusComboBox.Location = new System.Drawing.Point(580, 380);
            this.statusComboBox.Name = "statusComboBox";
            this.statusComboBox.Size = new System.Drawing.Size(192, 21);
            this.statusComboBox.TabIndex = 14;
            this.statusComboBox.SelectedIndexChanged += new System.EventHandler(this.statusComboBox_SelectedIndexChanged);

            // label4
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(580, 364);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(44, 13);
            this.label4.TabIndex = 15;
            this.label4.Text = "Статус:";

            // label5
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label5.Location = new System.Drawing.Point(580, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(127, 13);
            this.label5.TabIndex = 16;
            this.label5.Text = "Пользователи онлайн";

            // MainForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(784, 561);
            this.Controls.Add(this.connectionPanel);
            this.Controls.Add(this.chatPanel);
            this.Name = "MainForm";
            this.Text = "UDP Chat";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.OnFormClosing);
            this.connectionPanel.ResumeLayout(false);
            this.connectionPanel.PerformLayout();
            this.chatPanel.ResumeLayout(false);
            this.chatPanel.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion
    }
}