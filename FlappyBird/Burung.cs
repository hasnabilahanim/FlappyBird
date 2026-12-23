namespace FlappyBird
// turunan dari ObjekGame
{
    public class Burung : ObjekGame
    {
        private float kecepatan;

        public Burung() => Reset();

        public void Reset()
        {
            X = 100;
            Y = 300;
            Lebar = 40;
            Tinggi = 30;
            kecepatan = 0;
        }

        public void Lompat() => kecepatan = -8;

        public override void Bergerak()
        {
            kecepatan += 0.5f;   // gravitasi
            Y += kecepatan;
        }

        public override void Gambar(Graphics g) =>
            g.FillEllipse(Brushes.Gold, Area);
    }
}