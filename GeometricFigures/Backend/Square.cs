namespace GeometricFigures.Backend
{
    public class Square : GeometricFigure
    {
        private double _a;

        public Square(string name, double a) : base(name)
        {
            A = a;
        }

        public double A
        {
            get => _a;
            set => _a = ValidateA(value);
        }

        public override double GetArea()
        {
            return _a * _a;
        }

        public override double GetPerimiter()
        {
            return 4 * _a;
        }

        private double ValidateA(double a)
        {
            if (a <= 0)
                throw new ArgumentOutOfRangeException(nameof(a), $"The side A: {a}, is not valid.");
            return a;
        }
    }
}