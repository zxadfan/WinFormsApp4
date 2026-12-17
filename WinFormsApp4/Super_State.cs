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


    }
}
