using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pharmacy_Management_System_E2046354
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            CountMed();
            CountSellers();
            CountCust();
            SumAmt();
            GetSeller();
            GetBestSeller();
            GetBestCustomer();
        }
        //SqlConnection Con = new SqlConnection(@"Data Source = (LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\CNN COMPUTERS\Documents\PharmacyCDb.mdf;Integrated Security=True;Connect Timeout=30");
        SqlConnection Con = new SqlConnection(@"Data Source = (LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\mmmah\OneDrive\Documents\PharmacyCDb.mdf;Integrated Security = True; Connect Timeout = 30");
        private void CountMed()
        {
            Con.Open();
            SqlDataAdapter sda = new SqlDataAdapter("Select Count(*) from MedicineTbl", Con);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            MedNum.Text = dt.Rows[0][0].ToString();
            Con.Close();
        }
        private void CountSellers()
        {
            Con.Open();
            SqlDataAdapter sda = new SqlDataAdapter("Select Count(*) from SellerTbl", Con);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            SellerLbl.Text = dt.Rows[0][0].ToString();
            Con.Close();
        }
        private void CountCust()
        {
            Con.Open();
            SqlDataAdapter sda = new SqlDataAdapter("Select Count(*) from CustomerTbl", Con);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            CustLbl.Text = dt.Rows[0][0].ToString();
            Con.Close();
        }
        private void SumAmt()
        {
            Con.Open();
            SqlDataAdapter sda = new SqlDataAdapter("Select Sum(BAmount) from BillTbl", Con);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            SellAmtLbl.Text = "Rs"+dt.Rows[0][0].ToString();
            Con.Close();
        }
        private void SumAmtBySeller()
        {
            Con.Open();
            SqlDataAdapter sda = new SqlDataAdapter("Select Sum(BAmount) from BillTbl where SName='"+SellerCb.SelectedValue.ToString()+ "'", Con);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            SellsBySellerLbl.Text = "Rs" + dt.Rows[0][0].ToString();
            Con.Close();
        }
        private void GetSeller()
        {
            Con.Open();
            SqlCommand cmd = new SqlCommand("Select SName from SellerTbl", Con);
            SqlDataReader Rdr;
            Rdr = cmd.ExecuteReader();
            DataTable dt = new DataTable();
            dt.Columns.Add("SName", typeof(string));
            dt.Load(Rdr);
           SellerCb.ValueMember = "SName";
            SellerCb.DataSource = dt;
            Con.Close();
        }
        private void GetBestSeller()
        {
            try
            {
                Con.Open();
                string InnerQuery = "Select Max(BAmount) from BillTbl";
                DataTable dt1 = new DataTable();
                SqlDataAdapter sda1 = new SqlDataAdapter(InnerQuery, Con);
                sda1.Fill(dt1);
                string Query = "Select SName from BillTbl where BAmount = '" + dt1.Rows[0][0].ToString() + "'";
                SqlDataAdapter sda = new SqlDataAdapter(Query, Con);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                BestSellerLbl.Text = dt.Rows[0][0].ToString();
                Con.Close();
                
            }
            catch (Exception Ex)
            {
                Con.Close();
            }
        }
        private void GetBestCustomer()
        {
            try
            {
                Con.Open();
                string InnerQuery = "Select Max(BAmount) from BillTbl";
                DataTable dt1 = new DataTable();
                SqlDataAdapter sda1 = new SqlDataAdapter(InnerQuery, Con);
                sda1.Fill(dt1);
                string Query = "Select CustName from BillTbl where BAmount = '" + dt1.Rows[0][0].ToString() + "'";
                SqlDataAdapter sda = new SqlDataAdapter(Query, Con);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                BestCustLbl.Text = dt.Rows[0][0].ToString();
                Con.Close();

            }
            catch (Exception Ex)
            {
                Con.Close();
            }
        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            
        }

        private void pictureBox15_Click(object sender, EventArgs e)
        {
            
        }

        private void label17_Click(object sender, EventArgs e)
        {
            Login Obj = new Login();
            Obj.Show();
            this.Hide();
        }

        private void SellerCb_SelectionChangeCommitted(object sender, EventArgs e)
        {
            SumAmtBySeller();
        }

        private void BestSellerLbl_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {
           


        }

        private void label3_Click(object sender, EventArgs e)
        {
            Medicines Obj = new Medicines();
            Obj.Show();
            this.Hide();
        }

        private void label5_Click(object sender, EventArgs e)
        {
           Manufacturer Obj = new Manufacturer();
            Obj.Show();
            this.Hide();
        }

        private void label4_Click(object sender, EventArgs e)
        {
            Customers Obj = new Customers();
            Obj.Show();
            this.Hide();
        }

        private void label6_Click(object sender, EventArgs e)
        {
            Sellers Obj = new Sellers();
            Obj.Show();
            this.Hide();
        }

        private void label14_Click(object sender, EventArgs e)
        {

        }
    }
}
