using System.Drawing;
using Games_Launcher.Properties;

namespace SapperGame
{
    class GetImage
    {
        private static readonly Image _sapperIcons = new Bitmap(Resources.tiles);
        private static readonly int _cellSize = Map.GetCellSize();

        public static Image FindNeededImage(int xPos, int yPos)
        {
            Image image = new Bitmap(_cellSize, _cellSize);
            Graphics g = Graphics.FromImage(image);
            g.DrawImage(_sapperIcons, new Rectangle(new Point(0, 0), new Size(_cellSize, _cellSize)), 0 + 32 * xPos, 0 + 32 * yPos, 33, 33, GraphicsUnit.Pixel);

            return image;
        }
    }
}
