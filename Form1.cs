using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Project_1_Make_your_Pizza
{
    public partial class Form1 : Form
    {
        int sizePrice = 0;
        int CrustPrice = 0;
        int ToppingsPrice = 0;
        String[] ToppingsStringArr = { "" , "", "" , "" , "" , "" };

        
        public Form1()
        {

            InitializeComponent();
            ResetForm();
            lb_Toppings.Text = ToppingsString();
            lb_Price.Text = "$" + (sizePrice + CrustPrice + ToppingsPrice).ToString();

        }

        private String ToppingsString()
        {
            String finalString = "";
            int counter = 0;
            foreach (string s in ToppingsStringArr)
            {
                if (s.Length > 0)
                {
                    if (finalString.Length == 0)
                        finalString += s;
                    else
                        finalString += ", " + s;
                    counter++;
                    if(counter == 3)
                    {
                        finalString += "\n";
                    }

                }
            }
            return finalString;
        }
        private void FormUpdate()
        {
            lb_Toppings.Text = ToppingsString();
            lb_Price.Text = "$" + ((sizePrice + CrustPrice + ToppingsPrice) * Convert.ToInt32(numericUpDown1.Value)).ToString() ;
        }
        private void ResetForm()
        {
            // enable groub boxes
            gb_Size.Enabled = true;
            gb_Crust.Enabled = true;
            gb_Toppings.Enabled = true;
            gb_WhereToEat.Enabled = true;
            // choose wanted radio buttons
            rb_Small.Checked = true;
            rb_ThinCrust.Checked = true;
            rb_EatIn.Checked = true;
            // clear check boxes
            cb_ExtraCheese.Checked = false;
            cb_GreenPeppers.Checked = false;
            cb_Mushrooms.Checked = false;
            cb_Olives.Checked = false;
            cb_Onion.Checked = false;
            cb_Tomatos.Checked = false;
            //
            btn_order.Enabled = true;
            numericUpDown1.Value = 1;
            
        }

        private void LockForm()
        {
            btn_order.Enabled = false;
            // Disable groub boxes
            gb_Size.Enabled = false;
            gb_Crust.Enabled = false;
            gb_Toppings.Enabled = false;
            gb_WhereToEat.Enabled = false;
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            lb_Size.Text = "Small";
            sizePrice = 20;
            FormUpdate();
        }

        private void rb_Medium_CheckedChanged(object sender, EventArgs e)
        {
            lb_Size.Text = "Medium";
            sizePrice = 30;
            FormUpdate();
        }

        private void rb_Large_CheckedChanged(object sender, EventArgs e)
        {
            lb_Size.Text = "Large";
            sizePrice = 40;
            FormUpdate();
        }

        private void rb_ThinCrust_CheckedChanged(object sender, EventArgs e)
        {
            lb_Crust.Text = "Thin";
            CrustPrice = 10;
            FormUpdate();
        }

        private void rb_thickCrust_CheckedChanged(object sender, EventArgs e)
        {
            lb_Crust.Text = "Thick";
            CrustPrice = 20;
            FormUpdate();
        }

        private void rb_EatIn_CheckedChanged(object sender, EventArgs e)
        {
            lb_WhereToEat.Text = "Eat In";
            FormUpdate();
        }

        private void rb_TakeAway_CheckedChanged(object sender, EventArgs e)
        {
            lb_WhereToEat.Text = "Take Away";
            FormUpdate();
        }

        private void cb_ExtraCheese_CheckedChanged(object sender, EventArgs e)
        {
            if (cb_ExtraCheese.Checked)
            {
                ToppingsStringArr[0] = "Extra Cheese";
                ToppingsPrice += 5;
            }
            else
            {
                ToppingsStringArr[0] = "";
                ToppingsPrice -= 5;
            }
            FormUpdate();
        }

        private void cb_Onion_CheckedChanged(object sender, EventArgs e)
        {
            if (cb_Onion.Checked)
            {
                ToppingsStringArr[1] = "Onion";
                ToppingsPrice += 5;
            }
            else
            {
                ToppingsStringArr[1] = "";
                ToppingsPrice -= 5;
            }
            FormUpdate();
        }

        private void cb_Mushrooms_CheckedChanged(object sender, EventArgs e)
        {
            if (cb_Mushrooms.Checked)
            {
                ToppingsStringArr[2] = "Mushrooms";
                ToppingsPrice += 5;
            }
            else
            {
                ToppingsStringArr[2] = "";
                ToppingsPrice -= 5;
            }
            FormUpdate();
        }

        private void cb_Olives_CheckedChanged(object sender, EventArgs e)
        {
            if (cb_Olives.Checked)
            {
                ToppingsStringArr[3] = "Olives";
                ToppingsPrice += 5;
            }
            else
            {
                ToppingsStringArr[3] = "";
                ToppingsPrice -= 5;
            }
            FormUpdate();
        }

        private void cb_Tomatos_CheckedChanged(object sender, EventArgs e)
        {
            if (cb_Tomatos.Checked)
            {
                ToppingsStringArr[4] = "Tomatos";
                ToppingsPrice += 5;
            }
            else
            {
                ToppingsStringArr[4] = "";
                ToppingsPrice -= 5;
            }
            FormUpdate();
        }

        private void cb_GreenPeppers_CheckedChanged(object sender, EventArgs e)
        {
            if (cb_GreenPeppers.Checked)
            {
                ToppingsStringArr[5] = "GreenPeppers";
                ToppingsPrice += 5;
            }
            else
            {
                ToppingsStringArr[5] = "";
                ToppingsPrice -= 5;
            }
            FormUpdate();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are You Sure to reset", "Confirmation", MessageBoxButtons.OKCancel
                , MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.OK)
            {
                ResetForm();
                FormUpdate();
            }
            else
            {
                MessageBox.Show("Cancelled", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btn_order_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are You Sure", "Confirmation", MessageBoxButtons.OKCancel
                , MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.OK)
            {
                MessageBox.Show("Order on the way","Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LockForm();
            }
            else
            {
                MessageBox.Show("Order Cancelled", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            FormUpdate();
        }
    }
}
