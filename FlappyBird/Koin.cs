namespace FlappyBird
// turunan dari ObjekGame
{
    public class Koin : ObjekGame
    {
        private readonly float yAwal;
        private float sudut;

        public bool Diambil { get; private set; }

        public Koin(float x, float y)
        {
            X = x;
            Y = y;
            yAwal = y;
            Lebar = 20;
            Tinggi = 20;
        }

        public void Ambil() => Diambil = true;

        public override void Bergerak()
        {
            X -= 4;
            sudut += 0.1f;
            Y = yAwal + MathF.Sin(sudut) * 20; // melayang naik-turun
        }

        public override void Gambar(Graphics g) =>
            g.FillEllipse(Brushes.Orange, Area);
    }
}