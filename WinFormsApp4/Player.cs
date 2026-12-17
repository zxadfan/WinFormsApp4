using System;
using System.Collections.Generic;
using System.Text;

namespace WinFormsApp4
{
    public class Player : Entity
    {

        private int energy;
        private int energy_max;
        private int diamonds;
        private int lives;
        private bool use_diamonds;
        private Direction current_Direction;
        private IState state;
        private Maze maze;

        public Player(int row, int column)
        {
            this.row = row;
            this.column = column;
            this.energy_max = 100;
            this.energy = 100;
            this.diamonds = 0;
            this.lives = 3;
            this.use_diamonds = false;
            this.current_Direction = Direction.NONE;
            this.state = Normal_State.Instance;
            this.maze = Maze.Instance;
        }

        public int Energy { get => energy; set => energy = value; }
        public int Energy_max { get => energy_max; set => energy_max = value; }
        public int Diamonds { get => diamonds; set => diamonds = value; }
        public int Lives { get => lives; set => lives = value; }
        public bool Use_diamonds { get => use_diamonds; set => use_diamonds = value; }
        public Direction Current_Direction { get => current_Direction; set => current_Direction = value; }
        public IState State { get => state; set => state = value; }










        public void Heal()
        {
            this.energy = this.energy_max;
        }

        void Lose_Life()
        {
            this.lives--;
            if(this.lives <= 0)
            {
                maze.GameOver();
            }
            else
            {
                Heal();
            }
        }

        public void Lose_Energy(int damage)
        {
            this.energy -= damage;
            if(this.energy <= 0)
            {
                Lose_Life();
            }

        }

        void Open_Door(Entity entity)
        {
            if (entity is Item)
            {
                Item item = (Item) entity;
                if (item.type == ItemType.Door)
                {
                    if(this.diamonds > 0 && this.use_diamonds)
                    {
                        maze.RemoveEntity(entity.row, entity.column);
                    }

                }
            }
        }


        public override void Draw(Graphics g, int size)
        {

            Rectangle r = Tile(size);

            Brush brush = new SolidBrush(Color.Red);


            g.FillRectangle(brush, r.X + 2, r.Y + 2, r.Width - 4, r.Height - 4);

        }






    }
}
