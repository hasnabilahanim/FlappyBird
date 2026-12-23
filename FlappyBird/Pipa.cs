namespace FlappyBird
// turunan dari ObjekGame
{
    public class Pipa : ObjekGame
    {
        private readonly bool penghitungSkor;
        private bool sudahDilewati;

        public Pipa(float x, float y, int tinggi, bool penghitungSkor)
        {
            X = x;
            Y = y;
            Lebar = 70;
            Tinggi = tinggi;
            this.penghitungSkor = penghitungSkor;
        }

        // geser kiri
        public override void Bergerak() => X -= 4;

        public override void Gambar(Graphics g) =>
            g.FillRectangle(Brushes.ForestGreen, Area);

        public bool CekDilewati(float posisiX)
        {
            if (!penghitungSkor || sudahDilewati || Area.Right >= posisiX)
                return false;
            sudahDilewati = true;
            return true;
        }
    }
}