using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form2 : Form
    {


        public class CircularPictureBox : PictureBox
        {
            protected override void OnPaint(PaintEventArgs pe)
            {
                GraphicsPath path = new GraphicsPath();
                path.AddEllipse(0, 0, ClientSize.Width, ClientSize.Height);
                this.Region = new Region(path);
                base.OnPaint(pe);
            }
        }

        public Form2()
        {
            InitializeComponent();
        }

        public void Form2_Load(object sender, EventArgs e)
        {
            panel1.Visible= false;  
            SqlConnection con = new SqlConnection("data source=LAPTOP-0BSP2DMV;database=libraary;integrated security=True");

            con.Open();

            string query = "select *from books";

            SqlCommand command = new SqlCommand(query, con);
            SqlDataAdapter da=new SqlDataAdapter(command);
            DataSet ds=new DataSet();
            da.Fill(ds);
            dataGridView1.DataSource = ds.Tables[0];
            textBox1.Clear();

        }

        private void circularPictureBox1_Click(object sender, EventArgs e)
        {
            (new Form3()).Show();
        }

        private void Form2_MouseEnter(object sender, EventArgs e)
        {

            this.circularPictureBox1.Image = global::WindowsFormsApp1.Properties.Resources.download;


        }



        private void Form2_MouseLeave(object sender, EventArgs e)
        {
            this.circularPictureBox1.Image=null;


        }

        private void circularPictureBox1_MouseEnter(object sender, EventArgs e)
        {
            this.circularPictureBox1.Image = global::WindowsFormsApp1.Properties.Resources.download;
        }

        private void circularPictureBox1_MouseLeave(object sender, EventArgs e)
        {
            this.circularPictureBox1.Image = null;
        }

      private void textBox1_TextChanged(object sender, EventArgs e)
      {
          if (textBox1.Text!="")
            {
                SqlConnection con = new SqlConnection();
                con.ConnectionString = "data source=LAPTOP-0BSP2DMV;database=libraary;integrated security=True";
                

               

                SqlCommand command = new SqlCommand();
                command.Connection = con;
                command.CommandText = "select * from books where BName LIKE'" + textBox1.Text + "%'";
                SqlDataAdapter da = new SqlDataAdapter(command);
                DataSet ds = new DataSet();
                da.Fill(ds);
                dataGridView1.DataSource = ds.Tables[0];

            }
            else
            {

                SqlConnection con = new SqlConnection("data source=LAPTOP-0BSP2DMV;database=libraary;integrated security=True");

                con.Open();

                string query = "select * from books";

                SqlCommand command = new SqlCommand(query, con);
                SqlDataAdapter da = new SqlDataAdapter(command);
                DataSet ds = new DataSet();
                da.Fill(ds);
                dataGridView1.DataSource = ds.Tables[0];
                con.Close ();
            }
            int a = 4;
      }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        int rowidx;
        private void dataGridView1_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            int bid=0;
            if (dataGridView1.Rows[e.RowIndex].Cells[e.ColumnIndex].Value!=null)
            {
                bid = int .Parse(dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString());
            }
            panel1.Visible = true;
            SqlConnection con = new SqlConnection("data source=LAPTOP-0BSP2DMV;database=libraary;integrated security=True");

            con.Open();

            string query = "select * from books where BookID= "+bid+"";

            SqlCommand command = new SqlCommand(query, con);
            SqlDataAdapter da = new SqlDataAdapter(command);
            DataSet ds = new DataSet();
            da.Fill(ds);
            rowidx = int.Parse(ds.Tables[0].Rows[0][0].ToString());
            textBox2.Text =ds.Tables[0].Rows[0][1].ToString();
            textBox3.Text = ds.Tables[0].Rows[0][2].ToString();
            textBox4.Text = ds.Tables[0].Rows[0][3].ToString();
            textBox5.Text = ds.Tables[0].Rows[0][5].ToString();
            textBox6.Text = ds.Tables[0].Rows[0][4].ToString();
            textBox7.Text = ds.Tables[0].Rows[0][6].ToString();
            con.Close();
        }

      private void label5_Click(object sender, EventArgs e)
      {


      }

        private void button1_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection();
            con.ConnectionString = "data source=LAPTOP-0BSP2DMV;database=libraary;integrated security=True";
            con.Open(); 

            string BName = textBox2.Text;
            string Btype = textBox3.Text;
            string BooKAuthor = textBox4.Text;
            int Bookprice = int.Parse(textBox6.Text);
            string Bookplace = textBox5.Text;
            string desc = textBox6.Text;

            SqlCommand command = new SqlCommand();
            
                command.Connection = con;
                command.CommandText = "UPDATE books SET BName=@BName, BookType=@Btype, BooKAuthor=@BooKAuthor, BookPrice=@Bookprice, BookPlace=@Bookplace, Description=@desc WHERE BookID=@rowidx";

                
                command.Parameters.AddWithValue("@BName", BName);
                command.Parameters.AddWithValue("@Btype", Btype);
                command.Parameters.AddWithValue("@BooKAuthor", BooKAuthor);
                command.Parameters.AddWithValue("@Bookprice", Bookprice);
                command.Parameters.AddWithValue("@Bookplace", Bookplace);
                command.Parameters.AddWithValue("@desc", desc);
                command.Parameters.AddWithValue("@rowidx", rowidx);

                command.ExecuteNonQuery(); 
            
            Form2_Load(new Object(), new EventArgs());
            int a = 4;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Book.delete(rowidx);
            Form2_Load(new Object(), new EventArgs());
        }

        private void button4_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            panel1.Visible = false;
        }
    }
}
