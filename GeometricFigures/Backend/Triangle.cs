namespace GeometricFigures.Backend
{
    public class Triangle : Rectangle
    {
        private double _c;
        private double _h;

        public Triangle(string name, double a, double b, double c, double h) : base(name, a, b)
        {
            C = c;
            H = h;
        }

        public double C
        {
            get => _c;
            set => _c = ValidateC(value);
        }

        public double H
        {
            get => _h;
            set => _h = ValidateH(value);
        }

        public override double GetArea()
        {
            return (B * _h) / 2;
        }

        public override double GetPerimiter()
        {
            return A + B + _c;
        }

        private double ValidateC(double c)
        {
            if (c <= 0)
                throw new ArgumentOutOfRangeException(nameof(c), $"The side C: {c}, is not valid.");
            return c;
        }

        private double ValidateH(double h)
        {
            if (h <= 0)
                throw new ArgumentOutOfRangeException(nameof(h), $"The height H: {h}, is not valid.");
            return h;
        }
    }
}