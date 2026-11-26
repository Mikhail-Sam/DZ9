namespace Tumakov.Figures
{
    public abstract  class Figure
    {
        protected string _color;
        protected bool _isVisible;

        public Figure(string color = "Black", bool isVisible = true)
        {
            _color = color;
            _isVisible = isVisible;
        }

        public abstract void MoveHorizontal(int dx);
        public abstract void MoveVertical(int dy);

        public void ChangeColor(string newColor)
        {
            _color = newColor;
        }

        public bool IsVisible => _isVisible;

        public abstract void Draw();
    }
}