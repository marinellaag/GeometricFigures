namespace GeometricFigures.Backend
{
    public abstract class GeometricFigure
    {
        public string Name { get; set; }

        protected GeometricFigure(string name)
        {
            Name = name;
        }

        public abstract double GetArea();
        public abstract double GetPerimiter();

        public override string ToString()
        {
            return $"{Name,-15} => Area.....: {GetArea(),15:F5}     Perimiter: {GetPerimiter(),15:F5}";
        }
    }
}