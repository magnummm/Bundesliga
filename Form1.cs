using MySql.Data.MySqlClient;
using System;
using System.IO;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bundesliga
{
    public partial class Form1 : Form
    {
        MySqlConnection connection;
        DataTable heimtabelle;
        DataTable gasttabelle;
        List<TextBox> vereinsnamenTextboxListe = new List<TextBox>();
        List<TextBox> gewonnenTextboxListe = new List<TextBox>();
        List<TextBox> unentschiedenTextboxListe = new List<TextBox>();
        List<TextBox> verlorenTextboxListe = new List<TextBox>();
        List<TextBox> toreTextboxListe = new List<TextBox>();
        List<TextBox> gegentoreTextboxListe = new List<TextBox>();
        List<TextBox> spieleTextboxListe = new List<TextBox>();
        List<TextBox> differenzTextboxListe = new List<TextBox>();
        List<TextBox> punkteTextboxListe = new List<TextBox>();
        List<PictureBox> logoPictureboxListe = new List<PictureBox>();

        public Form1()
        {
            InitializeComponent();

            // hier Listen oder Arrays von UI-Elementen aufbauen.
            vereinsnamenTextboxListe.Add(vereinsname1);
            vereinsnamenTextboxListe.Add(vereinsname2);
            vereinsnamenTextboxListe.Add(vereinsname3);
            vereinsnamenTextboxListe.Add(vereinsname4);
            vereinsnamenTextboxListe.Add(vereinsname5);
            vereinsnamenTextboxListe.Add(vereinsname6);
            vereinsnamenTextboxListe.Add(vereinsname7);
            vereinsnamenTextboxListe.Add(vereinsname8);
            vereinsnamenTextboxListe.Add(vereinsname9);
            vereinsnamenTextboxListe.Add(vereinsname10);
            vereinsnamenTextboxListe.Add(vereinsname11);
            vereinsnamenTextboxListe.Add(vereinsname12);
            vereinsnamenTextboxListe.Add(vereinsname13);
            vereinsnamenTextboxListe.Add(vereinsname14);
            vereinsnamenTextboxListe.Add(vereinsname15);
            vereinsnamenTextboxListe.Add(vereinsname16);
            vereinsnamenTextboxListe.Add(vereinsname17);
            vereinsnamenTextboxListe.Add(vereinsname18);
            
            gewonnenTextboxListe.Add(gewonnen1);
            gewonnenTextboxListe.Add(gewonnen2);
            gewonnenTextboxListe.Add(gewonnen3);
            gewonnenTextboxListe.Add(gewonnen4);
            gewonnenTextboxListe.Add(gewonnen5);
            gewonnenTextboxListe.Add(gewonnen6);
            gewonnenTextboxListe.Add(gewonnen7);
            gewonnenTextboxListe.Add(gewonnen8);
            gewonnenTextboxListe.Add(gewonnen9);
            gewonnenTextboxListe.Add(gewonnen10);
            gewonnenTextboxListe.Add(gewonnen11);
            gewonnenTextboxListe.Add(gewonnen12);
            gewonnenTextboxListe.Add(gewonnen13);
            gewonnenTextboxListe.Add(gewonnen14);
            gewonnenTextboxListe.Add(gewonnen15);
            gewonnenTextboxListe.Add(gewonnen16);
            gewonnenTextboxListe.Add(gewonnen17);
            gewonnenTextboxListe.Add(gewonnen18);
           

            unentschiedenTextboxListe.Add(unentschieden1);
             unentschiedenTextboxListe.Add(unentschieden2);
             unentschiedenTextboxListe.Add(unentschieden3);
             unentschiedenTextboxListe.Add(unentschieden4);
             unentschiedenTextboxListe.Add(unentschieden5);
             unentschiedenTextboxListe.Add(unentschieden6);
             unentschiedenTextboxListe.Add(unentschieden7);
             unentschiedenTextboxListe.Add(unentschieden8);
             unentschiedenTextboxListe.Add(unentschieden9);
             unentschiedenTextboxListe.Add(unentschieden10);
             unentschiedenTextboxListe.Add(unentschieden11);
            unentschiedenTextboxListe.Add(unentschieden12);
            unentschiedenTextboxListe.Add(unentschieden13);
            unentschiedenTextboxListe.Add(unentschieden14);
            unentschiedenTextboxListe.Add(unentschieden15);
            unentschiedenTextboxListe.Add(unentschieden16);
            unentschiedenTextboxListe.Add(unentschieden17);
            unentschiedenTextboxListe.Add(unentschieden18);
           

            verlorenTextboxListe.Add(verloren1);
             verlorenTextboxListe.Add(verloren2);
             verlorenTextboxListe.Add(verloren3);
             verlorenTextboxListe.Add(verloren4);
             verlorenTextboxListe.Add(verloren5);
             verlorenTextboxListe.Add(verloren6);
             verlorenTextboxListe.Add(verloren7);
             verlorenTextboxListe.Add(verloren8);
             verlorenTextboxListe.Add(verloren9);
             verlorenTextboxListe.Add(verloren10);
            verlorenTextboxListe.Add(verloren11);
            verlorenTextboxListe.Add(verloren12);
            verlorenTextboxListe.Add(verloren13);
            verlorenTextboxListe.Add(verloren14);
            verlorenTextboxListe.Add(verloren15);
            verlorenTextboxListe.Add(verloren16);
            verlorenTextboxListe.Add(verloren17);
            verlorenTextboxListe.Add(verloren18);
           

            toreTextboxListe.Add(tore1);
             toreTextboxListe.Add(tore2);
             toreTextboxListe.Add(tore3);
             toreTextboxListe.Add(tore4);
             toreTextboxListe.Add(tore5);
             toreTextboxListe.Add(tore6);
             toreTextboxListe.Add(tore7);
             toreTextboxListe.Add(tore8);
             toreTextboxListe.Add(tore9);
             toreTextboxListe.Add(tore10);
            toreTextboxListe.Add(tore11);
            toreTextboxListe.Add(tore12);
            toreTextboxListe.Add(tore13);
            toreTextboxListe.Add(tore14);
            toreTextboxListe.Add(tore15);
            toreTextboxListe.Add(tore16);
            toreTextboxListe.Add(tore17);
            toreTextboxListe.Add(tore18);
          

            gegentoreTextboxListe.Add(gegentore1);
             gegentoreTextboxListe.Add(gegentore2);
             gegentoreTextboxListe.Add(gegentore3);
             gegentoreTextboxListe.Add(gegentore4);
             gegentoreTextboxListe.Add(gegentore5);
             gegentoreTextboxListe.Add(gegentore6);
             gegentoreTextboxListe.Add(gegentore7);
             gegentoreTextboxListe.Add(gegentore8);
             gegentoreTextboxListe.Add(gegentore9);
             gegentoreTextboxListe.Add(gegentore10);
            gegentoreTextboxListe.Add(gegentore11);
            gegentoreTextboxListe.Add(gegentore12);
            gegentoreTextboxListe.Add(gegentore13);
            gegentoreTextboxListe.Add(gegentore14);
            gegentoreTextboxListe.Add(gegentore15);
            gegentoreTextboxListe.Add(gegentore16);
            gegentoreTextboxListe.Add(gegentore17);
            gegentoreTextboxListe.Add(gegentore18);
          
            spieleTextboxListe.Add(spiele1);
            spieleTextboxListe.Add(spiele2);
            spieleTextboxListe.Add(spiele3);
            spieleTextboxListe.Add(spiele4);
            spieleTextboxListe.Add(spiele5);
            spieleTextboxListe.Add(spiele6);
            spieleTextboxListe.Add(spiele7);
            spieleTextboxListe.Add(spiele8);
            spieleTextboxListe.Add(spiele9);
            spieleTextboxListe.Add(spiele10);
            spieleTextboxListe.Add(spiele11);
            spieleTextboxListe.Add(spiele12);
            spieleTextboxListe.Add(spiele13);
            spieleTextboxListe.Add(spiele14);
            spieleTextboxListe.Add(spiele15);
            spieleTextboxListe.Add(spiele16);
            spieleTextboxListe.Add(spiele17);
            spieleTextboxListe.Add(spiele18);
           

            differenzTextboxListe.Add(differenz1);
            differenzTextboxListe.Add(differenz2);
            differenzTextboxListe.Add(differenz3);
            differenzTextboxListe.Add(differenz4);
            differenzTextboxListe.Add(differenz5);
            differenzTextboxListe.Add(differenz6);
            differenzTextboxListe.Add(differenz7);
            differenzTextboxListe.Add(differenz8);
            differenzTextboxListe.Add(differenz9);
            differenzTextboxListe.Add(differenz10);
            differenzTextboxListe.Add(differenz11);
            differenzTextboxListe.Add(differenz12);
            differenzTextboxListe.Add(differenz13);
            differenzTextboxListe.Add(differenz14);
            differenzTextboxListe.Add(differenz15);
            differenzTextboxListe.Add(differenz16);
            differenzTextboxListe.Add(differenz17);
            differenzTextboxListe.Add(differenz18);
           

            punkteTextboxListe.Add(punkte1);
            punkteTextboxListe.Add(punkte2);
            punkteTextboxListe.Add(punkte3);
            punkteTextboxListe.Add(punkte4);
            punkteTextboxListe.Add(punkte5);
            punkteTextboxListe.Add(punkte6);
            punkteTextboxListe.Add(punkte7);
            punkteTextboxListe.Add(punkte8);
            punkteTextboxListe.Add(punkte9);
            punkteTextboxListe.Add(punkte10);
            punkteTextboxListe.Add(punkte11);
            punkteTextboxListe.Add(punkte12);
            punkteTextboxListe.Add(punkte13);
            punkteTextboxListe.Add(punkte14);
            punkteTextboxListe.Add(punkte15);
            punkteTextboxListe.Add(punkte16);
            punkteTextboxListe.Add(punkte17);
            punkteTextboxListe.Add(punkte18);
           

            logoPictureboxListe.Add(pictureBox1);
            logoPictureboxListe.Add(pictureBox2);
            logoPictureboxListe.Add(pictureBox3);
            logoPictureboxListe.Add(pictureBox4);
            logoPictureboxListe.Add(pictureBox5);
            logoPictureboxListe.Add(pictureBox6);
            logoPictureboxListe.Add(pictureBox7);
            logoPictureboxListe.Add(pictureBox8);
            logoPictureboxListe.Add(pictureBox9);
            logoPictureboxListe.Add(pictureBox10);
            logoPictureboxListe.Add(pictureBox11);
            logoPictureboxListe.Add(pictureBox12);
            logoPictureboxListe.Add(pictureBox13);
            logoPictureboxListe.Add(pictureBox14);
            logoPictureboxListe.Add(pictureBox15);
            logoPictureboxListe.Add(pictureBox16);
            logoPictureboxListe.Add(pictureBox17);
            logoPictureboxListe.Add(pictureBox18);
            
            InitializeDatabase();
        }


        private void InitializeDatabase()
        {
            connection = new MySqlConnection("server=localhost;database=db_fussball;uid=fussball_admin;password=miezekatze");
            connection.Open();
        }

        private DataTable GetBundesligaTable()
        {
            MySqlCommand command = connection.CreateCommand();
            command.CommandText = "SELECT * FROM T_VEREINE ORDER BY g*3+u DESC, tore-gegentore DESC" ; //ASC Aufsteigende Reihenfolge, DESC Absteigende Reihenfolge

            DataTable datatable = new DataTable();
            MySqlDataReader reader = command.ExecuteReader();
            datatable.Load(reader);
            for (int i = 0; i < 18; i++)//datatable.Rows.Count
            {
                DataRow row = datatable.Rows[i];
                int spiele = 0;
                int differenz = 0;
                int punkte = 0;
                int p_vnr = Convert.ToInt32(row[0]);
                string verein = Convert.ToString(row[1]);
                int gewonnen = Convert.ToInt32(row[2]);
                int unentschieden = Convert.ToInt32(row[3]);
                int verloren = Convert.ToInt32(row[4]);
                int tore = Convert.ToInt32(row[5]);
                int gegentore = Convert.ToInt32(row[6]);
                spiele = gewonnen + unentschieden + verloren;
                differenz = tore - gegentore;
                punkte = gewonnen * 3 + unentschieden;
                
               

                if (i<=18)
                {
                    vereinsnamenTextboxListe[i].Text = verein;
                    spieleTextboxListe[i].Text = Convert.ToString(spiele);
                    differenzTextboxListe[i].Text = Convert.ToString(differenz);
                    gewonnenTextboxListe[i].Text = Convert.ToString(gewonnen);
                    unentschiedenTextboxListe[i].Text = Convert.ToString(unentschieden);
                    verlorenTextboxListe[i].Text = Convert.ToString(verloren);
                    toreTextboxListe[i].Text = Convert.ToString(tore);
                    gegentoreTextboxListe[i].Text = Convert.ToString(gegentore);
                    punkteTextboxListe[i].Text = Convert.ToString(punkte);
                    byte[] logo = (row[7]) as byte[];

                    MemoryStream ms = new MemoryStream(logo);
                    Bitmap b = new Bitmap(ms);
                    ms.Close();
                    logoPictureboxListe[i].Image = new Bitmap(b);

                }

                Console.WriteLine(p_vnr + " " + verein + " " + gewonnen + " " + unentschieden + " " + verloren + " " + tore + " " + gegentore);
            }

            return datatable;
        }
       /*private void UpdateSample()
        {
            MySqlCommand command = connection.CreateCommand();
            command.CommandText = "UPDATE T_VEREINE SET tore = @TORE WHERE p_verein_nr = @P_VNR";

            int geschosseneTore = 1001;
            command.Parameters.Add("@TORE", MySqlDbType.Int32);
            command.Parameters["@TORE"].Value = geschosseneTore;

            int vnr = 1;
            command.Parameters.AddWithValue("@P_VNR", vnr);

            try
            {
                int rowsAffected = command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                MessageBox.Show(ex.Message);
            }
        }*/

        private void button1_Click(object sender, EventArgs e)
        {
            heimtabelle = GetBundesligaTable();
            gasttabelle = GetBundesligaTable();

            //dataGridView1.DataSource = heimtabelle;
            
        }

        private void vereinsname5_TextChanged(object sender, EventArgs e)
        {

        }

       

        private void button2_Click(object sender, EventArgs e)
        {

            Form2 form = new Form2(heimtabelle, gasttabelle);
            form.ShowDialog(this);       
            

        }

        private void differenz1_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
