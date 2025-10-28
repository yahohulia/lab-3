using System;

namespace Entity
{
    [Serializable]
    public class Circle
    {
        public Guid Id { get; set; }
        public string FillColor { get; set; }
        public string BorderColor { get; set; }
        public double Radius { get; set; }

        public double Area
        {
            get { return Math.PI * Radius * Radius; }
        }

        public double Circumference
        {
            get { return 2 * Math.PI * Radius; }
        }

        public Circle(string fillColor, string borderColor, double radius)
        {
            Id = Guid.NewGuid();
            
            if (string.IsNullOrWhiteSpace(fillColor))
                throw new ArgumentNullException(nameof(fillColor), "Fill color cannot be empty.");

            FillColor = fillColor;

            if (string.IsNullOrWhiteSpace(borderColor))
                throw new ArgumentNullException(nameof(borderColor), "Border color cannot be empty.");

            BorderColor = borderColor;

            if (radius <= 0)
                throw new ArgumentOutOfRangeException(nameof(radius), "Radius must be positive.");

            Radius = radius;
        }

        public Circle() { }

        public void ScaleRadius(double factor)
        {
            if (factor <= 0)
                throw new ArgumentOutOfRangeException(nameof(factor), "Scale factor must be positive.");

            Radius *= factor;
        }

        public override string ToString()
        {
            return $"Circle Information:\n" +
                   $"   Fill Color: {FillColor}\n" +
                   $"   Border Color: {BorderColor}\n" +
                   $"   Radius: {Radius:F2}\n" +
                   $"   Area: {Area:F2}\n" +
                   $"   Circumference: {Circumference:F2}\n" +
                   $"   ID: {Id}\n";
        }
    }
}
