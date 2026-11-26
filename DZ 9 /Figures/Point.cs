namespace Tumakov.Figures
{
    public class Point : Figure
    {
        protected int _x, _y;

        public Point(int x = 0, int y = 0, string color = "Black", bool isVisible = true) : base(color, isVisible)
        {
            _x = x;
            _y = y;
        }

        public override void MoveHorizontal(int dx)
        {
            _x += dx;
        }

        public override void MoveVertical(int dy)
        {
            _y += dy;
        }

        public override void Draw()
        {
            Console.WriteLine($"Точка ({_x},{_y}). Цвет: {_color}. Видима: {IsVisible}");
        }

    }
}