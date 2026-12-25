namespace FlappyBird
{
    public class GameManager
    {
        private const int CelahNormal = 170;
        private const int DurasiBuff = 400;
        private int celah;
        private int sisaBuff;
        private const int JedaPipa = 55;

        private readonly List<ObjekGame> daftarObjek = new();
        private readonly Burung burung = new();
        private readonly Random acak = new();
        private readonly int lebarLayar;
        private readonly int tinggiLayar;
        private int hitunganTick;

        public int Skor { get; private set; }
        public bool GameOver { get; private set; }
        public int JumlahKoin { get; private set; }

        public int SkorTertinggi { get; private set; }
        private readonly string fileSkor = Path.Combine(AppContext.BaseDirectory, "skor.txt");

        public GameManager(int lebar, int tinggi)
        {
            lebarLayar = lebar;
            tinggiLayar = tinggi;
            if (File.Exists(fileSkor) && int.TryParse(File.ReadAllText(fileSkor), out int tersimpan))
                SkorTertinggi = tersimpan;
            Mulai();
        }

        // mengembalikan game ke awal
        public void Mulai()
        {
            daftarObjek.Clear();
            burung.Reset();
            daftarObjek.Add(burung);
            AkhiriBuff();
            hitunganTick = 0;
            Skor = 0;
            JumlahKoin = 0;
            GameOver = false;
        }

        public void LonggarkanCelah()
        {
            AkhiriBuff();
            celah = 400;
            sisaBuff = DurasiBuff;
        }

        public void KecilkanBurung()
        {
            AkhiriBuff();
            burung.Mengecil();
            sisaBuff = DurasiBuff;
        }

        private void AkhiriBuff()
        {
            celah = CelahNormal;
            burung.UkuranNormal();
            sisaBuff = 0;
        }

        // meneruskan tombol Spasi ke burung
        public void Lompat()
        {
            if (!GameOver) burung.Lompat();
        }

        // membuat pipa dengan celah acak
        private void TambahPipa()
        {
            int tinggi = acak.Next(150, tinggiLayar - celah);
            bool diAtas = acak.Next(2) == 0;
            float y = diAtas ? 0 : tinggiLayar - tinggi;
            daftarObjek.Add(new Pipa(lebarLayar, y, tinggi, true));
        }

        private void TambahItem()
        {
            int y = acak.Next(150, tinggiLayar - 150);
            int pilihan = acak.Next(6);
            if (pilihan == 0) daftarObjek.Add(new BuffCelah(lebarLayar, y));
            else if (pilihan == 1) daftarObjek.Add(new BuffKecil(lebarLayar, y));
            else daftarObjek.Add(new Koin(lebarLayar, y));
        }

        // jalan tiap tick: munculkan pipa, gerakkan objek, cek tabrakan, tambah skor, buang pipa yang sudah lewat, tambah koin
        public void Update()
        {
            if (GameOver) return;
            if (hitunganTick % JedaPipa == 0) TambahPipa();
            if (hitunganTick % JedaPipa == JedaPipa / 2) TambahItem();
            hitunganTick++;

            if (sisaBuff > 0 && --sisaBuff == 0) AkhiriBuff();

            foreach (ObjekGame objek in daftarObjek)
                objek.Bergerak();

            foreach (Pipa pipa in daftarObjek.OfType<Pipa>())
            {
                if (burung.Area.IntersectsWith(pipa.Area)) GameOver = true;
                if (pipa.CekDilewati(burung.X)) Skor++;
            }

            foreach (Koin koin in daftarObjek.OfType<Koin>())
                if (!koin.Diambil && burung.Area.IntersectsWith(koin.Area))
                {
                    koin.Ambil();
                    JumlahKoin++;
                }

            foreach (Buff buff in daftarObjek.OfType<Buff>())
            if (!buff.Diambil && burung.Area.IntersectsWith(buff.Area)) buff.Ambil(this);

            if (burung.Y < 0 || burung.Area.Bottom > tinggiLayar) GameOver = true;

            if (GameOver && Skor > SkorTertinggi)
            {
                SkorTertinggi = Skor;
                File.WriteAllText(fileSkor, SkorTertinggi.ToString());
            }

            daftarObjek.RemoveAll(o => o.Area.Right < 0
                || o is Koin { Diambil: true }
                || o is Buff { Diambil: true });        }

        public void Gambar(Graphics g)
        {
            foreach (ObjekGame objek in daftarObjek)
                objek.Gambar(g);

            using var font = new Font("Arial", 18, FontStyle.Bold);
            g.DrawString($"Skor: {Skor}", font, Brushes.Black, 10, 10);
            g.DrawString($"Koin: {JumlahKoin}", font, Brushes.DarkOrange, 10, 40);
            string teks = $"Tertinggi: {SkorTertinggi}";
                float x = lebarLayar - g.MeasureString(teks, font).Width - 10;
                g.DrawString(teks, font, Brushes.DarkBlue, x, 10);
            if (GameOver){
                g.DrawString("Game Over!", font, Brushes.Red, 110, 280);
                g.DrawString("Tekan R untuk restart", font, Brushes.Red, 110, 320);
            }
        }
    }
}