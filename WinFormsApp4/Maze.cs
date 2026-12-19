using System;
using System.Collections.Generic;
using System.Text;

namespace WinFormsApp4
{
    public sealed class Maze
    {

        private readonly string[] layout =
        {
            "########",
            "#...G.G#",
            "#.##..P#",
            "#..G.D.#",
            "#I.A.W.#",
            "########"
        };

        public List<Entity> Entities { get; } = new List<Entity>();
        public Player Player { get; private set; } = null;
        public int Rows => layout.Length;
        public int Columns => layout[0].Length;





        public Maze()
        {
            Entity entity = null;



            for (int row = 0; row < Rows; row++)
            {
                for (int col = 0; col < Columns; col++)
                {
                    entity = null;
                    //char ent = layout[row][col]; // layout[0][0]
                    switch (layout[row][col])
                    {
                        case '#':
                            entity = new Item(ItemType.Wall, row, col);
                            break;
                        case 'W':
                            entity = new Item(ItemType.Award, row, col);
                            break;
                        case 'I':
                            entity = new Item(ItemType.Diamond, row, col);
                            break;
                        case 'D':
                            entity = new Item(ItemType.Door, row, col);
                            break;
                        case 'A':
                            entity = new Item(ItemType.Apple, row, col);
                            break;
                        case 'G':
                            entity = new Ghost(row, col);
                            break;
                    }
                    if ((entity != null)) Entities.Add(entity);
                    if (layout[row][col] == 'P') Player = new Player(row, col);
                }
            }
            if (Player == null) throw new InvalidOperationException("The map must have a player.");
        }








        private static Maze instance;

        //private Maze() { }

        public static Maze Instance { get; } = new Maze();





        public void GameOver()
        {

        }

        public void RemoveEntity(int row, int column)
        {
            foreach (Entity entity in Entities)
            {
                if(row == entity.row && column == entity.column)
                {
                    Entities.Remove(entity);
                    break;
                }
            }

        }




        public void Draw(Graphics g, int tileSize)
        {
            foreach (Entity entity in Entities)
            {
                entity.Draw(g, tileSize);
            }

            Player.Draw(g, tileSize);
        }


    }
}
