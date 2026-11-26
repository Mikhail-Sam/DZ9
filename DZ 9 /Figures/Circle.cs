namespace Tumakov.Figures
{
    public class Circle : Point
    {
        private double _radius;

        public Circle(double radius = 1, int x = 0, int y = 0, string color = "Black", bool isVisible = true): base(x, y, color, isVisible)
        {
            _radius = radius;
        }

        public double CalculateArea()
        {
            return Math.PI * _radius * _radius;
        }

        public override void Draw()
        {
            Console.WriteLine(
                $"Окружность ({xPoint},{yPoint}), радиус: {_radius}, Площадь: {CalculateArea()}, Цвет: {_color}, Видима: {IsVisible}"
            );
        }
        public int xPoint => _x;
        public int yPoint => _y;
    }
}