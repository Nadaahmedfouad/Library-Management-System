using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form5 : Form
    {
        public Form5()
        {
            InitializeComponent();
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

      private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
      {
            string selectedValue = comboBox1.SelectedItem.ToString();
            if(selectedValue== "Paid Employee")
            {
                label4.Text = "salary";

            }
            else
            {
                label4.Text = "Bonus Marks";
            }

       }

        private void button1_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection("data source=LAPTOP-0BSP2DMV;database=libraary;integrated security=True");

            con.Open();

            string query = "SELECT ISNULL(MAX(id), 0) FROM employewor";

            SqlCommand command = new SqlCommand(query, con);

            int maxId = (int)command.ExecuteScalar();
         
            string selectedValue="";
           
            
            try
            {
                
               selectedValue = comboBox1.SelectedItem.ToString();
                if (selectedValue == "Paid Employee")
                {

                    paidemployee paidemployee = new paidemployee(maxId + 1, textBox1.Text, textBox2.Text, textBox3.Text, Convert.ToSingle(textBox4.Text), dateTimePicker1.Value.Date);

                    paidemployee.insert();
                    textBox1.Clear();
                    textBox2.Clear();
                    textBox3.Clear();
                    textBox4.Clear();
                    Form4 form4 = Application.OpenForms["Form4"] as Form4;
                    if (form4 != null)
                    {

                        form4.Form4_Load(new Object(), new EventArgs());
                    }
                }
                else
                {
                    volunteer volunteer = new volunteer(maxId + 1, textBox1.Text, textBox2.Text, textBox3.Text, Convert.ToSingle(textBox4.Text), dateTimePicker1.Value.Date);
                    volunteer.insert();
                    textBox1.Clear();
                    textBox2.Clear();
                    textBox3.Clear();
                    textBox4.Clear();
                    Form4 form4 = Application.OpenForms["Form4"] as Form4;
                    if (form4 != null)
                    {

                        form4.Form4_Load(new Object(), new EventArgs());
                    }
                }

            }
            catch { MessageBox.Show("please choose type"); }

            

               
           
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Form5_Load(object sender, EventArgs e)
        {

        }
    }
}
