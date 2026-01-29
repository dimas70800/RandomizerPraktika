namespace RandomiserForSoftMall
{
    partial class MainForm
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.Handler = new System.Windows.Forms.Panel();
            this.TextMenu = new System.Windows.Forms.Label();
            this.MenuPanel = new System.Windows.Forms.Panel();
            this.ButtonLotteryMenu = new System.Windows.Forms.Label();
            this.ButtonMainMenu = new System.Windows.Forms.Label();
            this.MainPanel = new System.Windows.Forms.Panel();
            this.LotteryPanel = new System.Windows.Forms.Panel();
            this.UniqValue = new System.Windows.Forms.CheckBox();
            this.ClearHistoryLotteryButton = new System.Windows.Forms.Button();
            this.ButtonRandomRollLottery = new System.Windows.Forms.Button();
            this.HistoryLotteryList = new System.Windows.Forms.ListBox();
            this.HistoryLotteryText = new System.Windows.Forms.Label();
            this.ClearListLotteryButton = new System.Windows.Forms.Button();
            this.TextWhoWin = new System.Windows.Forms.Label();
            this.TextLottery = new System.Windows.Forms.Label();
            this.TextListLottery = new System.Windows.Forms.Label();
            this.AddToLotteryButton = new System.Windows.Forms.Button();
            this.LotteryInput = new System.Windows.Forms.TextBox();
            this.LotteryList = new System.Windows.Forms.ListBox();
            this.HistoryText = new System.Windows.Forms.Label();
            this.HistoryList = new System.Windows.Forms.ListBox();
            this.RandomRollButton = new System.Windows.Forms.Button();
            this.DoText = new System.Windows.Forms.Label();
            this.DoInput = new System.Windows.Forms.TextBox();
            this.OtText = new System.Windows.Forms.Label();
            this.OtInput = new System.Windows.Forms.TextBox();
            this.RandomiserNumbersText = new System.Windows.Forms.Label();
            this.RandomNum = new System.Windows.Forms.Label();
            this.ClearHistoryButton = new System.Windows.Forms.Button();
            this.Handler.SuspendLayout();
            this.MenuPanel.SuspendLayout();
            this.MainPanel.SuspendLayout();
            this.LotteryPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // Handler
            // 
            this.Handler.BackColor = System.Drawing.Color.Maroon;
            this.Handler.Controls.Add(this.TextMenu);
            this.Handler.Dock = System.Windows.Forms.DockStyle.Top;
            this.Handler.Location = new System.Drawing.Point(0, 0);
            this.Handler.Name = "Handler";
            this.Handler.Size = new System.Drawing.Size(1234, 100);
            this.Handler.TabIndex = 0;
            // 
            // TextMenu
            // 
            this.TextMenu.BackColor = System.Drawing.Color.DarkRed;
            this.TextMenu.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TextMenu.Font = new System.Drawing.Font("Microsoft Sans Serif", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.TextMenu.ForeColor = System.Drawing.SystemColors.Control;
            this.TextMenu.Location = new System.Drawing.Point(0, 0);
            this.TextMenu.Name = "TextMenu";
            this.TextMenu.Size = new System.Drawing.Size(296, 100);
            this.TextMenu.TabIndex = 0;
            this.TextMenu.Text = "Меню";
            this.TextMenu.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.TextMenu.UseMnemonic = false;
            // 
            // MenuPanel
            // 
            this.MenuPanel.BackColor = System.Drawing.Color.Brown;
            this.MenuPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.MenuPanel.Controls.Add(this.ButtonLotteryMenu);
            this.MenuPanel.Controls.Add(this.ButtonMainMenu);
            this.MenuPanel.Dock = System.Windows.Forms.DockStyle.Left;
            this.MenuPanel.Location = new System.Drawing.Point(0, 100);
            this.MenuPanel.Name = "MenuPanel";
            this.MenuPanel.Size = new System.Drawing.Size(296, 661);
            this.MenuPanel.TabIndex = 1;
            // 
            // ButtonLotteryMenu
            // 
            this.ButtonLotteryMenu.BackColor = System.Drawing.Color.IndianRed;
            this.ButtonLotteryMenu.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.ButtonLotteryMenu.ForeColor = System.Drawing.SystemColors.Control;
            this.ButtonLotteryMenu.Location = new System.Drawing.Point(0, 135);
            this.ButtonLotteryMenu.Name = "ButtonLotteryMenu";
            this.ButtonLotteryMenu.Size = new System.Drawing.Size(295, 75);
            this.ButtonLotteryMenu.TabIndex = 1;
            this.ButtonLotteryMenu.Text = "Розыгрыши";
            this.ButtonLotteryMenu.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ButtonLotteryMenu.Click += new System.EventHandler(this.ButtonLotteryMenu_Click);
            // 
            // ButtonMainMenu
            // 
            this.ButtonMainMenu.BackColor = System.Drawing.Color.IndianRed;
            this.ButtonMainMenu.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.ButtonMainMenu.ForeColor = System.Drawing.SystemColors.Control;
            this.ButtonMainMenu.Location = new System.Drawing.Point(0, 30);
            this.ButtonMainMenu.Name = "ButtonMainMenu";
            this.ButtonMainMenu.Size = new System.Drawing.Size(295, 75);
            this.ButtonMainMenu.TabIndex = 0;
            this.ButtonMainMenu.Text = "Главная";
            this.ButtonMainMenu.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ButtonMainMenu.Click += new System.EventHandler(this.ButtonMainMenu_Click);
            // 
            // MainPanel
            // 
            this.MainPanel.BackColor = System.Drawing.Color.LightCoral;
            this.MainPanel.Controls.Add(this.LotteryPanel);
            this.MainPanel.Controls.Add(this.HistoryText);
            this.MainPanel.Controls.Add(this.HistoryList);
            this.MainPanel.Controls.Add(this.RandomRollButton);
            this.MainPanel.Controls.Add(this.DoText);
            this.MainPanel.Controls.Add(this.DoInput);
            this.MainPanel.Controls.Add(this.OtText);
            this.MainPanel.Controls.Add(this.OtInput);
            this.MainPanel.Controls.Add(this.RandomiserNumbersText);
            this.MainPanel.Controls.Add(this.RandomNum);
            this.MainPanel.Controls.Add(this.ClearHistoryButton);
            this.MainPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.MainPanel.Location = new System.Drawing.Point(296, 100);
            this.MainPanel.Name = "MainPanel";
            this.MainPanel.Size = new System.Drawing.Size(938, 661);
            this.MainPanel.TabIndex = 2;
            // 
            // LotteryPanel
            // 
            this.LotteryPanel.Controls.Add(this.UniqValue);
            this.LotteryPanel.Controls.Add(this.ClearHistoryLotteryButton);
            this.LotteryPanel.Controls.Add(this.ButtonRandomRollLottery);
            this.LotteryPanel.Controls.Add(this.HistoryLotteryList);
            this.LotteryPanel.Controls.Add(this.HistoryLotteryText);
            this.LotteryPanel.Controls.Add(this.ClearListLotteryButton);
            this.LotteryPanel.Controls.Add(this.TextWhoWin);
            this.LotteryPanel.Controls.Add(this.TextLottery);
            this.LotteryPanel.Controls.Add(this.TextListLottery);
            this.LotteryPanel.Controls.Add(this.AddToLotteryButton);
            this.LotteryPanel.Controls.Add(this.LotteryInput);
            this.LotteryPanel.Controls.Add(this.LotteryList);
            this.LotteryPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LotteryPanel.ForeColor = System.Drawing.SystemColors.Control;
            this.LotteryPanel.Location = new System.Drawing.Point(0, 0);
            this.LotteryPanel.Name = "LotteryPanel";
            this.LotteryPanel.Size = new System.Drawing.Size(938, 661);
            this.LotteryPanel.TabIndex = 11;
            // 
            // UniqValue
            // 
            this.UniqValue.AutoSize = true;
            this.UniqValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.UniqValue.Location = new System.Drawing.Point(324, 409);
            this.UniqValue.Name = "UniqValue";
            this.UniqValue.Size = new System.Drawing.Size(277, 24);
            this.UniqValue.TabIndex = 11;
            this.UniqValue.Text = "Только уникальные значения";
            this.UniqValue.UseVisualStyleBackColor = true;
            this.UniqValue.CheckedChanged += new System.EventHandler(this.UniqValue_CheckedChanged);
            // 
            // ClearHistoryLotteryButton
            // 
            this.ClearHistoryLotteryButton.BackColor = System.Drawing.Color.IndianRed;
            this.ClearHistoryLotteryButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.ClearHistoryLotteryButton.Location = new System.Drawing.Point(673, 560);
            this.ClearHistoryLotteryButton.Name = "ClearHistoryLotteryButton";
            this.ClearHistoryLotteryButton.Size = new System.Drawing.Size(228, 28);
            this.ClearHistoryLotteryButton.TabIndex = 10;
            this.ClearHistoryLotteryButton.Text = "Очистить список";
            this.ClearHistoryLotteryButton.UseVisualStyleBackColor = false;
            this.ClearHistoryLotteryButton.Click += new System.EventHandler(this.ClearHistoryLotteryButton_Click);
            // 
            // ButtonRandomRollLottery
            // 
            this.ButtonRandomRollLottery.BackColor = System.Drawing.Color.IndianRed;
            this.ButtonRandomRollLottery.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.ButtonRandomRollLottery.Location = new System.Drawing.Point(309, 327);
            this.ButtonRandomRollLottery.Name = "ButtonRandomRollLottery";
            this.ButtonRandomRollLottery.Size = new System.Drawing.Size(313, 76);
            this.ButtonRandomRollLottery.TabIndex = 9;
            this.ButtonRandomRollLottery.Text = "Крутить";
            this.ButtonRandomRollLottery.UseVisualStyleBackColor = false;
            this.ButtonRandomRollLottery.Click += new System.EventHandler(this.ButtonRandomRollLottery_Click);
            // 
            // HistoryLotteryList
            // 
            this.HistoryLotteryList.BackColor = System.Drawing.Color.IndianRed;
            this.HistoryLotteryList.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.HistoryLotteryList.ForeColor = System.Drawing.SystemColors.Menu;
            this.HistoryLotteryList.FormattingEnabled = true;
            this.HistoryLotteryList.ItemHeight = 20;
            this.HistoryLotteryList.Location = new System.Drawing.Point(673, 110);
            this.HistoryLotteryList.Name = "HistoryLotteryList";
            this.HistoryLotteryList.Size = new System.Drawing.Size(228, 444);
            this.HistoryLotteryList.TabIndex = 8;
            // 
            // HistoryLotteryText
            // 
            this.HistoryLotteryText.BackColor = System.Drawing.Color.IndianRed;
            this.HistoryLotteryText.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.HistoryLotteryText.Location = new System.Drawing.Point(673, 58);
            this.HistoryLotteryText.Name = "HistoryLotteryText";
            this.HistoryLotteryText.Size = new System.Drawing.Size(228, 43);
            this.HistoryLotteryText.TabIndex = 7;
            this.HistoryLotteryText.Text = "Список победитей";
            this.HistoryLotteryText.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // ClearListLotteryButton
            // 
            this.ClearListLotteryButton.BackColor = System.Drawing.Color.IndianRed;
            this.ClearListLotteryButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.ClearListLotteryButton.Location = new System.Drawing.Point(29, 566);
            this.ClearListLotteryButton.Name = "ClearListLotteryButton";
            this.ClearListLotteryButton.Size = new System.Drawing.Size(228, 28);
            this.ClearListLotteryButton.TabIndex = 6;
            this.ClearListLotteryButton.Text = "Очистить список";
            this.ClearListLotteryButton.UseVisualStyleBackColor = false;
            this.ClearListLotteryButton.Click += new System.EventHandler(this.ClearListLotteryButton_Click);
            // 
            // TextWhoWin
            // 
            this.TextWhoWin.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.TextWhoWin.Location = new System.Drawing.Point(273, 160);
            this.TextWhoWin.Name = "TextWhoWin";
            this.TextWhoWin.Size = new System.Drawing.Size(380, 130);
            this.TextWhoWin.TabIndex = 5;
            this.TextWhoWin.Text = "???";
            this.TextWhoWin.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // TextLottery
            // 
            this.TextLottery.BackColor = System.Drawing.Color.IndianRed;
            this.TextLottery.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.TextLottery.Location = new System.Drawing.Point(273, 58);
            this.TextLottery.Name = "TextLottery";
            this.TextLottery.Size = new System.Drawing.Size(380, 43);
            this.TextLottery.TabIndex = 4;
            this.TextLottery.Text = "Розыгрыш";
            this.TextLottery.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // TextListLottery
            // 
            this.TextListLottery.BackColor = System.Drawing.Color.IndianRed;
            this.TextListLottery.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.TextListLottery.Location = new System.Drawing.Point(29, 58);
            this.TextListLottery.Name = "TextListLottery";
            this.TextListLottery.Size = new System.Drawing.Size(228, 43);
            this.TextListLottery.TabIndex = 3;
            this.TextListLottery.Text = "Список для розыгрыша";
            this.TextListLottery.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // AddToLotteryButton
            // 
            this.AddToLotteryButton.BackColor = System.Drawing.Color.LightCoral;
            this.AddToLotteryButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.AddToLotteryButton.Location = new System.Drawing.Point(163, 107);
            this.AddToLotteryButton.Name = "AddToLotteryButton";
            this.AddToLotteryButton.Size = new System.Drawing.Size(94, 26);
            this.AddToLotteryButton.TabIndex = 2;
            this.AddToLotteryButton.Text = "Добавить";
            this.AddToLotteryButton.UseVisualStyleBackColor = false;
            this.AddToLotteryButton.Click += new System.EventHandler(this.AddToLotteryButton_Click);
            // 
            // LotteryInput
            // 
            this.LotteryInput.Location = new System.Drawing.Point(30, 110);
            this.LotteryInput.MaxLength = 100;
            this.LotteryInput.Name = "LotteryInput";
            this.LotteryInput.Size = new System.Drawing.Size(127, 20);
            this.LotteryInput.TabIndex = 1;
            this.LotteryInput.KeyDown += new System.Windows.Forms.KeyEventHandler(this.LotteryInput_KeyDown);
            // 
            // LotteryList
            // 
            this.LotteryList.BackColor = System.Drawing.Color.IndianRed;
            this.LotteryList.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.LotteryList.ForeColor = System.Drawing.SystemColors.Menu;
            this.LotteryList.FormattingEnabled = true;
            this.LotteryList.ItemHeight = 20;
            this.LotteryList.Location = new System.Drawing.Point(29, 136);
            this.LotteryList.Name = "LotteryList";
            this.LotteryList.Size = new System.Drawing.Size(228, 424);
            this.LotteryList.TabIndex = 0;
            this.LotteryList.DoubleClick += new System.EventHandler(this.LotteryList_DoubleClick);
            // 
            // HistoryText
            // 
            this.HistoryText.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.HistoryText.ForeColor = System.Drawing.SystemColors.Control;
            this.HistoryText.Location = new System.Drawing.Point(659, 70);
            this.HistoryText.Name = "HistoryText";
            this.HistoryText.Size = new System.Drawing.Size(187, 36);
            this.HistoryText.TabIndex = 10;
            this.HistoryText.Text = "История выпадений";
            this.HistoryText.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // HistoryList
            // 
            this.HistoryList.BackColor = System.Drawing.Color.IndianRed;
            this.HistoryList.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.HistoryList.ForeColor = System.Drawing.SystemColors.Menu;
            this.HistoryList.FormattingEnabled = true;
            this.HistoryList.ItemHeight = 20;
            this.HistoryList.Location = new System.Drawing.Point(662, 109);
            this.HistoryList.Name = "HistoryList";
            this.HistoryList.SelectionMode = System.Windows.Forms.SelectionMode.None;
            this.HistoryList.Size = new System.Drawing.Size(184, 364);
            this.HistoryList.TabIndex = 9;
            // 
            // RandomRollButton
            // 
            this.RandomRollButton.BackColor = System.Drawing.Color.IndianRed;
            this.RandomRollButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.RandomRollButton.ForeColor = System.Drawing.SystemColors.Control;
            this.RandomRollButton.Location = new System.Drawing.Point(263, 390);
            this.RandomRollButton.Name = "RandomRollButton";
            this.RandomRollButton.Size = new System.Drawing.Size(300, 100);
            this.RandomRollButton.TabIndex = 8;
            this.RandomRollButton.Text = "Крутить";
            this.RandomRollButton.UseVisualStyleBackColor = false;
            this.RandomRollButton.Click += new System.EventHandler(this.RandomRollButton_Click);
            // 
            // DoText
            // 
            this.DoText.AutoSize = true;
            this.DoText.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.DoText.Location = new System.Drawing.Point(456, 327);
            this.DoText.Name = "DoText";
            this.DoText.Size = new System.Drawing.Size(30, 20);
            this.DoText.TabIndex = 7;
            this.DoText.Text = "До";
            // 
            // DoInput
            // 
            this.DoInput.Location = new System.Drawing.Point(492, 327);
            this.DoInput.MaxLength = 9;
            this.DoInput.Name = "DoInput";
            this.DoInput.Size = new System.Drawing.Size(100, 20);
            this.DoInput.TabIndex = 6;
            this.DoInput.Text = "100";
            // 
            // OtText
            // 
            this.OtText.AutoSize = true;
            this.OtText.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.OtText.Location = new System.Drawing.Point(227, 327);
            this.OtText.Name = "OtText";
            this.OtText.Size = new System.Drawing.Size(30, 20);
            this.OtText.TabIndex = 5;
            this.OtText.Text = "От";
            // 
            // OtInput
            // 
            this.OtInput.Location = new System.Drawing.Point(263, 327);
            this.OtInput.MaxLength = 9;
            this.OtInput.Name = "OtInput";
            this.OtInput.Size = new System.Drawing.Size(100, 20);
            this.OtInput.TabIndex = 4;
            this.OtInput.Text = "0";
            // 
            // RandomiserNumbersText
            // 
            this.RandomiserNumbersText.BackColor = System.Drawing.Color.IndianRed;
            this.RandomiserNumbersText.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.RandomiserNumbersText.ForeColor = System.Drawing.SystemColors.Control;
            this.RandomiserNumbersText.Location = new System.Drawing.Point(211, 90);
            this.RandomiserNumbersText.Name = "RandomiserNumbersText";
            this.RandomiserNumbersText.Size = new System.Drawing.Size(400, 70);
            this.RandomiserNumbersText.TabIndex = 3;
            this.RandomiserNumbersText.Text = "Рандомайзер чисел";
            this.RandomiserNumbersText.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // RandomNum
            // 
            this.RandomNum.Font = new System.Drawing.Font("Microsoft Sans Serif", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.RandomNum.ForeColor = System.Drawing.SystemColors.Control;
            this.RandomNum.Location = new System.Drawing.Point(211, 190);
            this.RandomNum.Name = "RandomNum";
            this.RandomNum.Size = new System.Drawing.Size(400, 100);
            this.RandomNum.TabIndex = 2;
            this.RandomNum.Text = "0";
            this.RandomNum.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // ClearHistoryButton
            // 
            this.ClearHistoryButton.BackColor = System.Drawing.Color.LightCoral;
            this.ClearHistoryButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.ClearHistoryButton.ForeColor = System.Drawing.SystemColors.Control;
            this.ClearHistoryButton.Location = new System.Drawing.Point(662, 479);
            this.ClearHistoryButton.Name = "ClearHistoryButton";
            this.ClearHistoryButton.Size = new System.Drawing.Size(184, 28);
            this.ClearHistoryButton.TabIndex = 12;
            this.ClearHistoryButton.Text = "Очистить историю";
            this.ClearHistoryButton.UseVisualStyleBackColor = false;
            this.ClearHistoryButton.Click += new System.EventHandler(this.ClearHistoryButton_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Firebrick;
            this.ClientSize = new System.Drawing.Size(1234, 761);
            this.Controls.Add(this.MainPanel);
            this.Controls.Add(this.MenuPanel);
            this.Controls.Add(this.Handler);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Рандомайзер";
            this.Handler.ResumeLayout(false);
            this.MenuPanel.ResumeLayout(false);
            this.MainPanel.ResumeLayout(false);
            this.MainPanel.PerformLayout();
            this.LotteryPanel.ResumeLayout(false);
            this.LotteryPanel.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel Handler;
        private System.Windows.Forms.Label TextMenu;
        private System.Windows.Forms.Panel MenuPanel;
        private System.Windows.Forms.Label ButtonMainMenu;
        private System.Windows.Forms.Label ButtonLotteryMenu;
        private System.Windows.Forms.Panel MainPanel;
        private System.Windows.Forms.Label RandomiserNumbersText;
        private System.Windows.Forms.Label RandomNum;
        private System.Windows.Forms.TextBox OtInput;
        private System.Windows.Forms.Label OtText;
        private System.Windows.Forms.Label DoText;
        private System.Windows.Forms.TextBox DoInput;
        private System.Windows.Forms.Button RandomRollButton;
        private System.Windows.Forms.ListBox HistoryList;
        private System.Windows.Forms.Label HistoryText;
        private System.Windows.Forms.Panel LotteryPanel;
        private System.Windows.Forms.ListBox LotteryList;
        private System.Windows.Forms.Button ClearHistoryButton;
        private System.Windows.Forms.TextBox LotteryInput;
        private System.Windows.Forms.Button AddToLotteryButton;
        private System.Windows.Forms.Label TextListLottery;
        private System.Windows.Forms.Label TextLottery;
        private System.Windows.Forms.Button ClearListLotteryButton;
        private System.Windows.Forms.Label TextWhoWin;
        private System.Windows.Forms.ListBox HistoryLotteryList;
        private System.Windows.Forms.Label HistoryLotteryText;
        private System.Windows.Forms.Button ButtonRandomRollLottery;
        private System.Windows.Forms.Button ClearHistoryLotteryButton;
        private System.Windows.Forms.CheckBox UniqValue;
    }
}

