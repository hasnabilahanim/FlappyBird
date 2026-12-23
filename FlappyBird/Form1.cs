namespace FlappyBird
{
    public partial class FlappyBird : Form
    {
        private readonly Burung burung = new Burung();

        public FlappyBird()
        {
            InitializeComponent();
            DoubleBuffered = true;
            BackColor = Color.SkyBlue;
            KeyDown += TombolDitekan;
            Paint += GambarGame;
        }

        private void gameTimer_Tick(object sender, EventArgs e)
        {
            burung.Bergerak();
            if (burung.Y > ClientSize.Height) burung.Reset(); // sementara
            Invalidate();
        }

        // event
        private void TombolDitekan(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space) burung.Lompat();
        }

        // object
        private void GambarGame(object? sender, PaintEventArgs e)
        {
            burung.Gambar(e.Graphics);
        }
    }
}