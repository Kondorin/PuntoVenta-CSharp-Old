using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Punto_Venta
{
    public partial class ventas : Form
    {
        string[] monthsarray;
        


        public ventas()
        {
            InitializeComponent();
            fillcomboboxes();
        }

        private void fillcomboboxes()
        {
            var daysarray =
                new[] { "1", "2", "3",
                        "4", "5", "6",
                        "7", "8","9","10","11","12","13","14","15","16"
                ,"17","18","19","20","21","22","23","24","25","26","27","28","29","30"
                ,"31"};

            monthsarray = new[] { "ENERO","FEBRERO","MARZO","ABRIL","MAYO","JUNIO","JULIO"
            ,"AGOSTO","SEPTIEMBRE","OCTUBRE", "NOVIEMBRE", "DICIEMBRE"};

            cb_dia.DataSource = daysarray;
            cb_mes.DataSource = monthsarray;
        }
        private void ventas_Load(object sender, EventArgs e)
        {
            btn_day.BackColor = Color.Red;
            btn_month.BackColor = Color.Red;
            btn_year.BackColor = Color.Red;

            btn_day.Width = (this.Width * 2 / 20);
            btn_day.Height = (this.Height) * 1 / 21;
            btn_day.Location = new Point(10, 10);
            cb_dia.Width = (this.Width * 1 / 20);
            cb_dia.Height = this.Height * 1 / 15;
            cb_dia.Location = new Point(btn_day.Width * 3/2, 10);
            btn_month.Width = (this.Width * 2 / 20);
            btn_month.Height = (this.Height) * 1 / 21;
            btn_month.Location = new Point(cb_dia.Width * 9/2, 10);
            cb_mes.Width = (this.Width * 3 / 20);
            cb_mes.Height = this.Height * 1 / 15;
            cb_mes.Location = new Point(btn_month.Width * 7/2, 10);
            btn_year.Width = (this.Width * 2 / 20);
            btn_year.Height = (this.Height) * 1 / 21;
            btn_year.Location = new Point(cb_mes.Width * 7/2, 10);
           txt_year.Width = (this.Width * 2 / 20);
           txt_year.Height = this.Height * 1 / 15;
           txt_year.Location = new Point(btn_year.Width * 13/2, 10);
            btn_buscar.Width = (this.Width * 3 / 25);
            btn_buscar.Height = this.Height * 2 / 21;
            btn_buscar.Location = new Point(txt_year.Width * 16 / 2, 10);

            btn_limpiar.Width= (this.Width * 3 / 25);
            btn_limpiar.Height = (this.Height * 2 / 30);
            btn_limpiar.Location = new Point(txt_year.Width * 16 / 2, btn_buscar.Height * 6/5);

            dataGridView1.Height = this.Height * 5/6;
            dataGridView1.Width = this.Width * 3 / 4;
            dataGridView1.Location = new Point(10, btn_day.Height * 3 / 2);

            btn_calcular.Height = this.Height * 2 / 20;
            btn_calcular.Width = this.Width * 3 / 25;
            btn_calcular.Location = new Point(this.Width - dataGridView1.Columns[4].Width - btn_calcular.Width*1/2, this.Height * 1 / 3);
            txt_total.Height = this.Height * 2 / 20;
            txt_total.Width = this.Width * 3 / 25;
            txt_total.Location = new Point(this.Width - dataGridView1.Columns[4].Width - btn_calcular.Width * 1 / 2, (this.Height * 1 / 3) + btn_calcular.Height *3/2);
            btn_regresar.Height = this.Height * 2 / 20;
            btn_regresar.Width = this.Width * 3 / 25;
            btn_regresar.Location = new Point(this.Width - dataGridView1.Columns[4].Width - btn_calcular.Width *1/6, this.Height * 5/6);


            cb_dia.DropDownHeight = this.Height * 3 / 4;
            cb_mes.DropDownHeight = this.Height * 3 / 4;


        }

        private void btn_regresar_Click(object sender, EventArgs e)
        {
            inicio menu = new inicio();
            menu.Show();
            this.Hide();
        }

        private void btn_day_Click(object sender, EventArgs e)
        {
            if (btn_day.BackColor == Color.Red)
            {
                btn_day.BackColor = Color.Green;
            }
            else
            {
                btn_day.BackColor = Color.Red;
            }
            
        }

        private void btn_month_Click(object sender, EventArgs e)
        {
            if (btn_month.BackColor == Color.Red)
            {
                btn_month.BackColor = Color.Green;
            }
            else
            {
                btn_month.BackColor = Color.Red;
            }
            
        }

        private void btn_year_Click(object sender, EventArgs e)
        {
            if (btn_year.BackColor == Color.Red)
            {
                btn_year.BackColor = Color.Green;
            }
            else
            {
                btn_year.BackColor = Color.Red;
            }
        }

        private void btn_buscar_Click(object sender, EventArgs e)
        {

            MySqlConnection conexionBD = conexion.conexio();
            Boolean option = false;
            string sql = "";
            string month = cb_mes.SelectedIndex + 1 + "";
            string day = cb_dia.SelectedItem + "";
            string year = txt_year.Text+"";
            if ((btn_day.BackColor== Color.Green) && (btn_month.BackColor == Color.Green) && (btn_year.BackColor== Color.Green)
                && (!String.IsNullOrWhiteSpace(txt_year.Text)))
            {
                option = true;
                sql = "SELECT * FROM ventas WHERE day LIKE '" + day + "' AND month LIKE '"
                + month + "' AND year LIKE '" + year +"'";
            }else if((btn_day.BackColor == Color.Green) && (btn_month.BackColor == Color.Green) && (btn_year.BackColor == Color.Red))
            {
                option = true;
                sql = "SELECT * FROM ventas WHERE day LIKE '" + day + "' AND month LIKE '"
                + month + "'";
            }else if((btn_day.BackColor == Color.Green) && (btn_month.BackColor == Color.Red) && (btn_year.BackColor == Color.Green)
                && (!String.IsNullOrWhiteSpace(txt_year.Text)))
            {
                option = true;
                sql = "SELECT * FROM ventas WHERE day LIKE '" + day + "' AND year LIKE '" + year +"'";
            }else if ((btn_day.BackColor == Color.Red) && (btn_month.BackColor == Color.Green) && (btn_year.BackColor == Color.Green)&&
                (!String.IsNullOrWhiteSpace(txt_year.Text)))
            {
                option = true;
                sql = "SELECT * FROM ventas WHERE month LIKE '"
                + month + "' AND year LIKE '" + year + "'";
            }else if ((btn_day.BackColor == Color.Green) && (btn_month.BackColor == Color.Red) && (btn_year.BackColor == Color.Red))
            {
                option = true;
                sql = "SELECT * FROM ventas WHERE day LIKE '" + day + "'";
            }else if ((btn_day.BackColor == Color.Red) && (btn_month.BackColor == Color.Green) && (btn_year.BackColor == Color.Red))
            {
                option = true;
                sql = "SELECT * FROM ventas WHERE month LIKE '" + month + "'";
            } else if ((btn_day.BackColor == Color.Red) && (btn_month.BackColor == Color.Red) && (btn_year.BackColor == Color.Green))
            {
                option = true;
                sql = "SELECT * FROM ventas WHERE year LIKE '" + year + "'";
            }
            else
            {
                option = false;
            }
            if (option)
            {
                MySqlCommand cmd = new MySqlCommand(sql, conexionBD);
                MySqlDataReader myreader;
                try
                {
                    conexionBD.Open();
                    myreader = cmd.ExecuteReader();

                    string day1, month1, year1, hora, total = "";

                    while (myreader.Read())
                    {
                        day1 = myreader.GetString(2);
                        month1 = myreader.GetString(3);
                        year1 = myreader.GetString(4);
                        hora = myreader.GetString(5);
                        total = myreader.GetString(1);
                        dataGridView1.Rows.Add(day1, monthsarray[int.Parse(month1)-1], year1, hora, total);


                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                finally
                {
                    conexionBD.Close();
                }
            }
            else
            {
                MessageBox.Show("No ha seleccionado una fecha");
            }
            
        }

        private void btn_limpiar_Click(object sender, EventArgs e)
        {
            ventas vent = new ventas();
            vent.Show();
            this.Close();
        }

        private void btn_calcular_Click(object sender, EventArgs e)
        {
            float total = 0.0f;
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
               
               total += (float)Convert.ToDouble(row.Cells[4].Value.ToString());
   
            }
            txt_total.Text = total + "";
        }
    }
}
