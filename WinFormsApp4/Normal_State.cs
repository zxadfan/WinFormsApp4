using System;
using System.Collections.Generic;
using System.Text;

namespace WinFormsApp4
{
    public sealed class Normal_State : IState
    {
        private static Normal_State instance;

        private Normal_State() { }

        public static Normal_State Instance { get; } = new Normal_State();

        Random random = new Random();





        public void Eat_Apple(Player player)
        {
            player.Heal();
            player.State = Super_State.Instance;
        }

        public void Take_Diamond(Player player)
        {
            player.Diamonds++;
        }

        public void Hit_Ghost(Player player)
        {
            int dmg = random.Next(20, 31);


            player.Lose_Energy(dmg);
        }



    }
}
