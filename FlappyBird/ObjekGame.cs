namespace FlappyBird
// Abstract class untuk Burung, Pipa, dan Koin; tiap kelas punya cara Bergerak() sendiri
{
    public abstract class ObjekGame
    {
        public float X { get; protected set; }
        public float Y { get; protected set; }
        public int Lebar { get; protected set; }
        public int Tinggi { get; protected set; }
        public RectangleF Area => new RectangleF(X, Y, Lebar, Tinggi);

        public abstract void Bergerak();
        public abstract void Gambar(Graphics g);

        protected static Image MuatGambar(string nama) =>
            Image.FromFile(Path.Combine(AppContext.BaseDirectory,
                "Gambar", "Gufiao_CuteFlappy_Free", nama));
    }
}