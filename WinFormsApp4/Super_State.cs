using System;
using System.Collections.Generic;
using System.Text;

namespace WinFormsApp4
{
    public sealed class Super_State : IState
    {

        private static Normal_State instance;

        private Super_State() { }

        public static Super_State Instance { get; } = new Super_State();



        public void Eat_Apple(Player player)
        {
            player.Heal();
        }

        public void Take_Diamond(Player player)
        {
            player.Diamonds += 2;
        }

        public void Hit_Ghost(Player player)
        {


            player.State = Normal_State.Instance;
        }



    }
}
