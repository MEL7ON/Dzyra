using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Dzyra.DB;
using Dzyra.Forms;


namespace Dzyra
{
    public partial class Authorization : Form
    {
        public static Пользователи пользователи = null;
        Model1 db = new Model1();
        public Authorization()
        {
            InitializeComponent();
        }

        private void buttonLogin_Click(object sender, EventArgs e)
        {
            пользователи = db.Пользователи.FirstOrDefault(x => x.Логин == textBoxLogin.Text && x.Пароль == textBoxPassword.Text);
          if (пользователи != null)
            {
                if (пользователи.ID_Должности == 1)
                {
                    AdminMenu adminMenu = new AdminMenu();
                    adminMenu.Show();
                    Hide();
                }
                else
                {
                    UserMenu userMenu = new UserMenu();
                    userMenu.Show();
                    Hide();
                }
          }
            else
            {
                MessageBox.Show("Вы двоечник!!!!!!!!!!!!!!!");
            }
        }

        private void buttonClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
