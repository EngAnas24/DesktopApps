using System;
using System.Drawing;
using System.Windows.Forms;

namespace XOGame
{
    public enum enPlayRoles { Player1, Player2 }

    public partial class XOGame : Form
    {
        private enPlayRoles _currentRole;
        private Button[,] _buttons;
        private int _moveCount = 0;

        public XOGame()
        {
            InitializeComponent();
            InitializeGameGrid();
            ResetGame();
        }

        // ربط الأزرار الموجودة في الواجهة بالمصفوفة البرمجية
        private void InitializeGameGrid()
        {
            _buttons = new Button[3, 3] {
                { button1, button2, button3 },
                { button4, button5, button6 },
                { button7, button8, button9 }
            };
        }

        private void button_Click(object sender, EventArgs e)
        {
            Button clickedButton = (Button)sender;

            if (clickedButton.Text != "?") return;

            SetButtonText(clickedButton);
            _moveCount++;

            if (CheckForWinner())
            {
                string winner = (_currentRole == enPlayRoles.Player1) ? "Player 1 (X)" : "Player 2 (O)";
                ShowWinnerMessage(winner);
                DisableButtons();
            }
            else if (_moveCount == 9)
            {
                ShowDrawMessage();
            }
            else
            {
                ChangePlayer();
            }
        }

        public void SetButtonText(Button button)
        {
            if (_currentRole == enPlayRoles.Player1)
            {
                button.Text = "X";
                button.ForeColor = Color.Black;
            }
            else
            {
                button.Text = "O";
                button.ForeColor = Color.Blue;
            }
        }

        public void ChangePlayer()
        {
            _currentRole = (_currentRole == enPlayRoles.Player1) ? enPlayRoles.Player2 : enPlayRoles.Player1;
        }

        public bool CheckForWinner()
        {
            for (int i = 0; i < 3; i++)
            {                               
                if (_buttons[i, 0].Text != "?" && _buttons[i, 0].Text == _buttons[i, 1].Text && _buttons[i, 1].Text == _buttons[i, 2].Text)
                    return true;            
                                            
                if (_buttons[0, i].Text != "?" && _buttons[0, i].Text == _buttons[1, i].Text && _buttons[1, i].Text == _buttons[2, i].Text)
                    return true;            
            }
                                       
            if (_buttons[0, 0].Text != "?" && _buttons[0, 0].Text == _buttons[1, 1].Text && _buttons[1, 1].Text == _buttons[2, 2].Text)
                return true;          
                                      
            if (_buttons[0, 2].Text != "?" && _buttons[0, 2].Text == _buttons[1, 1].Text && _buttons[1, 1].Text == _buttons[2, 0].Text)
                return true;            

            return false;
        }

        public void ResetGame()
        {
            _currentRole = enPlayRoles.Player1;
            _moveCount = 0;
            foreach (Button btn in _buttons)
            {
                btn.Text = "?";
                btn.ForeColor = Color.Red;
                btn.Enabled = true;
                btn.BackColor = Color.FromKnownColor(KnownColor.ControlLight);
            }
        }

        public void DisableButtons()
        {
            foreach (Button btn in _buttons)
                btn.Enabled = false;
        }

        public void ShowWinnerMessage(string winner) => MessageBox.Show($"{winner} wins!", "Game Over");

        public void ShowDrawMessage() => MessageBox.Show("It's a draw!", "Game Over");

        private void btnReset_Click(object sender, EventArgs e) 
        {
            ResetGame();
        }
    }
}