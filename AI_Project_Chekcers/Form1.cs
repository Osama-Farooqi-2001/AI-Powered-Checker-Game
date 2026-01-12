//using System;
//using System.Drawing;
//using System.Windows.Forms;

//namespace AI_Project
//{
//    // Main form for the Checkers game
//    public partial class Form1 : Form
//    {
//        private Button[,] Buttons = new Button[8, 8]; // 2D array of buttons for the board
//        private GameLogic Game = new GameLogic();     // Instance of the game logic
//        private int Selected_Row = -1, Selected_Column = -1; // Stores the first clicked square

//        // Form constructor
//        public Form1()
//        {
//            InitializeComponent(); // Initialize form components
//            CreateBoard();         // Create the 8x8 grid of buttons
//            Game.InitializeBoard(); // Initialize the checkers board in logic
//            UpdateBoardUI();       // Update button text to reflect initial board
//        }

//        // Creates the 8x8 grid of buttons representing the checkers board
//        private void CreateBoard()
//        {
//            this.ClientSize = new Size(400, 400); // Set form size to fit 8x8 buttons

//            // Loop through rows and columns to create buttons
//            for (int r = 0; r < 8; r++)
//            {
//                for (int c = 0; c < 8; c++)
//                {
//                    Button b = new Button(); // Create a new button
//                    b.Size = new Size(50, 50); // Set size of each button
//                    b.Location = new Point(c * 50, r * 50); // Position button
//                    b.Tag = (r, c); // Store its board coordinates in Tag
//                    b.Click += CellClick; // Attach click event handler
//                    Buttons[r, c] = b; // Store button in array
//                    this.Controls.Add(b); // Add button to the form
//                }
//            }
//        }

//        // Event handler when a button (cell) is clicked
//        private void CellClick(object sender, EventArgs e)
//        {
//            // Get the row and column of the clicked button from its Tag
//            var (r, c) = ((int, int))((Button)sender).Tag;

//            // If no square has been selected yet, select this one
//            if (Selected_Row == -1)
//            {
//                Selected_Row = r;
//                Selected_Column = c;
//            }
//            else // If a square is already selected, attempt to move
//            {
//                // Try to make the player move from (Selected_Row, Selected_Column) to (r,c)
//                if (Game.PlayerTurn(Selected_Row, Selected_Column, r, c))
//                {
//                    Game.ComputerTurn(); // If player's move was valid, let AI play
//                }

//                // Reset selection for the next move
//                Selected_Row = -1;
//                Selected_Column = -1;

//                // Update button texts to reflect new board state
//                UpdateBoardUI();
//            }
//        }

//        // Updates all button texts to show current pieces on the board
//        private void UpdateBoardUI()
//        {
//            for (int r = 0; r < 8; r++)
//            {
//                for (int c = 0; c < 8; c++)
//                {
//                    char piece = Game.Game_Board[r, c];
//                    Button btn = Buttons[r, c];

//                    // Set background color based on standard checkers board pattern
//                    if ((r + c) % 2 == 1) // Dark squares
//                    {
//                        btn.BackColor = Color.SaddleBrown;
//                    }
//                    else // Light squares
//                    {
//                        btn.BackColor = Color.Bisque;
//                    }

//                    // Set piece text
//                    btn.Text = piece == '.' ? "" : piece.ToString();

//                    // Set piece font bold and larger
//                    btn.Font = new Font("Arial", 22, FontStyle.Bold); // Increased font size

//                    // Set piece color
//                    if (piece == 'c' || piece == 'C') // CPU piece
//                    {
//                        btn.ForeColor = Color.White;
//                    }
//                    else if (piece == 'u' || piece == 'U') // User piece
//                    {
//                        btn.ForeColor = Color.Black;
//                    }
//                }
//            }
//        }


//    }
//}
using System;
using System.Drawing;
using System.Windows.Forms;

namespace AI_Project
{
    public partial class Form1 : Form
    {
        private Button[,] Buttons = new Button[8, 8];
        private GameLogic Game = new GameLogic();
        private int Selected_Row = -1, Selected_Column = -1;

        private Label lblScore;

        public Form1()
        {
            InitializeComponent();
            CreateScoreUI();
            CreateBoard();
            Game.InitializeBoard();
            UpdateBoardUI();
            UpdateScoreUI();
        }

        private void CreateScoreUI()
        {
            lblScore = new Label
            {
                Location = new Point(10, 410),
                Size = new Size(380, 30),
                Font = new Font("Arial", 12, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            };

            this.ClientSize = new Size(400, 450);
            this.Controls.Add(lblScore);
        }

        private void CreateBoard()
        {
            for (int r = 0; r < 8; r++)
                for (int c = 0; c < 8; c++)
                {
                    Button b = new Button
                    {
                        Size = new Size(50, 50),
                        Location = new Point(c * 50, r * 50),
                        Tag = (r, c)
                    };
                    b.Click += CellClick;
                    Buttons[r, c] = b;
                    this.Controls.Add(b);
                }
        }

        private void CellClick(object sender, EventArgs e)
        {
            var (r, c) = ((int, int))((Button)sender).Tag;

            if (Selected_Row == -1)
            {
                Selected_Row = r;
                Selected_Column = c;
            }
            else
            {
                if (Game.PlayerTurn(Selected_Row, Selected_Column, r, c))
                    Game.ComputerTurn();

                Selected_Row = -1;
                Selected_Column = -1;

                UpdateBoardUI();
                UpdateScoreUI();
            }
        }

        private void UpdateScoreUI()
        {
            lblScore.Text =
                $"User Captures: {Game.UserCaptures}   |   CPU Captures: {Game.CpuCaptures}";
        }

        private void UpdateBoardUI()
        {
            for (int r = 0; r < 8; r++)
                for (int c = 0; c < 8; c++)
                {
                    char piece = Game.Game_Board[r, c];
                    Button btn = Buttons[r, c];

                    btn.BackColor = (r + c) % 2 == 1 ? Color.SaddleBrown : Color.Bisque;
                    btn.Text = piece == '.' ? "" : piece.ToString();
                    btn.Font = new Font("Arial", 22, FontStyle.Bold);

                    if (piece == 'c' || piece == 'C') btn.ForeColor = Color.White;
                    else if (piece == 'u' || piece == 'U') btn.ForeColor = Color.Black;
                }
        }
    }
}
