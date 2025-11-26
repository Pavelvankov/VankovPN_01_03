using System;

namespace VankovPN_01_03
{
    //базовй класс
    public class Food
    {
        public string Name; 
        public double Protein;
        public double Carbs;


        //констркутор класса
        public Food(string name, double protein, double carbs)
        {
            Name = name;
            Protein = protein;
            Carbs = carbs;
        }

        //метод расчета качества
        public virtual double CalculateQ()
        {
            return Carbs * 8 + Protein * 5;
        }

        //метод инф. о продкуте
        public virtual string GetInfo()
        {
            return $"Продукт: {Name}, Белки: {Protein}, Углеводы: {Carbs}, Качество Q: {CalculateQ():F2}";
        }
    }
}