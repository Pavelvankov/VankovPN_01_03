using System;

namespace VankovPN_01_03
{
    public class FoodWithFats : Food
    {
        public double P;

        public FoodWithFats(string name, double protein, double carbs, double p) : base(name, protein, carbs)
        {
            P = p;
        }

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

        public override string GetInfo()
        {
            return $"Продукт: {Name}, Белки: {Protein}, Углеводы: {Carbs}, Жиры: {P}, Качество Qp: {CalculateQp():F2}";
        }
    }
}