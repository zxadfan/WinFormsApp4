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




    }
}
