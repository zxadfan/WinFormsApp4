using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace WinFormsApp4
{
    public partial class Form1 : Form
    {
        private const int TileSize = 48;

        private readonly GameBoard board = new GameBoard();

        private readonly Label status = new Label();

        private Maze maze = null;


        public Form1()
        {
            InitializeComponent();



            Text = "Scary Maze Chica";


            ClientSize = new Size(8 * TileSize + 24, 6 * TileSize + 90);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            KeyPreview = true;





            status.SetBounds(12, 10, 300, 35);
            status.ForeColor = Color.White;
            status.Font = new Font("Segoe UI", 10, FontStyle.Bold);






            board.SetBounds(12, 52, 8 * TileSize, 6 * TileSize);
            board.BackColor = Color.Beige;
            board.Paint += Board_Paint;

            BackColor = Color.Black;

            maze = new Maze();

            Controls.Add(board);
            UpdateStatus();

        }


















        private void UpdateStatus()
        {
            status.Text = $"Lives: {maze.Player.Lives} | Diamonds : {maze.Player.Diamonds}";
        }






        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {

            int rowch = 0; 
            int colch = 0;

            
            switch (keyData)
            {
                case Keys.Up:
                    rowch = -1;
                    break;
                case Keys.Down:
                    rowch = 1;
                    break;
                case Keys.Left:
                    colch = -1;
                    break;
                case Keys.Right:
                    colch = 1;
                    break;
                default:
                    return base.ProcessCmdKey(ref msg, keyData);
            }


            if(rowch != 0 || colch != 0)
            {
                maze.Player.Move(rowch, colch);
            }

            
            UpdateStatus();
            board.Invalidate();

            return true;
        }







        private sealed class GameBoard : Panel
        {
            public GameBoard()
            {
                TabStop = false;
                DoubleBuffered = true;
            }
        }



        private void Board_Paint(object sender, PaintEventArgs e)
        {
            maze.Draw(e.Graphics, TileSize);
        }



        








    }
}
