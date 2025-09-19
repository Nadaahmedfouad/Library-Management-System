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
    public partial class Form1 : Form
    {   
        public Form1()
        {
            InitializeComponent();
        }
        

    
       

       

        private void pictureBox1_MouseEnter(object sender, EventArgs e)
        {
            pictureBox1.Size = new Size(pictureBox1.Size.Width + 10, pictureBox1.Size.Height + 10);
        }

        private void pictureBox1_MouseLeave(object sender, EventArgs e)
        {
            pictureBox1.Size = new Size(pictureBox1.Size.Width - 10, pictureBox1.Size.Height - 10);
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_MouseClick(object sender, MouseEventArgs e)
        {
            (new Form2()).Show();
        }

        private void pictureBox2_MouseEnter(object sender, EventArgs e)
        {
            pictureBox2.Size = new Size(pictureBox1.Size.Width + 10, pictureBox1.Size.Height + 10);
        }

        private void pictureBox2_MouseLeave(object sender, EventArgs e)
        {
            pictureBox2.Size = new Size(pictureBox1.Size.Width , pictureBox1.Size.Height - 10);

        }

        private void pictureBox2_MouseClick(object sender, MouseEventArgs e)
        {
             (new Form4()).Show(); 
        }

      private void pictureBox3_Click(object sender, EventArgs e)
      {
         new Form6().Show();
      }

      private void pictureBox3_MouseClick(object sender, MouseEventArgs e)
      {
       
      }

      private void pictureBox3_MouseEnter(object sender, EventArgs e)
      {
         pictureBox3.Size = new Size(pictureBox3.Size.Width + 10, pictureBox3.Size.Height + 10);
      }

      private void pictureBox3_MouseLeave(object sender, EventArgs e)
      {
         pictureBox3.Size = new Size(pictureBox3.Size.Width  , pictureBox3.Size.Height - 10);
     }

        private void toolTip1_Popup(object sender, PopupEventArgs e)
        {

        }

        private void pictureBox1_MouseHover(object sender, EventArgs e)
        {
            toolTip1.Show("Manage books",pictureBox1);
        }

        private void pictureBox2_MouseHover(object sender, EventArgs e)
        {
            toolTip2.Show("Manage Employees", pictureBox2);
        }

        private void pictureBox3_MouseHover(object sender, EventArgs e)
        {
            toolTip3.Show("Manage students", pictureBox3);
        }

        private void Form1_FormClosed(object sender, FormClosedEventArgs e)
        {
            Form8 form8 = Application.OpenForms["Form8"] as Form8;

            // Check if form2 is not null before attempting to close it
            if (form8 != null)
            {
                // Close Form2
                form8.Close();
            }
        }
    }
}
