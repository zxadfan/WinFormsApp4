namespace WinFormsApp4
{
    public partial class Form1 : Form
    {
        private const int TileSize = 48;

        private readonly GameBoard board = new GameBoard();

        private Maze maze = null;


        public Form1()
        {
            InitializeComponent();



            Text = "Scary Maze Chica";


            ClientSize = new Size(8 * TileSize + 24, 6 * TileSize + 90);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            KeyPreview = true;






            board.SetBounds(12, 52, 8 * TileSize, 6 * TileSize);
            board.BackColor = Color.Beige;
            board.Paint += Board_Paint;

            BackColor = Color.Black;

            maze = new Maze();

            Controls.Add(board);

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
