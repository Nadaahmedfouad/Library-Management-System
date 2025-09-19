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
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
        }

        private void circularPictureBox1_Click(object sender, EventArgs e)
        {
            new Form5().Show();
        }

        private void Form4_MouseEnter(object sender, EventArgs e)
        {
            circularPictureBox1.Image = global::WindowsFormsApp1.Properties.Resources.download;
        }

        private void Form4_MouseLeave(object sender, EventArgs e)
        {
            circularPictureBox1.Image = null;
        }
    

        private void circularPictureBox1_MouseEnter(object sender, EventArgs e)
        {
            circularPictureBox1.Image = global::WindowsFormsApp1.Properties.Resources.download;
        }

        private void circularPictureBox1_MouseLeave(object sender, EventArgs e)
        {
            circularPictureBox1.Image = null;
        }

        public void Form4_Load(object sender, EventArgs e)
        {
            panel1.Visible = false;
            SqlConnection con = new SqlConnection("data source=LAPTOP-0BSP2DMV;database=libraary;integrated security=True");

            con.Open();

            string query = "select * from employewor";

            SqlCommand command = new SqlCommand(query, con);
            SqlDataAdapter da = new SqlDataAdapter(command);
            DataSet ds = new DataSet();
            da.Fill(ds);
            dataGridView1.DataSource = ds.Tables[0];
             textBox2.Clear();
        }

      private void panel1_Paint(object sender, PaintEventArgs e)
      {

      }

      private void label4_Click(object sender, EventArgs e)
      {

      }
        int rowidx;
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int bid = 0;
            if (dataGridView1.Rows[e.RowIndex].Cells[e.ColumnIndex].Value != null)
            {
                bid = int.Parse(dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString());
            }
            panel1.Visible = true;
            SqlConnection con = new SqlConnection("data source=LAPTOP-0BSP2DMV;database=libraary;integrated security=True");

            con.Open();

            string query = "select * from employewor where id= " + bid + "";

            SqlCommand command = new SqlCommand(query, con);
            SqlDataAdapter da = new SqlDataAdapter(command);
            DataSet ds = new DataSet();
            da.Fill(ds);
            rowidx = int.Parse(ds.Tables[0].Rows[0][0].ToString());
            nametxt.Text = ds.Tables[0].Rows[0][1].ToString();
            addresstxt.Text = ds.Tables[0].Rows[0][2].ToString();
            phonenom.Text = ds.Tables[0].Rows[0][3].ToString();
            salarytext.Text = ds.Tables[0].Rows[0][4].ToString();
            bonusmarkstxt.Text = ds.Tables[0].Rows[0][5].ToString();
            typetext.Text = ds.Tables[0].Rows[0][6].ToString();
           
            con.Close();
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void address_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            if (textBox2.Text != "")
            {
                SqlConnection con = new SqlConnection();
                con.ConnectionString = "data source=LAPTOP-0BSP2DMV;database=libraary;integrated security=True";




                SqlCommand command = new SqlCommand();
                command.Connection = con;
                command.CommandText = "select * from employewor where name LIKE'" + textBox2.Text + "%'";
                SqlDataAdapter da = new SqlDataAdapter(command);
                DataSet ds = new DataSet();
                da.Fill(ds);
                dataGridView1.DataSource = ds.Tables[0];

            }
            else
            {

                SqlConnection con = new SqlConnection("data source=LAPTOP-0BSP2DMV;database=libraary;integrated security=True");

                con.Open();

                string query = "select * from employewor";

                SqlCommand command = new SqlCommand(query, con);
                SqlDataAdapter da = new SqlDataAdapter(command);
                DataSet ds = new DataSet();
                da.Fill(ds);
                dataGridView1.DataSource = ds.Tables[0];
                con.Close();
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            employee.deleteemp(rowidx);
            Form4_Load(new Object(), new EventArgs());
        }

        private void button2_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection();
            con.ConnectionString = "data source=LAPTOP-0BSP2DMV;database=libraary;integrated security=True";
            con.Open();

            string empName = nametxt.Text;
            string adres =addresstxt.Text ;
            string phonenumber=phonenom.Text;
            float salary = float.Parse(salarytext.Text);
            float bonusmarks = float.Parse(bonusmarkstxt.Text);
            string type = typetext.Text;

            SqlCommand command = new SqlCommand();

            command.Connection = con;
            command.CommandText = "UPDATE employewor SET name=@BName, address=@Btype, phonenumber=@BooKAuthor, salary=@Bookprice, bonusmarks=@Bookplace, Type=@desc WHERE id=@rowidx";


            command.Parameters.AddWithValue("@BName", empName);
            command.Parameters.AddWithValue("@Btype", addresstxt.Text);
            command.Parameters.AddWithValue("@BooKAuthor", phonenumber);
            command.Parameters.AddWithValue("@Bookprice", salary);
            command.Parameters.AddWithValue("@Bookplace", bonusmarks);
            command.Parameters.AddWithValue("@desc", type);
            command.Parameters.AddWithValue("@rowidx", rowidx);

            command.ExecuteNonQuery();

            Form4_Load(new Object(), new EventArgs());
        }

        private void button1_Click(object sender, EventArgs e)
        {
            textBox2.Clear();
            panel1.Visible = false;
        }
    }
}
