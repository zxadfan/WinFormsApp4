using System;
using System.Collections.Generic;
using System.Text;

namespace WinFormsApp4
{
    public class Item : Entity
    {

        public ItemType type;




        public override void Draw(Graphics g, int size)
        {

            Rectangle r = Tile(size);

            Brush brush = new SolidBrush(Color.MediumPurple);


            g.FillRectangle(brush, r.X + 2, r.Y + 2, r.Width - 4, r.Height - 4);

        }

    }
}
