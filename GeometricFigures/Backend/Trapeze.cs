namespace GeometricFigures.Backend
{
    public class Trapeze : Triangle
    {
        private double _d;

        public Trapeze(string name, double a, double b, double c, double d, double h) : base(name, a, b, c, h)
        {
            D = d;
        }

        public double D
        {
            get => _d;
            set => _d = ValidateD(value);
        }

        public override double GetArea()
        {
            return (B + _d) * H / 2;
        }

        public override double GetPerimiter()
        {
            return A + B + C + _d;
        }

        private double ValidateD(double d)
        {
            if (d <= 0)
                throw new ArgumentOutOfRangeException(nameof(d), $"The side D: {d}, is not valid.");
            return d;
        }
    }
}