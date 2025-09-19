using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{

    public class Book
    {
        public int id;
        public string title;
        public Book(int id, string title)
        {
            this.id = id;
            this.title = title;
        }
        public virtual void insert()
        { }
        public Book()
        { }

        public static void delete(int idx)
        {
            SqlConnection con = new SqlConnection();
            con.ConnectionString = "data source=LAPTOP-0BSP2DMV;database=libraary;integrated security=True";
            SqlCommand command = new SqlCommand();
            command.Connection = con;
            command.CommandText = "delete from books where BookID='" + idx + "'";
            con.Open();
            command.ExecuteNonQuery();
            con.Close();

        }
    }
    public class religiousbook:Book
    {   
        
        public string place;
        public religiousbook(int id,string title,string place):base(id,title)
        
        {


            this.place = place;
        }
        
        public override void  insert() 
        {
            SqlConnection con = new SqlConnection();
            con.ConnectionString = "data source=LAPTOP-0BSP2DMV;database=libraary;integrated security=True";
            con.Open();
            SqlCommand command = new SqlCommand("insert into books values ('" + this.id + "','" + this.title + "','" + "Religious" + "','" + null + "','" + null + "','" + this.place + "','" + null + "','"+null+"')", con);
            command.ExecuteNonQuery();
            MessageBox.Show("Successfully Inserted.");
            con.Close();

        }
    public religiousbook() { }

    }
    public class novelandstories : Book
    { public string place;
        public float price;
        public string description;
        public string author;

      public novelandstories(int id, string title,string author, string place,float price,string description) :base(id,title)
            {
            this.place = place; 
            this.price = price;
            this.description = description;
            this.author = author;
            }
      public novelandstories() { }
        public override void insert()
        {
            SqlConnection con = new SqlConnection();
            con.ConnectionString = "data source=LAPTOP-0BSP2DMV;database=libraary;integrated security=True";
            con.Open();
            SqlCommand command = new SqlCommand("insert into books values ('" + this.id + "','" + this.title + "','" + "Novels and Story book" + "','" + this.author + "','" + this.price + "','" + this.place + "','" + this.description + "','"+null+"')", con);
           
            command.ExecuteNonQuery();
            MessageBox.Show("Successfully Inserted.");
            con.Close();

        }


    }
    public class historical:Book

    {
        public string place;
        public float price;
       
        public historical(int id, string title, string place, float price) : base(id, title)
        {
            this.place = place;
            this.price = price;
            
        }
      public historical() { }

        public override void insert()
        {
            SqlConnection con = new SqlConnection();
            con.ConnectionString = "data source=LAPTOP-0BSP2DMV;database=libraary;integrated security=True";
            con.Open();
            SqlCommand command = new SqlCommand("insert into books values ('" + this.id + "','" + this.title + "','" + "Historical book" + "','" + null + "','" + this.price + "','" + this.place + "','" + null + "','"+null+ "')", con);
            command.ExecuteNonQuery();
            MessageBox.Show("Successfully Inserted.");
            con.Close();

        }


    }
    public class literature:Book
    { public string place;
        public string author;
      public float price;
        
        public literature(int id, string title,string author, string place, float price) : base(id, title)
        {
            this.place = place;
            this.price = price;

        }
      public literature() { }
        public override void insert()
        {
            SqlConnection con = new SqlConnection();
            con.ConnectionString = "data source=LAPTOP-0BSP2DMV;database=libraary;integrated security=True";
            con.Open();
            SqlCommand command = new SqlCommand("insert into books  values ('" + this.id + "','" + this.title + "','" + "Historical book" + "','" + this.author + "','" + this.price + "','" + this.place + "','" + null + "','"+null+"')", con);
            command.ExecuteNonQuery();
            MessageBox.Show("Successfully Inserted.");
            con.Close();
        }

    }
    public abstract class person    
    {   
        public DoB DoB ;
        public string name = "";
        public string address;
        public string phonenumber;
      public person() { }
      public person(string name,string address,string number) { 
         this.name = name;
         this.address = address;
         this.phonenumber = number;
      
      
      }
        public abstract void insert();
    }
    public class employee : person
    {
        public static void deleteemp(int idx)
        {
            SqlConnection con = new SqlConnection();
            con.ConnectionString = "data source=LAPTOP-0BSP2DMV;database=libraary;integrated security=True";
            SqlCommand command = new SqlCommand();
            command.Connection = con;
            command.CommandText = "delete from employewor where id='" + idx + "'";
            con.Open();
            command.ExecuteNonQuery();
            con.Close();

        }

        public int idemp;
        public DateTime dateTime;

        public override void insert() { }
        public employee(int id, string name, string address, string number, DateTime dateTime) : base(name, address, number)
        {
            idemp = id;
            this.dateTime = dateTime;
        }
    }
    public class paidemployee:employee

    {
        float salary;
        public paidemployee(int id, string name, string address, string number,float salary,DateTime dateTime):base(id,name,address,number,dateTime)
        {
            this.salary = salary;
        }
        public override void insert()
        {
            SqlConnection con = new SqlConnection();
            con.ConnectionString = "data source=LAPTOP-0BSP2DMV;database=libraary;integrated security=True";
            con.Open();
            SqlCommand command = new SqlCommand("insert into employewor values ('" + this.idemp + "','" + this.name + "','" + this.address + "','" + this.phonenumber + "','" + this.salary + "','"+null +"','"+"emp"+"','"+dateTime+"')", con);
            command.ExecuteNonQuery();
            MessageBox.Show("Successfully Inserted.");
            con.Close();


        }
        
    
    
    }
    public class volunteer:employee
    {
        float bonus_marks;
        public volunteer(int id, string name, string address, string number, float bonus_marks,DateTime dateTime) : base(id, name, address, number,dateTime)
        {
            this.bonus_marks = bonus_marks;
        }
        public override void insert()
        {
            SqlConnection con = new SqlConnection();
            con.ConnectionString = "data source=LAPTOP-0BSP2DMV;database=libraary;integrated security=True";
            con.Open();
            SqlCommand command = new SqlCommand("insert into employewor values ('" + this.idemp + "','" + this.name + "','" + this.address + "','" + this.phonenumber + "','" + null + "','" + this.bonus_marks + "','"+"vol"+"','"+dateTime +"')", con);
            command.ExecuteNonQuery();
            MessageBox.Show("Successfully Inserted.");
            con.Close();


        }
    }
   public class student: person{
      
      int regno;
      float gpa;
      string membership;
      int numberofborrowedbooks;
      
      public student (string name,int regno,string address,string numb,float gpa) : base(name, address, numb)

      {
         this.regno = regno;
         this.gpa = gpa;
         this.numberofborrowedbooks = 0;
      }
        public string checkmembership()
        {
            if (this.gpa>=2.5)
            {
                this.membership = "Gold";
                return this.membership;
            }
            else
            {
                this.membership = "Silver";
                return this.membership;
            }

        }
        public override void insert()
        {
            SqlConnection con = new SqlConnection();
            con.ConnectionString = "data source=LAPTOP-0BSP2DMV;database=libraary;integrated security=True";
            con.Open();
            SqlCommand command = new SqlCommand("insert into Students values ('" + this.name + "','" + this.regno + "','" + this.address + "','" + this.phonenumber + "','" + this.gpa + "','" + this.numberofborrowedbooks + "','" + this.membership + "')", con);
            command.ExecuteNonQuery();
            MessageBox.Show("Successfully Inserted.");
            con.Close();


        }
        public static void deletestu(int idx)
        {
            SqlConnection con = new SqlConnection();
            con.ConnectionString = "data source=LAPTOP-0BSP2DMV;database=libraary;integrated security=True";
            SqlCommand command = new SqlCommand();
            command.Connection = con;
            command.CommandText = "delete from Students where RegestirationNumber ='" + idx + "'";
            con.Open();
            command.ExecuteNonQuery();
            con.Close();

        }



    }
    public class DoB
    {
        int day; int month; int year;
    }

}
