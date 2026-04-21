using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;


namespace myProjct2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        //SqlConnection conn = new SqlConnection(@"Data Source=HP\MSSQLSERVER01;Initial Catalog=Mydbproject;Integrated Security=True;Trust Server Certificate=True");
        SqlConnection conn = new SqlConnection(@"Server=HP\MSSQLSERVER01;Database=Mydbproject;Integrated Security=True;TrustServerCertificate=True");

        private void label1_Click(object sender, EventArgs e)
        {
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            txt_username.Clear();
            txt_password.Clear();
            txt_username.Focus();
        }

        private void button_login_Click(object sender, EventArgs e)
        {
            String username, user_password;
            username=txt_username.Text;
            user_password=txt_password.Text;

            try
            {
                String querry = "SELECT * FROM login_table WHERE username='" + txt_username.Text + "'AND password ='" + txt_password.Text + "'";
                SqlDataAdapter sda = new SqlDataAdapter(querry,conn);

                DataTable dtable=new DataTable();
                sda.Fill(dtable);

                if (dtable.Rows.Count > 0)
                {
                    username = txt_username.Text;
                    user_password = txt_password.Text;
                    //page that needed to be load next
                    homepage form2 = new homepage();
                    form2.Show();
                    this.Hide();
                }
                else 
                { 
                MessageBox.Show("Invalid login details","Error",MessageBoxButtons.OK,MessageBoxIcon.Error);
                    txt_username.Clear();
                    txt_password.Clear();
                    //to focus username
                    txt_username.Focus();
                
                }

            }
            catch
            {
                MessageBox.Show("Error");
            }
            finally 
            { 
            conn.Close();
            }
        }

        private void button_exit_Click(object sender, EventArgs e)
        {

        }
    }
    
}
