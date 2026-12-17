using System;
using System.Collections.Generic;
using System.Text;

namespace WinFormsApp4
{
    public class Item : Entity
    {

        public ItemType type;

        public Item(ItemType type, int row, int col)
        {
            this.type = type;
            this.row = row;
            this.column = col;
        }

        public override void Draw(Graphics g, int size)
        {

            Rectangle r = Tile(size);

            Brush brush;

            switch (this.type)
            {
                case ItemType.Door:
                    brush = new SolidBrush(Color.Brown);
                    break;
                case ItemType.Apple:
                    brush = new SolidBrush(Color.DarkBlue);
                    break;
                case ItemType.Award:
                    brush = new SolidBrush(Color.Yellow);
                    break;
                case ItemType.Wall:
                    brush = new SolidBrush(Color.Green);
                    break;
                case ItemType.Diamond:
                    brush = new SolidBrush(Color.Blue);
                    break;
                default:
                    brush = new SolidBrush(Color.Red);
                    break;
            }


            


            g.FillRectangle(brush, r.X + 2, r.Y + 2, r.Width - 4, r.Height - 4);

        }

    }
}
