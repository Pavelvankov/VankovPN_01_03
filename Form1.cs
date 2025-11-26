using System;
using System.Windows.Forms;

namespace VankovPN_01_03
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnBase_Click(object sender, EventArgs e)
        {
            string name = txtName.Text;
            double protein = (double)numProtein.Value;
            double carbs = (double)numCarbs.Value;

            Food food = new Food(name, protein, carbs);
            lblResult.Text = food.GetInfo();
        }

        private void btnDerived_Click(object sender, EventArgs e)
        {
            string name = txtName.Text;
            double protein = (double)numProtein.Value;
            double carbs = (double)numCarbs.Value;
            double fats = (double)numFats.Value;

            if (fats < 0)
            {
                MessageBox.Show("Жиры должны быть больше или равны 0");
                return;
            }

            FoodWithFats foodP = new FoodWithFats(name, protein, carbs, fats);
            lblResult.Text = foodP.GetInfo();
        }
    }
}