using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
   public partial class Form7 : Form
   {
      public Form7()
      {
         InitializeComponent();
      }

      private void label2_Click(object sender, EventArgs e)
      {

      }

      private void textBox5_TextChanged(object sender, EventArgs e)
      {

      }

        private void Form7_Load(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {   if((string.IsNullOrWhiteSpace(textBox1.Text)) || (string.IsNullOrWhiteSpace(textBox2.Text)) ||(string.IsNullOrWhiteSpace(textBox3.Text)) && (string.IsNullOrWhiteSpace(textBox4.Text) )&& (string.IsNullOrWhiteSpace(textBox5.Text)))
            {
                MessageBox.Show("Enter Full Data");

                
            }
            else 
            {
                student student = new student(textBox1.Text, Convert.ToInt32(textBox2.Text), textBox4.Text, textBox3.Text, Convert.ToSingle(textBox5.Text));
                student.checkmembership();
                try
                {
                    student.insert();
                    textBox1.Clear();
                    textBox2.Clear();
                    textBox3.Clear();
                    textBox4.Clear();
                    textBox5.Clear();
                    Form6 form6 = Application.OpenForms["Form6"] as Form6;
                    if (form6 != null)
                    {

                        form6.Form6_Load(new Object(), new EventArgs());
                    }
                }
                catch { MessageBox.Show("Id entered before"); }

            }  
        }
    }
}
