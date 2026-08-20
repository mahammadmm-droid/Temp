namespace ConsoleApp58
{
    internal class Celsius
    {
        public double Degree { get; set; }

        public static implicit operator Celsius(Kelvin kelvin)
        {
            return new Celsius
            {
                Degree = kelvin.Degree - 273
            };
        }
    }
}
