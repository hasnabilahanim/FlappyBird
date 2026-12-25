namespace FlappyBird
// turunan dari ObjekGame
{
    public abstract class Buff : ObjekGame
    {
        public bool Diambil { get; private set; }

        protected Buff(float x, float y)
        {
            X = x;
            Y = y;
            Lebar = 26;
            Tinggi = 26;
        }

        public void Ambil(GameManager permainan)
        {
            Diambil = true;
            Aktifkan(permainan);
        }

        protected abstract Brush Warna { get; }
        protected abstract void Aktifkan(GameManager permainan);

        public override void Bergerak() => X -= 4;
        public override void Gambar(Graphics g) => g.FillEllipse(Warna, Area);
    }

    // pipa jadi lebih pendek
    public class BuffCelah : Buff
    {
        public BuffCelah(float x, float y) : base(x, y) { }
        protected override Brush Warna => Brushes.White;
        protected override void Aktifkan(GameManager permainan) => permainan.LonggarkanCelah();
    }

    // burung jadi lebih kecil
    public class BuffKecil : Buff
    {
        public BuffKecil(float x, float y) : base(x, y) { }
        protected override Brush Warna => Brushes.Orchid;
        protected override void Aktifkan(GameManager permainan) => permainan.KecilkanBurung();
    }
}