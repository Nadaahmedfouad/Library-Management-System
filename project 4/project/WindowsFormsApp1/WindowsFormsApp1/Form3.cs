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
    public partial class Form3 : Form
    {
        Book newbook;
        public Form3()
        {
            InitializeComponent();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            panel1.Controls.Clear();
            List<string> stringList = new List<string>();
            string selectedValue = comboBox1.SelectedItem.ToString();
            if (selectedValue == "Historical")

            {
                newbook = new historical();
                stringList = new List<string> { "Book Name", "Book Place","price" ,};
                
                
            }

            if (selectedValue == "Literatue")

            {
                newbook = new literature();
                stringList = new List<string> { "Book Name", "Book Place" ,"Price","Author Name",};
                
            }
            if (selectedValue == "Novels and Stories")

            {newbook = new novelandstories();
                stringList = new List<string> { "Book Name", "Book Place", "Price", "Author Name","description" };
               
            }


            if (selectedValue == "Religious Books ")

            {   
                newbook = new religiousbook();


                stringList = new List<string>  { "Book Name","Book Place"};
               


            }
            for (int i = 0; i < stringList.Count; i++)
            {
                Label label = new Label
                {
                    Text = $"{stringList[i]}:",
                    Location = new System.Drawing.Point(0, 10 + i * 40),
                    Size = new System.Drawing.Size(70, 20),
                    TextAlign = ContentAlignment.MiddleRight
                };

                System.Windows.Forms.TextBox textBox = new System.Windows.Forms.TextBox();
                textBox.Location = new System.Drawing.Point(80, 10 + i * 40);
                textBox.Name = "textBox1";
                textBox.Size = new System.Drawing.Size(853, 22);
                textBox.TabIndex = 0;
                textBox.BorderStyle = BorderStyle.Fixed3D;
                textBox.TabIndex = 0;
                panel1.Controls.Add(label);
                panel1.Controls.Add(textBox);
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

            


        }

        private void button1_Click(object sender, EventArgs e)
        {


                SqlConnection con = new SqlConnection("data source=LAPTOP-0BSP2DMV;database=libraary;integrated security=True");

            con.Open();

            string query = "SELECT ISNULL(MAX(BookID), 0) FROM books";

            SqlCommand command = new SqlCommand(query, con);

            int maxBookId = (int)command.ExecuteScalar();
            MessageBox.Show($"Maximum BookId in books table: {maxBookId}");


            if (newbook is religiousbook)
            {
                religiousbook newbook1 = (religiousbook)newbook;
                System.Windows.Forms.TextBox textBox = (System.Windows.Forms.TextBox)panel1.Controls[1];
                newbook1.title = textBox.Text;
                System.Windows.Forms.TextBox textBox1 = (System.Windows.Forms.TextBox)panel1.Controls[3];
                newbook1.place = textBox1.Text;
                newbook1.id = maxBookId+1;
                newbook1.insert();
                Form2 form2 = Application.OpenForms["Form2"] as Form2;

                if (form2 != null)
                {
                    
                    form2.Form2_Load(new Object(),new EventArgs());
                }


            }
            else if (newbook is historical)
            {
                historical newbook1 = (historical)newbook;
                System.Windows.Forms.TextBox textBox = (System.Windows.Forms.TextBox)panel1.Controls[1];
                newbook1.title = textBox.Text;
                System.Windows.Forms.TextBox textBox1 = (System.Windows.Forms.TextBox)panel1.Controls[3];
                newbook1.place = textBox1.Text;
                System.Windows.Forms.TextBox textBox2 = (System.Windows.Forms.TextBox)panel1.Controls[5];
                newbook1.price = Convert.ToSingle(textBox2.Text);
                newbook1.id = maxBookId + 1;
                
 
                newbook1.insert();
                Form2 form2 = Application.OpenForms["Form2"] as Form2;

             
                if (form2 != null)
                {
                  
                    form2.Form2_Load(new Object(), new EventArgs());
                }

            }
            else if(newbook is literature)
            {
                literature newbook1 = (literature)newbook;
                System.Windows.Forms.TextBox textBox = (System.Windows.Forms.TextBox)panel1.Controls[1];
                newbook1.title = textBox.Text;
                System.Windows.Forms.TextBox textBox1 = (System.Windows.Forms.TextBox)panel1.Controls[3];
                newbook1.place = textBox1.Text;
                System.Windows.Forms.TextBox textBox2 = (System.Windows.Forms.TextBox)panel1.Controls[5];
                newbook1.price = Convert.ToSingle(textBox2.Text);
                System.Windows.Forms.TextBox textBox3 = (System.Windows.Forms.TextBox)panel1.Controls[7];
                newbook1.author=textBox3.Text;
                newbook1.id = maxBookId+ 1;
                newbook1.insert();
                Form2 form2 = Application.OpenForms["Form2"] as Form2;

                
                if (form2 != null)
                {
                    
                    form2.Form2_Load(new Object(), new EventArgs());
                }

            }
            else if(newbook is novelandstories)
            {
                novelandstories newbook1 = (novelandstories)newbook;
                System.Windows.Forms.TextBox textBox = (System.Windows.Forms.TextBox)panel1.Controls[1];
                newbook1.title = textBox.Text;
                System.Windows.Forms.TextBox textBox1 = (System.Windows.Forms.TextBox)panel1.Controls[3];
                newbook1.place = textBox1.Text;
                System.Windows.Forms.TextBox textBox2 = (System.Windows.Forms.TextBox)panel1.Controls[5];
                newbook1.price = Convert.ToSingle(textBox2.Text);
                System.Windows.Forms.TextBox textBox3 = (System.Windows.Forms.TextBox)panel1.Controls[7];
                newbook1.author = textBox3.Text;
                System.Windows.Forms.TextBox textBox4 = (System.Windows.Forms.TextBox)panel1.Controls[9];
                newbook1.description = textBox4.Text;
                newbook1.id = maxBookId + 1;

                newbook1.insert();
                Form2 form2 = Application.OpenForms["Form2"] as Form2;

               
                if (form2 != null)
                {
                    
                    form2.Form2_Load(new Object(), new EventArgs());
                }

            }


        }

        private void Form3_Load(object sender, EventArgs e)
        {

        }
    }
}
