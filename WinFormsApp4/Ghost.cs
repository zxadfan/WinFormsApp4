using System;
using System.Collections.Generic;
using System.Text;
using System.Drawing;
using System.Threading.Tasks;

namespace WinFormsApp4
{
    public class Ghost : Entity
    {
        public Ghost(int row, int col)
        {
            this.row = row;
            this.column = col;
        }

        public void hide()
        {

        }

        public void show()
        {

        }

        public override void Draw(Graphics g, int size)
        {
            
            Rectangle r = Tile(size);
            
            Brush brush = new SolidBrush(Color.MediumPurple);

            
            g.FillRectangle(brush, r.X + 2, r.Y + 2, r.Width - 4, r.Height - 4);

        }


    }
}
