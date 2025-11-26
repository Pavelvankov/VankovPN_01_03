using System;
using System.Windows.Forms;

namespace VankovPN_01_03
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            ShowHideControls();
        }

        private void ShowHideControls()
        {
            bool showFats = radioQp.Checked;
            label4.Visible = showFats;
            numFats.Visible = showFats;
        }

        private void radioQ_CheckedChanged(object sender, EventArgs e)
        {
            ShowHideControls();
        }

        private void radioQp_CheckedChanged(object sender, EventArgs e)
        {
            ShowHideControls();
        }

        //кнопка Рассчитать
        private void btnCalculate_Click(object sender, EventArgs e)
        {
            string name = txtName.Text;
            double protein = (double)numProtein.Value;
            double carbs = (double)numCarbs.Value;

            if (radioQ.Checked)
            {
                Food food = new Food(name, protein, carbs);
                lblResult.Text = food.GetInfo();
            }
            else if (radioQp.Checked)
            {
                double fats = (double)numFats.Value;

                if (fats < 0)
                {
                    MessageBox.Show("Жиры (P) должны быть больше или равны 0");
                    return;
                }
                //обект класса потомка 
                FoodFats foodP = new FoodFats(name, protein, carbs, fats);
                lblResult.Text = foodP.GetInfo();
            }
        }
    }
}