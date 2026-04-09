using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pharmacy_Management_System_E2046354
{
    public partial class AdminLogin : Form
    {
        public AdminLogin()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            Login Obj = new Login();
            Obj.Show();
            this.Hide();

        }

        private void SaveBtn_Click(object sender, EventArgs e)
        {
            if (AdminPassTb.Text == "")
            {

            }else if(AdminPassTb.Text == "Admin"){
                Form1 Obj = new Form1();
                Obj.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Wrong Admin Password");
                AdminPassTb.Text = "";
            }
            
       
            
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            
            }

        private void checkBox1_CheckedChanged_1(object sender, EventArgs e)
        {
            if(checkBox1.Checked)
            {
                AdminPassTb.UseSystemPasswordChar = true;
            }
            else
            {
                AdminPassTb.UseSystemPasswordChar = false;
            }
        }

        private void AdminLogin_Load(object sender, EventArgs e)
        {
            AdminPassTb.UseSystemPasswordChar = false;
        }
    }
    }
