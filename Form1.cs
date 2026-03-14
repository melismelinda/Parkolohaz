namespace ParkolohazSzimulacio
{
    public partial class Form1 : Form
    {
        string[] rendszamok = { "AA0001", "AAA001", "AAAA001" };
        Random vszg = new Random();
        public Form1()
        {
            InitializeComponent();
        }

        private void kilepesMenu_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        private void asztaliToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Autok autok_tabla = new Autok();
            Parkolasok parkolasok_tabla = new Parkolasok();

            for (int db = 1; db <= 10; db++)
            {
                Auto auto = new Auto(rendszamok[vszg.Next(0, rendszamok.Length)]);
                Parkolas parkolas;
                if (!autok_tabla.Beszuras(auto))
                {
                    parkolas = new Parkolas(auto.Rendszam, DateTime.Parse("0001-01-01 00:00:00"));
                }
                else
                {
                    parkolas = new Parkolas(auto.Rendszam, DateTime.Now);
                }
                parkolasok_tabla.Beszuras(parkolas);

            }
        }
    }

}
