using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pizza_Project_1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        float CalculatePriceCrust()
        {
            if(Crust_thick.Checked)
            {
                return Convert.ToInt64(Crust_thick.Tag);
            }
            else 
            {
                return Convert.ToInt64(Crust_thin.Tag);
            }

        }
        float CalculatePriceToppings()
        {
            float price = 0;
            if(Toping_Extracheese.Checked)
            {
                price+= Convert.ToSingle(Toping_Extracheese.Tag);
            }
             if(Topping_Mashroom.Checked)
            {
                price += Convert.ToSingle(Topping_Mashroom.Tag);
               
            }
             if(Topping_Olives.Checked)
            {
                price += Convert.ToSingle(Topping_Olives.Tag);
            }
             if(Topping_Onion.Checked)
            {
                price += Convert.ToSingle(Topping_Onion.Tag);
            }
            if(Topping_Tomatos.Checked)
                    {
                    price += Convert.ToSingle(Topping_pepper.Tag);
                    }
            return price;
        }

        float CalculatePriceSize()
        {
            if (Size_Small.Checked)
            {
                return Convert.ToSingle(Size_Small.Tag);
            }
            else if (Size_meduim.Checked)
            {
                return Convert.ToSingle(Size_meduim.Tag);
            }
            else 
            {
                return (Convert.ToSingle(Size_large.Tag));
            }
        }
        float  CalculatePrice()
        {
            return (CalculatePriceSize() + CalculatePriceToppings() + CalculatePriceCrust());
        }
       void UpdatePrice()
        {
           Price.Text = CalculatePrice().ToString() + " £";
        }
        private void Price_TextChanged(object sender, EventArgs e)
        {
            UpdatePrice();
         


        }



        private void Order_Pizza_Click(object sender, EventArgs e)
        {
           // MessageBox.Show( "Are you sure to confirm this order?", "Confirmation", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
            if(MessageBox.Show("Are you sure to confirm this order?", "Confirmation", MessageBoxButtons.OKCancel, MessageBoxIcon.Question)==DialogResult.OK)
            {
                MessageBox.Show("Your order is confirmed, thank you for choosing us");
                Size_group.Enabled = false;
                Topping_group.Enabled = false;
                Crust_Typegroup.Enabled = false;
                Where_to_eat_group.Enabled = false;

            }
        }

        private void Reset_Form_Click(object sender, EventArgs e)
        {
            Size_group.Enabled = true;
            Topping_group.Enabled = true;
            Crust_Typegroup.Enabled = true;
            Where_to_eat_group.Enabled = true;
            Size_Small.Checked = true;
            Crust_thick.Checked = true;
            Toping_Extracheese.Checked = false;
            Topping_Mashroom.Checked = false;
            Topping_Olives.Checked = false;
            Topping_Onion.Checked = false;
            Topping_Tomatos.Checked = false;
            Topping_pepper.Checked = false;
            to_eat_in.Checked = false;
            to_takeout.Checked = false;
            UpdatePrice();
        }

        private void Size_Small_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();
        }
        void UpdateSize()
        {
            UpdatePrice();
            
            if(Size_Small.Checked)
            {
                Size_result.Text = "Small";
                return;
            }
           else if (Size_meduim.Checked)
            {
                Size_result.Text = "Meduim";
                return;
            }
            else if (Size_large.Checked)
            {
                Size_result.Text = "Large";
                return;
            }

        }

        private void Size_result_TextChanged(object sender, EventArgs e)
        {
            UpdatePrice();
            UpdateSize();
        }
        void UpdateCrust()
        {
            UpdatePrice();
            if(Crust_thick.Checked)
            {
                Crust_type_textbox.Text = "Thick";
                return;
            }
            else if(Crust_thin.Checked)
            {
                Crust_type_textbox.Text = "Thin";
                return;
            }
        }

        private void Crust_Typegroup_Enter(object sender, EventArgs e)
        {
            UpdatePrice();
            UpdateCrust();
        }

        void UpdateToppings()
        {
            UpdatePrice();
            string str = "";
            if(Toping_Extracheese.Checked)
            {
                str +="Extra Cheese,";
            }
             if(Topping_Mashroom.Checked)
            {
                str += "Mashroom,";
            }
             if(Topping_Olives.Checked)
            {
                str += "Olives,";
            }
            if (Topping_pepper.Checked)
            {
                str += "Pepper,";
            }
             if (Topping_Onion.Checked)
            {
                str += "Onion,";
            }
             if(Topping_Tomatos.Checked)
            {
                str += "Tomatos,";
            }
            if(str=="")
            {
                Topping_textBox.Text = "No Toppings";
                return;
            }
            Topping_textBox.Text = str;

        }
        private void Topping_group_Enter(object sender, EventArgs e)
        {
            //Topping_textBox.Text = " ";
            UpdatePrice();
            UpdateToppings();
        }

        private void Size_meduim_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();
        }

        private void Size_large_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();
        }

        private void Crust_thick_CheckedChanged(object sender, EventArgs e)
        {
            UpdateCrust();
        }

        private void Crust_thin_CheckedChanged(object sender, EventArgs e)
        {
            UpdateCrust();
        }

        private void Toping_Extracheese_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void Topping_Mashroom_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void Topping_Tomatos_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void Topping_Onion_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void Topping_Olives_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void Topping_pepper_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        void UpdateWheretoEat()
        {
            if(to_eat_in.Checked)
            {
                Wheretoeat_textBox.Text = "Eat in";
                return;
            }
            else
            {
                Wheretoeat_textBox.Text = "Take away";
                return;
            }
        }
        private void to_eat_in_CheckedChanged(object sender, EventArgs e)
        {
            UpdateWheretoEat();
        }

        private void to_takeout_CheckedChanged(object sender, EventArgs e)
        {
            UpdateWheretoEat();
        }
    }
}
