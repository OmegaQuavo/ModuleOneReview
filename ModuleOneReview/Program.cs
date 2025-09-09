namespace ModuleOneReview
{
    public class Program
    { public static double CircleArea(double radius)
        {
            return Math.PI * radius * radius;
        }
        public static double TriangleArea(double baseLength, double height)
        {
            return 0.5 * baseLength * height;
        }
        public static double RectangleArea(double length, double width)
        {
            return length * width;
        }
        public static double SquareArea(double side)
        {
            return side * side;
        }
        static void Main(string[] args)
        {
            
                // Circle
                Console.Write("Enter the radius of the circle: ");
                var radius = double.Parse(Console.ReadLine());
                Console.WriteLine($"Circle Area = {CircleArea(radius)}");

                // Triangle
                Console.Write("Enter the base length of the triangle: ");
                var baseLength = double.Parse(Console.ReadLine());
                Console.Write("Enter the height of the triangle: ");
                var height = double.Parse(Console.ReadLine());
                Console.WriteLine($"Triangle Area = {TriangleArea(baseLength, height)}");

                // Rectangle
                Console.Write("Enter the length of the rectangle: ");
                var length = double.Parse(Console.ReadLine());
                Console.Write("Enter the width of the rectangle: ");
                var width = double.Parse(Console.ReadLine());
                Console.WriteLine($"Rectangle Area = {RectangleArea(length, width)}");

                // Square
                Console.Write("Enter the side length of the square: ");
                var side = double.Parse(Console.ReadLine());
                Console.WriteLine($"Square Area = {SquareArea(side)}");
        }
    }
}
