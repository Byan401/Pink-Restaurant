using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace myProjct2
{
    public partial class homepage : Form
    {
        private int counter = 0;
        private int counter2 = 0;
        private int counter3 = 0;
        private int counter6 = 0;
        private int counter7 = 0;
        private int counter8 = 0;
        private int counter9 = 0;
        private int counter10 = 0;
        private int counter11 = 0;
        string name;
        int price, total, qty;
        
        public homepage()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            pnlOnBtnFood.Height=btnFood.Height;
            pnlOnBtnFood.Top=btnFood.Top;
            pnlFood.Visible=true;
            pnlDrinks.Visible=false;
            pnlDesert.Visible=false;
            pnlMyCart.Visible=false;
            pnlHelp.Visible=false;
        }

       

        private void homepage_Load(object sender, EventArgs e)
        {
            lblCChicken.Text = "0";
            lblCRice.Text = "0";
            lblCNoodle.Text = "0";
            lblCCake.Text = "0";
            lblCIcecream.Text = "0";
            lblCPudding.Text = "0";
            lblCCoffee.Text = "0";
            lblCTea.Text = "0";
            lblCJuice.Text = "0";
        }


        private void btnDrinks_Click(object sender, EventArgs e)
        {
            pnlOnBtnDrinks.Height = btnDrinks.Height;
            pnlOnBtnDrinks.Top = btnDrinks.Top;
            pnlFood.Visible = false;
            pnlDrinks.Visible = true;
            pnlDesert.Visible = false;
            pnlMyCart.Visible = false;
            pnlHelp.Visible = false;
        }

        private void btnDesert_Click(object sender, EventArgs e)
        {
            pnlOnBtnDesert.Height = btnDesert.Height;
            pnlOnBtnDesert.Top = btnDesert.Top;
            pnlFood.Visible = false;
            pnlDrinks.Visible = false;
            pnlDesert.Visible = true;
            pnlMyCart.Visible = false;
            pnlHelp.Visible = false;
        }

        private void btnCart_Click(object sender, EventArgs e)
        {
            pnlOnBtnCart.Height = btnCart.Height;
            pnlOnBtnCart.Top = btnCart.Top;
            pnlFood.Visible = false;
            pnlDrinks.Visible = false;
            pnlDesert.Visible = false;
            pnlMyCart.Visible = true;
            pnlHelp.Visible = false;
        }

        private void btnHelp_Click(object sender, EventArgs e)
        {
            pnlOnBtnHelp.Height =btnHelp.Height;
            pnlOnBtnHelp.Top = btnHelp.Top;
            pnlFood.Visible = false;
            pnlDrinks.Visible = false;
            pnlDesert.Visible = false;
            pnlMyCart.Visible = false;
            pnlHelp.Visible = true;
        }

        private async void picClose_Click(object sender, EventArgs e)
        {
           this.Close();
        }

        private void picMinimize_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void picMaximize_Click(object sender, EventArgs e)
        {
            if (this.WindowState == FormWindowState.Normal)
            {
                this.WindowState = FormWindowState.Maximized;
            }
        }


        private void btnChicken_Click(object sender, EventArgs e)
        {
            counter++; 
            lblCChicken.Text = counter.ToString();
        }

        private void btnRice_Click(object sender, EventArgs e)
        {
            counter2++;
            lblCRice.Text = counter2.ToString();
        }

        private void btnNoodle_Click(object sender, EventArgs e)
        {
            counter3++;
            lblCNoodle.Text = counter3.ToString();
        }

        

        

        private void btnPudding_Click(object sender, EventArgs e)
        {
            counter6++;
            lblCPudding.Text = counter6.ToString();
        }

        private void btnIceCream_Click(object sender, EventArgs e)
        {
            counter7++;
            lblCIcecream.Text = counter7.ToString();
        }

        private void btnCake_Click(object sender, EventArgs e)
        {
            counter8++;
            lblCCake.Text = counter8.ToString();
        }


        private void btnCoffee_Click(object sender, EventArgs e)
        {
         counter9++;
            lblCCoffee.Text = counter9.ToString();

        }

        private void btnTea_Click(object sender, EventArgs e)
        {
         counter10++;
            lblCTea.Text = counter10.ToString();
        }

        

        private void btnJuice_Click(object sender, EventArgs e)
        {
            counter11++;
            lblCJuice.Text = counter11.ToString();
        }

        private void button1_Click_3(object sender, EventArgs e)
        {
            AddToCart("Chicken", 100, counter);
            AddToCart("Rice", 120, counter2);
            AddToCart("Noodles", 140, counter3);
            AddToCart("Pudding", 50, counter6);
            AddToCart("Ice Cream", 100, counter7);
            AddToCart("Cake", 70, counter8);
            AddToCart("Coffee", 100, counter9);
            AddToCart("Tea", 20, counter10);
            AddToCart("Juice", 100, counter11);

            CalculateTotal();
        }

        

        private void AddToCart(string itemName, int itemPrice, int itemQty)
        {
            if (itemQty > 0)
            {
                name = itemName;
                price = itemPrice;
                qty = itemQty;
                total = price * qty;
                this.dataGridView1.Rows.Add(name, price, qty, total);
            }
        }

        private void CalculateTotal()
        {
            int sum = 0;
            for (int row = 0; row < dataGridView1.Rows.Count; row++)
            {
                sum += Convert.ToInt32(dataGridView1.Rows[row].Cells[3].Value);
            }
            textBox1.Text = sum.ToString();
        }

    }
}  
  
