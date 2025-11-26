using System;

namespace VankovPN_01_03
{
    public class FoodFats : Food
    {
        public double P;

        //класс потомок
        public FoodFats(string name, double protein, double carbs, double p) : base(name, protein, carbs)
        {
            P = p;
        }


        //метод расчета качества с Qp
        public double CalculateQp()
        {
            double q = base.CalculateQ();

            if (P >= 0 && P <= 20)
            {
                return q * 1.2 + P * 9;
            }
            else
            {
                return q * 1.5 + P * 10;
            }
        }
        //метод инф. о продкуте с жирами
        public override string GetInfo()
        {
            return $"Продукт: {Name}, Белки: {Protein}, Углеводы: {Carbs}, Жиры: {P}, Качество Qp: {CalculateQp():F2}";
        }
    }
}