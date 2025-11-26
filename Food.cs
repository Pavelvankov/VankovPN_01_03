using System;

namespace VankovPN_01_03
{
    public class Food
    {
        public string Name;
        public double Protein;
        public double Carbs;

        public Food(string name, double protein, double carbs)
        {
            Name = name;
            Protein = protein;
            Carbs = carbs;
        }

        public virtual double CalculateQ()
        {
            return Carbs * 8 + Protein * 5;
        }

        public virtual string GetInfo()
        {
            return $"Продукт: {Name}, Белки: {Protein}, Углеводы: {Carbs}, Качество Q: {CalculateQ()}";
        }
    }
}