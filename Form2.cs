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
    public partial class Form2 : Form

    {

        MySqlConnection connection;
        public Form2(DataTable updateBundesligaTabelle, DataTable updateBundesligaTabelle1)
        {
            InitializeComponent();
            comboBox1.DataSource = updateBundesligaTabelle;
            comboBox1.DisplayMember = "vereinname";

            comboBox2.DataSource = updateBundesligaTabelle1;
            comboBox2.DisplayMember = "vereinname";

            InitializeDatabase();          
        }
        


        public string GetHeimMannschaft()
        {
            return comboBox1.Text.ToString();
        }

        public string GetGastMannschaft()
        {
            return comboBox2.Text.ToString();
        }
        private void BerechnungFuerDatenbank(int heimtore, int gasttore, string heimverein, string gastverein)//<--Werkzeugkasten
        {
            int heimgewonnen = 0;
            int gastgewonnen = 0;
            int heimverloren = 0;
            int gastverloren = 0;
            int heimunentschieden = 0;
            int gastunentschieden = 0;
            int heimgegentore = 0;
            int gastgegentore = 0;          


            if (heimtore == gasttore)
            {
                //unentschieden
                heimunentschieden += 1;
                gastunentschieden += 1;
                heimgegentore = gasttore;
                gastgegentore = heimtore;
            }
            if (heimtore < gasttore)
            {
                gastgewonnen += 1;
                heimverloren += 1;
                heimgegentore = gasttore;
                gastgegentore = heimtore;
                
            }
            if (heimtore > gasttore)
            {
                gastverloren += 1;
                heimgewonnen += 1;
                heimgegentore = gasttore;
                gastgegentore = heimtore;
            }
            string heimDB = "UPDATE T_VEREINE SET tore = tore + @heimtore, g = g + @heimgewonnen, u = u + @heimunentschieden, v = v + @heimverloren, gegentore = gegentore + @heimgegentore WHERE vereinname = @heimverein; ";
            string gastDB = "UPDATE T_VEREINE SET tore = tore + @gasttore, g = g + @gastgewonnen, u = u + @gastunentschieden, v = v + @gastverloren, gegentore = gegentore + @gastgegentore WHERE vereinname = @gastverein; ";
            
            
            MySqlCommand command = connection.CreateCommand();            
            command.CommandText = heimDB;            

            command.Parameters.Add("@heimverein", MySqlDbType.String);
            command.Parameters["@heimverein"].Value = heimverein;
            command.Parameters.Add("@heimtore", MySqlDbType.Int32);
            command.Parameters["@heimtore"].Value = heimtore;
            command.Parameters.Add("@heimgewonnen", MySqlDbType.Int32);
            command.Parameters["@heimgewonnen"].Value = heimgewonnen;
            command.Parameters.Add("@heimverloren", MySqlDbType.Int32);
            command.Parameters["@heimverloren"].Value = heimverloren;
            command.Parameters.Add("@heimunentschieden", MySqlDbType.Int32);
            command.Parameters["@heimunentschieden"].Value = heimunentschieden;
            command.Parameters.Add("@heimgegentore", MySqlDbType.Int32);
            command.Parameters["@heimgegentore"].Value = heimgegentore;
           

           
            try //erste Mannschaft
            {
                int rowsAffected = command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                MessageBox.Show(ex.Message);
            }

            command.CommandText = gastDB;

            command.Parameters.Add("@gastverein", MySqlDbType.String);
            command.Parameters["@gastverein"].Value = gastverein;
            command.Parameters.Add("@gasttore", MySqlDbType.Int32);
            command.Parameters["@gasttore"].Value = gasttore;
            command.Parameters.Add("gastgewonnen", MySqlDbType.Int32);
            command.Parameters["@gastgewonnen"].Value = gastgewonnen;
            command.Parameters.Add("@gastverloren", MySqlDbType.Int32);
            command.Parameters["@gastverloren"].Value = gastverloren;
            command.Parameters.Add("@gastunentschieden", MySqlDbType.Int32);
            command.Parameters["@gastunentschieden"].Value = gastunentschieden;
            command.Parameters.Add("@gastgegentore", MySqlDbType.Int32);
            command.Parameters["@gastgegentore"].Value = gastgegentore;
            
            try //zweite Mannschaft
            {
                int rowsAffected = command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                MessageBox.Show(ex.Message);
            }                                    

        }
        private void InitializeDatabase()
        {

            connection = new MySqlConnection("server=localhost;database=db_fussball;uid=fussball_admin;password=miezekatze");
            connection.Open();
        }

        /* private void UpdateSample()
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









         //Schutzgrad, Rückgabetyp, Methodenname (Parameter, Parameter) <- innerhalb des Konstruktors / Konstruktor immer in runden Klammern
         private void dateTimePicker1_ValueChanged(object sender, EventArgs e) //<---- Methodenkopf
         {
             label1.Text = dateTimePicker1.Value.ToLongDateString();     //<<----- Methodenrumpf
         }

         //Ok Button zur Datenübernahme
         private void btnGoToAdd_Click(object sender, EventArgs e)
         {
             int h_tore = Convert.ToInt32(aufab1.Value); //aufabFeld liefert dezimal und muss zum int konvertiert werden
             int g_tore = Convert.ToInt32(aufab2.Value);
             //string h_verein = Convert.ToString(comboBox1.Text); //Combobox liefert das markierte Objekt und muss in einen string konvertiert werden
             //string g_verein = Convert.ToString(comboBox2.Text);

             BerechnungFuerDatenbank(h_tore, g_tore , GetHeimMannschaft(), GetGastMannschaft());
             /*heimtore wert aus formular, gasttore wert aus formular, heimverein wert aus formular, gastvereinwert aus formular*/

    }

        private void aufab1_Click(object sender, EventArgs e)
        {
            
        }

        private void aufab2_Click(object sender, EventArgs e)
        {

        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }
    }
                       
}
