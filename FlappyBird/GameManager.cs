namespace FlappyBird
{
    public class GameManager
    {
        private const int Celah = 170;
        private const int JedaPipa = 90;

        private readonly List<ObjekGame> daftarObjek = new();
        private readonly Burung burung = new();
        private readonly Random acak = new();
        private readonly int lebarLayar;
        private readonly int tinggiLayar;
        private int hitunganTick;

        public int Skor { get; private set; }
        public bool GameOver { get; private set; }

        public GameManager(int lebar, int tinggi)
        {
            lebarLayar = lebar;
            tinggiLayar = tinggi;
            Mulai();
        }

        // mengembalikan game ke awal
        public void Mulai()
        {
            daftarObjek.Clear();
            burung.Reset();
            daftarObjek.Add(burung);
            hitunganTick = 0;
            Skor = 0;
            GameOver = false;
        }

        // meneruskan tombol Spasi ke burung
        public void Lompat()
        {
            if (!GameOver) burung.Lompat();
        }

        // membuat pipa atas dan bawah dengan celah acak
        private void TambahPipa()
        {
            int atas = acak.Next(60, tinggiLayar - Celah - 60);
            int bawah = atas + Celah;
            daftarObjek.Add(new Pipa(lebarLayar, 0, atas, true));
            daftarObjek.Add(new Pipa(lebarLayar, bawah, tinggiLayar - bawah, false));
        }

        private void TambahItem()
        {
            int y = acak.Next(150, tinggiLayar - 150);
            daftarObjek.Add(new Koin(lebarLayar, y));
        }

        // jalan tiap tick: munculkan pipa, gerakkan objek, cek tabrakan, tambah skor, buang pipa yang sudah lewat, tambah koin
        public void Update()
        {
            if (GameOver) return;
            if (hitunganTick % JedaPipa == 0) TambahPipa();
            if (hitunganTick % JedaPipa == JedaPipa / 2) TambahItem();
            hitunganTick++;

            foreach (ObjekGame objek in daftarObjek)
                objek.Bergerak();

            foreach (Pipa pipa in daftarObjek.OfType<Pipa>())
            {
                if (burung.Area.IntersectsWith(pipa.Area)) GameOver = true;
                if (pipa.CekDilewati(burung.X)) Skor++;
            }

            // koin menambah 5 skor
            foreach (Koin koin in daftarObjek.OfType<Koin>())
                if (!koin.Diambil && burung.Area.IntersectsWith(koin.Area))
                {
                    koin.Ambil();
                    Skor += 5;
                }

            if (burung.Y < 0 || burung.Area.Bottom > tinggiLayar) GameOver = true;

            daftarObjek.RemoveAll(o => o.Area.Right < 0 || o is Koin { Diambil: true });
        }

        public void Gambar(Graphics g)
        {
            foreach (ObjekGame objek in daftarObjek)
                objek.Gambar(g);

            using var font = new Font("Arial", 18, FontStyle.Bold);
            g.DrawString($"Skor: {Skor}", font, Brushes.Black, 10, 10);
            if (GameOver){
                g.DrawString("Game Over!", font, Brushes.Red, 110, 280);
                g.DrawString("Tekan R untuk restart", font, Brushes.Red, 110, 320);
            }
        }
    }
}