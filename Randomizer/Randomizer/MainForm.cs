using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RandomiserForSoftMall
{
    public partial class MainForm : Form
    {
        Random random = new Random();
        int lastRollNum;
        public MainForm()
        {
            InitializeComponent();
            LotteryPanel.Hide();
            MakeRounded(RandomiserNumbersText);
            MakeRounded(TextListLottery,30);
            MakeRounded(TextLottery,30);
            MakeRounded(HistoryLotteryText, 30);
            RandomRollButton.Focus();
        }

        private void ButtonMainMenu_Click(object sender, EventArgs e)
        {
            LotteryPanel.Hide();
            MainPanel.Show();
        }

        private void ButtonLotteryMenu_Click(object sender, EventArgs e)
        {
            LotteryPanel.Show();
        }

        void MakeRounded(Control obj, int cornerRadius = 45)
        {
            GraphicsPath path = new GraphicsPath();
            path.AddArc(0, 0, cornerRadius, cornerRadius, 180, 90); // Левый верхний
            path.AddArc(obj.Width - cornerRadius, 0, cornerRadius, cornerRadius, 270, 90); // Правый верхний
            path.AddArc(obj.Width - cornerRadius, obj.Height - cornerRadius, cornerRadius, cornerRadius, 0, 90); // Правый нижний
            path.AddArc(0, obj.Height - cornerRadius, cornerRadius, cornerRadius, 90, 90); // Левый нижний
            path.CloseAllFigures();

            obj.Region = new Region(path);
        }

        private async void RandomRollButton_Click(object sender, EventArgs e)
        {
            if (int.TryParse(OtInput.Text, out int min) && int.TryParse(DoInput.Text, out int max))
            {
                if (min > max)
                {
                    (min, max) = (max, min);
                    OtInput.Text = min.ToString();
                    DoInput.Text = max.ToString();
                }

                int target = random.Next(min, max + 1);
                int start = lastRollNum;

                for (int i = 0; i <= 60; i++)
                {
                    float progress = i / 60f;
                    float smoothProgress = progress * progress * (3 - 2 * progress); // Кубическая интерполяция

                    int current = start + (int)((target - start) * smoothProgress);
                    RandomNum.Text = current.ToString();
                    RandomNum.Update();

                    await Task.Delay(10);
                }

                RandomNum.Text = target.ToString();
                lastRollNum = target;
                HistoryList.Items.Insert(0, $"{target.ToString()} ({DateTime.Now:HH:mm:ss})");
            }
            else
            {
                RandomNum.Text = "Введите число!";
            }
        }

        private void ClearHistoryButton_Click(object sender, EventArgs e)
        {
            HistoryList.Items.Clear();
        }

        private void AddToLotteryButton_Click(object sender, EventArgs e)
        {
            if(LotteryInput.TextLength != 0)
            {
                LotteryList.Items.Insert(0,LotteryInput.Text);
                LotteryInput.Clear();
                LotteryInput.Focus();
            }
        }

        private void LotteryInput_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Enter)
            {
                if(LotteryInput.TextLength != 0)
                {
                    LotteryList.Items.Insert(0,LotteryInput.Text);
                    LotteryInput.Clear();
                    LotteryInput.Focus();
                }
            }
        }

        private void ClearListLotteryButton_Click(object sender, EventArgs e)
        {
            LotteryList.Items.Clear();
        }

        private void ButtonRandomRollLottery_Click(object sender, EventArgs e)
        {
            if (LotteryList.Items.Count == 0)
            {
                TextWhoWin.Text = "???";
                return;
            }
            if (UniqValue.Checked)
            {
                List<string> available = new List<string>();
                foreach (string participant in LotteryList.Items)
                    available.Add(participant);

                foreach (string pastWinner in HistoryLotteryList.Items)
                    available.Remove(pastWinner.ToString());

                if (available.Count == 0)
                {
                    MessageBox.Show("Все участники уже выиграли!",
                                  "Больше нет участников");
                    return;
                }

                string winner = available[random.Next(0, available.Count)];
                TextWhoWin.Text = winner;
                HistoryLotteryList.Items.Insert(0, winner);
            }
            else
            {
                string winner = LotteryList.Items[random.Next(0, LotteryList.Items.Count)].ToString();
                TextWhoWin.Text = winner;
                HistoryLotteryList.Items.Insert(0, winner);
            }
        }

        private void ClearHistoryLotteryButton_Click(object sender, EventArgs e)
        {
            HistoryLotteryList.Items.Clear();
        }

        private void UniqValue_CheckedChanged(object sender, EventArgs e)
        {
            HistoryLotteryList.Items.Clear();
        }

        private void LotteryList_DoubleClick(object sender, EventArgs e)
        {
            if(LotteryList.SelectedIndex >= 0)
            {
                DialogResult res = MessageBox.Show($"Вы хотите удалить из списка \"{LotteryList.SelectedItem.ToString()}\"?",
                    "Удаление из списка",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);
                if(res == DialogResult.Yes)
                {
                    LotteryList.Items.RemoveAt(LotteryList.SelectedIndex);
                }
            }
        }
    }
}
