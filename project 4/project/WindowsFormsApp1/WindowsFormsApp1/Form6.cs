using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace WindowsFormsApp1
{
   public partial class Form6 : Form
   {
      public Form6()
      {
         InitializeComponent();
      }

      private void circularPictureBox1_Click(object sender, EventArgs e)
      {
         new Form7().Show();
      }

      private void Form6_MouseEnter(object sender, EventArgs e)
      {
         circularPictureBox1.Image= global::WindowsFormsApp1.Properties.Resources.download;
      }

      private void Form6_Leave(object sender, EventArgs e)
      {
         circularPictureBox1.Image= null;
      }

      private void circularPictureBox1_MouseEnter(object sender, EventArgs e)
      {
         circularPictureBox1.Image = global::WindowsFormsApp1.Properties.Resources.download;
      }

      private void circularPictureBox1_MouseLeave(object sender, EventArgs e)
      {
         circularPictureBox1.Image = null;
      }

      private void textBox5_TextChanged(object sender, EventArgs e)
      {

      }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }

        public void Form6_Load(object sender, EventArgs e)
        {
            panel1.Visible = false;
            SqlConnection con = new SqlConnection("data source=LAPTOP-0BSP2DMV;database=libraary;integrated security=True");

            con.Open();

            string query = "select * from Students";

            SqlCommand command = new SqlCommand(query, con);
            SqlDataAdapter da = new SqlDataAdapter(command);
            DataSet ds = new DataSet();
            da.Fill(ds);
            dataGridView1.DataSource = ds.Tables[0];
            textBox1.Clear();
        }
        int rowidx;
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int bid = 0;
            if (dataGridView1.Rows[e.RowIndex].Cells[e.ColumnIndex].Value != null)
            {
                bid = int.Parse(dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString());
            }
            panel1.Visible = true;
            SqlConnection con = new SqlConnection("data source=LAPTOP-0BSP2DMV;database=libraary;integrated security=True");

            con.Open();

            string query = "select * from Students where RegestirationNumber= " + bid + "";

            SqlCommand command = new SqlCommand(query, con);
            SqlDataAdapter da = new SqlDataAdapter(command);
            DataSet ds = new DataSet();
            da.Fill(ds);
            rowidx = int.Parse(ds.Tables[0].Rows[0][1].ToString());
            nametxt.Text = ds.Tables[0].Rows[0][0].ToString();
            regtxt.Text= ds.Tables[0].Rows[0][1].ToString();
            Addrestext.Text = ds.Tables[0].Rows[0][2].ToString();
            phonenotext.Text = ds.Tables[0].Rows[0][3].ToString();
            gpatext.Text = ds.Tables[0].Rows[0][4].ToString();
            con.Close();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

            if (textBox1.Text != "")
            {
                SqlConnection con = new SqlConnection();
                con.ConnectionString = "data source=LAPTOP-0BSP2DMV;database=libraary;integrated security=True";




                SqlCommand command = new SqlCommand();
                command.Connection = con;
                command.CommandText = "select * from students where Name LIKE'" + textBox1.Text + "%'";
                SqlDataAdapter da = new SqlDataAdapter(command);
                DataSet ds = new DataSet();
                da.Fill(ds);
                dataGridView1.DataSource = ds.Tables[0];

            }
            else
            {

                SqlConnection con = new SqlConnection("data source=LAPTOP-0BSP2DMV;database=libraary;integrated security=True");

                con.Open();

                string query = "select * from students";

                SqlCommand command = new SqlCommand(query, con);
                SqlDataAdapter da = new SqlDataAdapter(command);
                DataSet ds = new DataSet();
                da.Fill(ds);
                dataGridView1.DataSource = ds.Tables[0];
                con.Close();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            panel1.Visible = false;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            student.deletestu(rowidx);
            Form6_Load(new Object(),new EventArgs());
        }

        private void button2_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection();
            con.ConnectionString = "data source=LAPTOP-0BSP2DMV;database=libraary;integrated security=True";
            con.Open();

            string Name1 = nametxt.Text;
            int RegistirationNumber=int.Parse(regtxt.Text);    
            string Address =Addrestext.Text ;

            string phonenumber = phonenotext.Text;
            float GPA = float.Parse(gpatext.Text);
            student student = new student(Name1, RegistirationNumber , Address, phonenumber, GPA);
            string Membership = student.checkmembership();
           

            SqlCommand command = new SqlCommand();


            command.Connection = con;
            command.CommandText = "UPDATE Students SET Name=@BName,  Address=@BooKAuthor, phonenumber=@Bookprice, GPA=@Bookplace,MemberShip= @memb WHERE RegestirationNumber=@Btype";


            command.Parameters.AddWithValue("@BName", Name1);
            command.Parameters.AddWithValue("@Btype", RegistirationNumber);
            command.Parameters.AddWithValue("@BooKAuthor", Address);
            command.Parameters.AddWithValue("@Bookprice", phonenumber);
            command.Parameters.AddWithValue("@Bookplace", GPA);
            command.Parameters.AddWithValue("@memb", Membership);
            try
            {
                command.ExecuteNonQuery();
            }

            catch
            {
                MessageBox.Show("same id");
            }
            con.Close();
            Form6_Load(new Object(), new EventArgs());
        }
    }
}
