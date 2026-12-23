namespace FlappyBird
{
    public partial class FlappyBird : Form
    {
        private readonly GameManager permainan;

        public FlappyBird()
        {
            InitializeComponent();
            DoubleBuffered = true;
            BackColor = Color.SkyBlue;
            // panggil GameManager dengan nama permainan
            permainan = new GameManager(ClientSize.Width, ClientSize.Height);
            KeyDown += TombolDitekan;
            Paint += GambarGame;
        }

        private void gameTimer_Tick(object sender, EventArgs e)
        {
            permainan.Update();
            Invalidate();
        }

        // event
        private void TombolDitekan(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space) permainan.Lompat();
            if (e.KeyCode == Keys.R && permainan.GameOver) permainan.Mulai();
        }

        // object
        private void GambarGame(object? sender, PaintEventArgs e) =>
            permainan.Gambar(e.Graphics);
    }
}