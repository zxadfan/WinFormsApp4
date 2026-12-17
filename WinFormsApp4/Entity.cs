using System;
using System.Collections.Generic;
using System.Text;
using System.Drawing;

namespace WinFormsApp4
{
    public abstract class Entity
    {
        public int row;
        public int column;

        

        public abstract void Draw(Graphics g, int size);

        public Rectangle Tile(int size) => new Rectangle(this.column * size, this.row * size, size, size);

    }
}
