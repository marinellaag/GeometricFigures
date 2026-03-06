namespace GeometricFigures.Backend
{
    public class Parallelogram : Rectangle
    {
        private double _h;

        public Parallelogram(string name, double a, double b, double h) : base(name, a, b)
        {
            H = h;
        }

        public double H
        {
            get => _h;
            set => _h = ValidateH(value);
        }

        public override double GetArea()
        {
            return B * _h;
        }

        public override double GetPerimiter()
        {
            return 2 * (A + B);
        }

        private double ValidateH(double h)
        {
            if (h <= 0)
                throw new ArgumentOutOfRangeException(nameof(h), $"The height H: {h}, is not valid.");
            return h;
        }
    }
}