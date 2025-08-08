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
    public partial class RegistrationForm : Form
    {
        public RegistrationForm()
        {
            InitializeComponent();

            NameField.Text = "Имя";
            NameField.ForeColor = Color.DarkGray;
            SurnameField.Text = "Фамилия";
            SurnameField.ForeColor = Color.DarkGray;
            UsernameField.Text = "Логин";
            UsernameField.ForeColor = Color.DarkGray;
            PasswordField.Text = "Пароль";
            PasswordField.ForeColor = Color.DarkGray;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void CloseButton_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        Point lastPoint;

        private void MainPanel_MouseDown(object sender, MouseEventArgs e)
        {
            lastPoint = new Point(e.X, e.Y);
        }

        private void MainPanel_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                this.Left += e.X - lastPoint.X;
                this.Top += e.Y - lastPoint.Y;
            }
        }

        private void CloseButton_MouseEnter(object sender, EventArgs e)
        {
            this.CloseButton.ForeColor = Color.DarkRed;
        }

        private void CloseButton_MouseLeave(object sender, EventArgs e)
        {
            this.CloseButton.ForeColor = Color.Gainsboro;
        }

        private void NameField_Enter(object sender, EventArgs e)
        {
            if (NameField.Text == "Имя")
            { 
                NameField.Text = "";
                NameField.ForeColor = Color.Black;
            }
        }

        private void NameField_Leave(object sender, EventArgs e)
        {
            if (NameField.Text == "")
            {
                NameField.Text = "Имя";
                NameField.ForeColor = Color.DarkGray;
            }
        }

        private void SurnameField_Enter(object sender, EventArgs e)
        {
            if (SurnameField.Text == "Фамилия")
            {
                SurnameField.Text = "";
                SurnameField.ForeColor = Color.Black;
            }
        }

        private void SurnameField_Leave(object sender, EventArgs e)
        {
            if (SurnameField.Text == "")
            {
                SurnameField.Text = "Фамилия";
                SurnameField.ForeColor = Color.DarkGray;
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

        private void ButtonRegistration_Click(object sender, EventArgs e)
        {
            if(NameField.Text == "Имя")
            {
                MessageBox.Show("Поле Имя пустое!");
                return;
            }
            if (SurnameField.Text == "Фамилия")
            {
                MessageBox.Show("Поле Фамилия пустое!");
                return;
            }
            if (UsernameField.Text == "Логин")
            {
                MessageBox.Show("Поле Логин пустое!");
                return;
            }
            if (PasswordField.Text == "Имя")
            {
                MessageBox.Show("Поле Пароль пустое!");
                return;
            }

            if (isUserExist()) { return; } 

            DB db = new DB();
            MySqlCommand command = new MySqlCommand("INSERT INTO `users` (`user_id`, `user_login`, `user_password`, `user_name`, `user_surname`) VALUES (NULL, @login, @password, @name, @surname);", db.GetConnection());
            
            command.Parameters.Add("@name", MySqlDbType.VarChar).Value = NameField.Text;
            command.Parameters.Add("@surname", MySqlDbType.VarChar).Value = SurnameField.Text;
            command.Parameters.Add("@login", MySqlDbType.VarChar).Value = UsernameField.Text;
            command.Parameters.Add("@password", MySqlDbType.VarChar).Value = PasswordField.Text;

            db.OpenConnection();

            if(command.ExecuteNonQuery() == 1)
            {
                MessageBox.Show("Вы зарегистрированы!");
            }
            else
            {
                MessageBox.Show("Ошибка регистрации =(");
            }

            db.CloseConnection();
        }

        public Boolean isUserExist()
        {
            DB db = new DB();

            DataTable table = new DataTable();

            MySqlDataAdapter adapter = new MySqlDataAdapter();

            MySqlCommand command = new MySqlCommand("SELECT * FROM `users` WHERE `user_login` = @lu", db.GetConnection());
            command.Parameters.Add("@lu", MySqlDbType.VarChar).Value = UsernameField.Text;

            adapter.SelectCommand = command;
            adapter.Fill(table);

            if (table.Rows.Count > 0)
            {
                MessageBox.Show("Логин занят =(");
                return true;
            }
            else
            {
                return false;
            }
        }

        private void RegisterLabel_Click(object sender, EventArgs e)
        {
            this.Hide();
            LoginForm LoginForm = new LoginForm();
            LoginForm.Show();
        }
    }
}
