using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CashierApplication
{
    public partial class frmLoginAccount : Form
    {
        Cashier account = new Cashier("Anon", "Fast", "123", "Ropast");
        public frmLoginAccount()
        {
            InitializeComponent();
        }
        public abstract class UserAccount
        {
            public string full_name;
            protected string Username;
            protected string Password;

            public UserAccount(string name, string uName, string password)
            {
                this.full_name = name;
                this.Username = uName;
                this.Password = password;
            }

            public abstract bool validateLogin(string uName, string password);

            public string getFullName()
            {
                return full_name;
            }
        }
        public class Cashier : UserAccount
        {
            private string department;

            public Cashier(string name, string uName, string password, string department)
                : base(name, uName, password)
            {
                this.department = department;
            }

            public override bool validateLogin(string uName, string password)
            {
                return this.Username == uName &&
                       this.Password == password;
            }

            public string getDepartment()
            {
                return department;
            }
        }

        private void frmLoginAccount_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            account.validateLogin(textBox1.Text, textBox2.Text);
            if (account.validateLogin(textBox1.Text, textBox2.Text) == true)
            {
                MessageBox.Show("Welcome! " + account.getFullName());
                frmPurchaseDiscountedItemm log = new frmPurchaseDiscountedItemm();
                log.Show();
                this.Hide();


            }
            else
            {
                MessageBox.Show("Invalid credentials, try again!");
                return;
            }


        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
