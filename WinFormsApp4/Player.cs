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

        public int Energy { get => energy; set => energy = value; }
        public int Energy_max { get => energy_max; set => energy_max = value; }
        public int Diamonds { get => diamonds; set => diamonds = value; }
        public int Lives { get => lives; set => lives = value; }
        public bool Use_diamonds { get => use_diamonds; set => use_diamonds = value; }
        public Direction Current_Direction { get => current_Direction; set => current_Direction = value; }
        public IState State { get => state; set => state = value; }







    }
}
