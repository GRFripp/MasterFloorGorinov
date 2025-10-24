using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using ClassLibrary1;
using System.Diagnostics.Eventing.Reader;
using System.IO;
namespace MasterFloor
{
    public partial class AutorizeForm : Form
    {
        const string constr = "Data Source=ADCLG1;Initial Catalog=MasterFloorGorinov;Integrated Security=True;Encrypt=False";
        private EmployeeSQLCommands EmployeeManager;
        public AutorizeForm()
        {
            InitializeComponent();
            EmployeeManager = new EmployeeSQLCommands(constr);
            button1.BackColor = ColorTranslator.FromHtml("#67BA80");

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string login = textBox1.Text;
            string password = textBox2.Text;
            if (EmployeeManager.EmployeeExist(login))
            {
                if (EmployeeManager.CheckPassword(login, password))
                {
                    SelectModule(EmployeeManager.GetWorkPosition(login));
                }
                else
                {
                    DialogResult d = MessageBox.Show(
                        "Неправильный пароль. Попробуйте снова",
                        "Неверный пароль",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                        );
                }
            }
            else
            {
                DialogResult d = MessageBox.Show(
                        "Пользователь не найден. Проверьте правильность логина",
                        "Пользователь не найден",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
            }
        }
        public void SelectModule(string workPosition)
        {
            switch (workPosition)
            {
                case ("Менеджер"):
                    this.Hide();
                    ManagerForm mf = new ManagerForm();
                    mf.Closed += (s, args) => this.Close();
                    mf.Show();
                    break;
                case ("Директор"):
                    this.Hide();
                    DirectorForm df = new DirectorForm();
                    df.Closed += (s, args) => this.Close();
                    df.Show();
                    break;
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
