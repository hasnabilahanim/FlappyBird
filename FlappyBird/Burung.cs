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
            UkuranNormal();
            kecepatan = 0;
        }

        public void Lompat() => kecepatan = -8;
        public void Mengecil() { Lebar = 24; Tinggi = 18; }
        public void UkuranNormal() { Lebar = 40; Tinggi = 30; }

        public override void Bergerak()
        {
            kecepatan += 0.5f;   // gravitasi
            Y += kecepatan;
        }

        private static readonly Image sprite = MuatGambar("flappy00.png");
        public override void Gambar(Graphics g) => g.DrawImage(sprite, Area);
    }
}