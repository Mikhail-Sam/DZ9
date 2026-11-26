namespace Tumakov.Figures
{
    public class Rectangle : Point
    {
        private double _width, _height; // ширина и высота 

        public Rectangle(double width = 1, double height = 1, int x = 0, int y = 0, string color = "Black", bool isVisible = true) : base(x, y, color, isVisible)
        {
            _width = width;
            _height = height;
        }

        public double CalculateArea()
        {
            return _width * _height;
        }

        public override void Draw()
        {
            Console.WriteLine(
                $"Прямоугольник ({xPoint},{yPoint}), ширина: {_width}, Высота: {_height}, Площадь: {CalculateArea()}, Цвет: {_color}, Видима: {IsVisible}"
            );
        }
        public int xPoint => _x;
        public int yPoint => _y;
    }
}