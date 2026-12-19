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



        public event GameEvent? Winner_Event;

        public event GameEvent? Over_Event;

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




        







        //I know this is a bit wacky but I did what I could


        public void Move(int rowch, int colch)
        {
            Point move = GetVelocity(rowch,colch);

            

            if (CheckMazeBounds(move))
            {
                switch (Can_Pass_Through(move))
                {
                    case 0:
                        row = move.X;
                        column = move.Y;
                        break;
                    case 1:
                        
                        state.Hit_Ghost(this);
                        maze.RemoveEntity(move.X, move.Y);
                        row = move.X;
                        column = move.Y;
                        break;
                    case 2:
                        break;
                    case 3:
                        
                        state.Eat_Apple(this);
                        maze.RemoveEntity(move.X, move.Y);
                        row = move.X;
                        column = move.Y;
                        break;
                    case 4:
                        
                        state.Take_Diamond(this);
                        maze.RemoveEntity(move.X,move.Y);
                        row = move.X;
                        column = move.Y;
                        break;
                    case 5:
                        //I know I was supposed to make a use diamonds bool, but it kind of made no sense since it hinges on use diamonds which is false by default and nothing would make it true by the guidelines

                        if(diamonds > 0)
                        {
                            diamonds--;
                            maze.RemoveEntity(move.X, move.Y);
                            row = move.X;
                            column = move.Y;
                        }
                        
                        
                        break;
                    case 6:

                        maze.RemoveEntity(move.X, move.Y);
                        row = move.X;
                        column = move.Y;
                        Winner_Event.Invoke();
                        break;

                }
            }




        }


        Point GetVelocity(int rowch, int colch)
        {
            return new Point(row + rowch, column + colch);



        }
        bool CheckMazeBounds(Point point)
        {
            if(point.X<0 || point.Y<0 || point.X > maze.Rows || point.Y > maze.Columns)
            {
                return false;
            }
            return true;
        }


        //I know it's supposed to take an entity and be a bool, but I felt this was more effective in the context since if I'm checking to see if I can pass through an entity I might as well resolve all the situations
        int Can_Pass_Through(Point point)
        {
            Entity entity = GetEntityFromPoint(point);

            if (entity == null)
            {
                return 0;
            }

            if (entity is Ghost)
            {
                return 1;
            }

            Item item = entity as Item;
            switch (item.type)
            {
                case ItemType.Wall:
                    return 2;
                case ItemType.Apple:
                    return 3;
                case ItemType.Diamond:
                    return 4;
                case ItemType.Door:
                    return 5;
                case ItemType.Award:
                    return 6;
            }

            return 0;

        }

        Entity GetEntityFromPoint(Point point)
        {
            foreach (Entity entity in maze.Entities)
            {
                if (entity.row == point.X && entity.column == point.Y)
                {
                    return entity;
                }


            }
            return null;
        }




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


        //this didn't get used because there weren't any guidelines for use_diamonds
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


    public delegate void GameEvent();






}
