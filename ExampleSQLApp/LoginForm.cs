using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ExampleSQLApp
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            UsernameField.Text = "Логин";
            UsernameField.ForeColor = Color.DarkGray;
            PasswordField.Text = "Пароль";
            PasswordField.ForeColor = Color.DarkGray;
            this.PasswordField.AutoSize = false;
            this.PasswordField.Size = new Size(this.PasswordField.Width, this.UsernameField.Height);
        }

        private void CloseButton_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void CloseButton_MouseEnter(object sender, EventArgs e)
        {
            this.CloseButton.ForeColor = Color.DarkRed;
        }

        private void CloseButton_MouseLeave(object sender, EventArgs e)
        {
            this.CloseButton.ForeColor = Color.Gainsboro;
        }

        Point lastPoint;
        private void MainPanel_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                this.Left += e.X - lastPoint.X;
                this.Top += e.Y - lastPoint.Y;
            }
        }

        private void MainPanel_MouseDown(object sender, MouseEventArgs e)
        {
            lastPoint = new Point(e.X, e.Y);
        }

        private void ButtonLogin_Click(object sender, EventArgs e)
        {
            String LoginUser = UsernameField.Text;
            String PasswordUser = PasswordField.Text;

            DB db = new DB();

            DataTable table = new DataTable();

            MySqlDataAdapter adapter = new MySqlDataAdapter();

            MySqlCommand command = new MySqlCommand("SELECT * FROM `users` WHERE `user_login` = @lu AND `user_password` = @pu", db.GetConnection());
            command.Parameters.Add("@lu", MySqlDbType.VarChar).Value = LoginUser;
            command.Parameters.Add("@pu", MySqlDbType.VarChar).Value = PasswordUser;

            adapter.SelectCommand = command;
            adapter.Fill(table);

            if(table.Rows.Count > 0)
            {
                this.Hide();
                MainForm MainForm = new MainForm();
                MainForm.Show();
            }
            else
            {
                MessageBox.Show("Пользователь не найден!");
            }
        }

        private void UsernameField_Enter(object sender, EventArgs e)
        {
            if (UsernameField.Text == "Логин")
            {
                UsernameField.Text = "";
                UsernameField.ForeColor = Color.Black;
            }
        }

        private void UsernameField_Leave(object sender, EventArgs e)
        {
            if (UsernameField.Text == "")
            {
                UsernameField.Text = "Логин";
                UsernameField.ForeColor = Color.DarkGray;
            }
        }

        private void PasswordField_Enter(object sender, EventArgs e)
        {
            if (PasswordField.Text == "Пароль")
            {
                PasswordField.Text = "";
                PasswordField.ForeColor = Color.Black;
            }
        }

        private void PasswordField_Leave(object sender, EventArgs e)
        {
            if (PasswordField.Text == "")
            {
                PasswordField.Text = "Пароль";
                PasswordField.ForeColor = Color.DarkGray;
            }
        }

        private void RegisterLabel_Click(object sender, EventArgs e)
        {
            this.Hide();
            RegistrationForm registerForm = new RegistrationForm();
            registerForm.Show();
        }
    }
}
