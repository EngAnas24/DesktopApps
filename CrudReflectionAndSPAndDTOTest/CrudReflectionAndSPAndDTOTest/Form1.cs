using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Windows.Forms;

namespace CrudReflectionAndSPAndDTOTest
{
    public partial class Form1 : Form
    {
        private readonly UserRepository _userRepository = new UserRepository();
        private int _currentUserId = -1;

        public Form1()
        {
            InitializeComponent();
            this.Load += (s, e) => FillTable();
        }

        private void FillTable()
        {
            dataGridView1.DataSource = _userRepository.GetAllUsers();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var user = new UserDTO
            {
                UserName = txtUserName.Text,
                Password = txtPassword.Text,
                IsActive = chbxIsActive.Checked
            };

            if (_userRepository.AddUser(user))
            {
                MessageBox.Show("تمت الإضافة!");
                FillTable();
            }
        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null) return;

            _currentUserId = (int)dataGridView1.CurrentRow.Cells["UserID"].Value;
            var user = _userRepository.GetUser(_currentUserId);

            if (user != null)
            {
                txtUserName.Text = user.UserName;
                txtPassword.Text = user.Password;
                chbxIsActive.Checked = user.IsActive;
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (_currentUserId == -1) return;

            var user = new UserDTO
            {
                UserID = _currentUserId, // مهم جداً للـ Reflection ليعرف أي صف سيعدل
                UserName = txtUserName.Text,
                Password = txtPassword.Text,
                IsActive = chbxIsActive.Checked
            };

            if (_userRepository.UpdateUser(user))
            {
                MessageBox.Show("تم التعديل!");
                FillTable();
            }
        }

        private void btnDelet_Click(object sender, EventArgs e)
        {
            if (_currentUserId == -1) return;

            if (_userRepository.DeleteUser(_currentUserId))
            {
                MessageBox.Show("تم الحذف!");
                FillTable();
            }
        }

        public void btnClear_Click(object sender, EventArgs e)

        {

            txtUserName.Clear();

            txtPassword.Clear();

            chbxIsActive.Checked = false;

            _currentUserId = -1;

        }

    }
}