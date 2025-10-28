using System;

namespace EntityService
{
    public class CircleModel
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