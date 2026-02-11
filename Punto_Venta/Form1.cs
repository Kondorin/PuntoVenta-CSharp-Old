using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Punto_Venta
{
    public partial class Form1 : Form
    {
        private int conteo;
        private int textbox_focused = 1;
        private int textbox_focused2 = 1;
        List<string> productname = new List<string>();
        List<string> productcode = new List<string>();
        List<string> productprice = new List<string>();


        public Form1()
        {

            InitializeComponent();
            conteo = 0;
            fillcombobox();
        }

        public void fillcombobox()
        {
            MySqlConnection conexionBD = conexion.conexio();

            string sql = "select * from productos order BY producto ASC";
            MySqlCommand cmd = new MySqlCommand(sql, conexionBD);
            MySqlDataReader myreader;
            try
            {
                conexionBD.Open();
                myreader = cmd.ExecuteReader();


                while (myreader.Read())
                {
                    string sname = (myreader.GetString(2));
                    byte[] bytesUtf8 = Encoding.UTF8.GetBytes(sname);
                    sname = Encoding.UTF8.GetString(bytesUtf8);
                    productname.Add(sname);
                    productcode.Add(myreader.GetString(1));
                    productprice.Add(myreader.GetString(4));
                    comboBox1.Items.Add(sname);
                    
                }
            } catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                conexionBD.Close();
            }
            calculartotal();


        }

        private void Form1_Load(object sender, EventArgs e)
        {
           
            txt_total.ReadOnly = true;
            txt_cambio.ReadOnly = true;
            dataGridView1.ReadOnly = false;
            dataGridView1.Columns[0].ReadOnly = true;
            dataGridView1.Columns[1].ReadOnly = true;
            dataGridView1.Columns[2].ReadOnly = false;
            dataGridView1.Columns[3].ReadOnly = true;
            dataGridView1.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            quitarColor();
            textBox1.BackColor = Color.Orange;
            textBox1.Focus();
            txt_cantidad.MaxLength = 4;

            dataGridView1.Columns[1].DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dataGridView1.Columns[3].HeaderCell.Value = "Subtotal";

           lbl_precio.Width = this.Width * 1 / 15;
            lbl_precio.Text = "";
            lbl_precio.Location = new Point(label2.Width + 30, 5);
            lbl_precio.Visible = false;
            btn_auto.Width = this.Width * 1 / 10;
            btn_auto.Location = new Point(this.Width - btn_cerrar.Width * 7/2, 5);

            btn_agregar.BackColor = Color.FromArgb(224, 236, 235);
            btn_agregarkilo.BackColor = Color.FromArgb(224, 236, 235); 
            btn_registrarventa.BackColor = Color.FromArgb(224, 236, 235);
            btn_auto.BackColor = Color.FromArgb(107, 170, 255);
            this.dataGridView1.Font = new Font("Times",20);
            this.tot_articulos2.Font = new Font("Times", 30, FontStyle.Bold);
            this.tot_articulos2.Text = "0";


            txt_pago.Font = new Font(txt_pago.Font.FontFamily, 22);
            txt_total.Font = new Font(txt_total.Font.FontFamily, 22);
            txt_cambio.Font = new Font(txt_cambio.Font.FontFamily, 22);

            txt_total.BackColor = Color.FromArgb(170, 244, 91);
            lbl_total.BackColor = Color.FromArgb(170, 244, 91);
            
            lbl_comandos.BackColor = Color.Transparent;
            lbl_cantidad.BackColor = Color.Transparent;
            groupBox1.Width = (this.Width * 4 / 20);
            groupBox1.Height = (this.Height) * 5 / 20;
            groupBox1.Location = new Point(this.Width - this.Width * 5 / 25, this.Height * 4 / 20);
            lbl_producto.Width = (this.Width) * 1 / 16;
            lbl_producto.Height = (this.Height) * 1 / 20;
            lbl_producto.Location = new Point(0, label2.Height + 25);
            lbl_cantidad.Width = (this.Width) * 1 / 20;
            lbl_cantidad.Height = (this.Height) * 1 / 20;
            lbl_cantidad.Location = new Point((this.Width - this.Width * 5 / 14) - 75, label2.Height + 25);
            lbl_codigo.Width = (this.Width) * 1 / 17;
            lbl_codigo.Height = (this.Height) * 1 / 20;
            lbl_codigo.Location = new Point((this.Width - this.Width * 10 / 17) - 5, label2.Height + 25);
            btn_cerrar.Width = (this.Width * 1 / 15);
            btn_cerrar.Height = (this.Height * 1 / 23);
            btn_cerrar.Location = new Point(this.Width - btn_cerrar.Width);
            label2.Location = new Point(this.Width / 2, 5);
            label2.Text = DateTime.Now.ToLongTimeString() + DateTime.Now.ToLongDateString();
            textBox1.Height = textBox1.Height * 3;
            textBox1.Width = this.Width * 1 / 12;
            textBox1.Location = new Point((this.Width - this.Width * 5 / 9) + 75, label2.Height + 30);
            txt_cantidad.Height = textBox1.Height * 3;
            txt_cantidad.Width = this.Width * 1 / 20;
            txt_cantidad.Location = new Point((this.Width - this.Width * 5 / 19) - 50, label2.Height + 30);
            btn_agregar.Width = this.Width * 3 / 22;
            btn_agregar.Height = textBox1.Height * 2;
            btn_agregar.Location = new Point(this.Width - this.Width * 4 / 21, label2.Height + 30);
            comboBox1.Location = new Point((this.Width - this.Width * 9 / 10) + 10, label2.Height + 30);
            comboBox1.Height = textBox1.Height * 3;
            comboBox1.Width = this.Width * 4 / 14;
            listBox1.Height = this.Height / 2;
            listBox1.Width = this.Width * 8 / 14;
            listBox1.Location = new Point((this.Width - this.Width * 9 / 10) + 10, comboBox1.Height + comboBox1.Height*5/3);
            this.comboBox1.DropDownWidth = this.Width * 8 / 14;
            listBox1.Visible = false;
            listBox1.HorizontalScrollbar = true;
            txt_pago.Width = this.Width * 2 / 25;
            txt_cambio.Width = this.Width * 2 / 25;
            txt_total.Width = this.Width * 2 / 25;
            tot_articulos.Location = new Point((this.Width - this.Width) * 2 / 10, dataGridView1.Height + label2.Height + textBox1.Height * 5/2 + 30);
            tot_articulos.Height = this.Height * 1 / 23;
            tot_articulos.Width = this.Width * 1 / 23;
            tot_articulos2.Location = new Point(((this.Width - this.Width) * 2 / 10) + tot_articulos.Width, dataGridView1.Height + label2.Height + textBox1.Height * 5 / 2 + 30);
            tot_articulos2.Height = this.Height * 1 / 23;
            tot_articulos2.Width = this.Width * 1 / 23;
            lbl_comandos.Location = new Point(((this.Width - this.Width) * 2 / 10 ) + tot_articulos.Width + tot_articulos2.Width + 30, this.Height - tot_articulos.Height);



            label2.Location = new Point(0, 5);

            dataGridView1.Width = (this.Width * 4 / 5) - 10;
            dataGridView1.Height = this.Height * 5 / 7;
            dataGridView1.Location = new Point(5, label2.Height + textBox1.Height * 5 / 2);

            lbl_pago.Location = new Point((this.Width - dataGridView1.Columns[3].Width) -10, (dataGridView1.Height * 6 / 10) +40);
            lbl_total.Location = new Point((this.Width - dataGridView1.Columns[3].Width) -10, (dataGridView1.Height * 7 / 10) + 40);
            lbl_cambio.Location = new Point((this.Width - dataGridView1.Columns[3].Width)  -10, (dataGridView1.Height * 8 / 10) + 40);
            txt_pago.Location = new Point(this.Width - txt_pago.Width - txt_pago.Width * 1 / 4, (dataGridView1.Height * 6 / 10) + 40);
            txt_total.Location = new Point(this.Width - txt_total.Width - txt_total.Width * 1 / 4, (dataGridView1.Height * 7 / 10) + 40);
            txt_cambio.Location = new Point(this.Width - txt_cambio.Width - txt_cambio.Width * 1 / 4, (dataGridView1.Height * 8 / 10) + 40);
            btn_registrarventa.Width = this.Width * 3 / 22;
            btn_registrarventa.Height = textBox1.Height * 2;
            btn_registrarventa.Location = new Point(this.Width - btn_registrarventa.Width * 4/3, (dataGridView1.Height * 9 / 10) + 50);



            button1.Location = new Point(this.Width - dataGridView1.Columns[3].Width - lbl_total.Width - 3, dataGridView1.Height + 30);
            button1.Width = this.Width * 3 / 100;
            button1.Height = this.Height * 6 / 100;


        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            label2.Text = DateTime.Now.ToLongTimeString() + DateTime.Now.ToLongDateString();
        }

        private void calcularCambio()
        {
            float total = 0.0f;
            for (int i = 0; i < dataGridView1.Rows.Count; i++)
            {
                total += (float)Convert.ToDouble(dataGridView1[3, i].Value.ToString());
            }

            if (!String.IsNullOrWhiteSpace(txt_pago.Text) && (!String.IsNullOrWhiteSpace(txt_total.Text)))
            {
                float pago = (float)Convert.ToDouble(txt_pago.Text);
                if (pago < total)
                {
                    txt_cambio.Text = (pago - total) + "";
                    //MessageBox.Show("El pago es menor al total de la compra");
                }
                else
                {
                    //para que no muestre cambio negativo (-50)

                    txt_cambio.Text = (pago - total) + "";
                }

            }
            else if (String.IsNullOrWhiteSpace(txt_pago.Text))
            {
                //para que no muestre negativo
                txt_cambio.Text = "";
               // txt_cambio.Text = (total * -1) + "";
            }
        }
        private void calculartotal()
        {
            float total = 0.0f;
            for (int i = 0; i < dataGridView1.Rows.Count; i++)
            {
                total += (float)Convert.ToDouble(dataGridView1[3, i].Value.ToString());
            }
            txt_total.Text = total + "";
            textBox1.Clear();
            comboBox1.SelectedIndex = -1;
            txt_cantidad.Text = "1";
            txt_costokg.Clear();
            txt_kg.Clear();
            txt_costokgfinal.Clear();
            quitarColor();
            textBox1.BackColor = Color.Orange;
            textBox1.Focus();

            calcularCambio();
            //label2.Text = Int32.Parse(label2.Text)



        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void buscarProductos()
        {

            String codigo = textBox1.Text;
            String nombreproducto = comboBox1.Text;
            MySqlDataReader reader = null;
            string sql = "";
            bool buscarproducto = false;

            MySqlConnection conexionBD = conexion.conexio();
            conexionBD.Open();

            int cantidad = int.Parse(txt_cantidad.Text);
            if (codigo != "")
            {
                sql = "SELECT codigo, producto, size, precio FROM productos WHERE codigo =" + codigo + " LIMIT 1";

                buscarproducto = true;
            }
            else if (nombreproducto != "")
            {
                sql = "SELECT codigo, producto, size, precio FROM productos WHERE producto LIKE'" + nombreproducto + "' LIMIT 1";
                buscarproducto = true;
            }
            if (buscarproducto == true)
            {
                try
                {
                    MySqlCommand comando = new MySqlCommand(sql, conexionBD);
                    reader = comando.ExecuteReader();

                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            string product = reader.GetString(1);
                            string costo = reader.GetString(3);


                            dataGridView1.Rows.Add(costo, product, txt_cantidad.Text, float.Parse(costo) * cantidad);
                            tot_articulos2.Text = (int.Parse(tot_articulos2.Text) + cantidad) + "";
                        }
                        quitarColor();
                        textBox1.BackColor = Color.Orange;
                        textBox1.Focus();
                        textbox_focused = 1;
                        textbox_focused2 = 1;
                    }
                    else
                    {
                        MessageBox.Show("No se encontraron registros");
                    }
                }
                catch (MySqlException ex)
                {
                    MessageBox.Show("Error al buscar" + ex.Message);
                }
                finally
                {
                    conexionBD.Close();
                }
                calculartotal();
                if (dataGridView1.Rows.Count > 0)
                {
                    dataGridView1.CurrentCell = dataGridView1.Rows[dataGridView1.Rows.Count - 1].Cells[0];
                }
                SendKeys.Send("{DOWN}");
            }
           else
            {
                
                quitarColor();
                textBox1.BackColor = Color.Orange;
                textBox1.Focus();
                textbox_focused = 1;
                textbox_focused2 = 1;
            }



            // } 

        }

        private void Form1_Resize(object sender, EventArgs e)
        {
            Form1_Load(sender, e);

        }

        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {
       
        }

      

        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {


            if (e.KeyCode == Keys.Enter)
            {
                if (btn_auto.Text.Equals("AUTO"))
                {

                }
                else
                {
                    quitarColor();
                    txt_cantidad.BackColor = Color.Orange;
                    txt_cantidad.Focus();
                    txt_cantidad.SelectionStart = 0;
                    txt_cantidad.SelectionLength = txt_cantidad.Text.Length;
                }
                
            }

        }



        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void btn_cerrar_Click(object sender, EventArgs e)
        {
            inicio menu = new inicio();
            menu.Show();
            this.Close();

        }

        private void comboBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                quitarColor();
                txt_cantidad.BackColor = Color.Orange;
                txt_cantidad.Focus();
            }

        }

        private void btn_agregar_KeyDown(object sender, KeyEventArgs e)
        {

        }

        private void btn_agregar_KeyUp(object sender, KeyEventArgs e)
        {

        }

        private void txt_cantidad_TextChanged(object sender, EventArgs e)
        {
            quitarColor();
            txt_cantidad.BackColor = Color.Orange;
        }

        private void txt_cantidad_KeyUp(object sender, KeyEventArgs e)
        {

        }

        private void txt_cantidad_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btn_agregar.Focus();

            }
        }

        private void txt_cantidad_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))

            {
                e.Handled = true;

            }
        }

        private void btn_agregar_Click(object sender, EventArgs e)
        {
            if (txt_cantidad.Text == "" | txt_cantidad.Text=="0")
            {
                MessageBox.Show("La cantidad minima solo puede ser '1'");
                txt_cantidad.Text = "1";
                txt_cantidad.SelectionStart = 0;
                txt_cantidad.SelectionLength = txt_cantidad.Text.Length;
                quitarColor();
                txt_cantidad.BackColor = Color.Orange;
                txt_cantidad.Focus();
            }
            else
            {
                buscarProductos();
                dataGridView1.AutoResizeColumns();
                
            }

        }

        private void btn_agregar_MouseHover(object sender, EventArgs e)
        {
            btn_agregar.BackColor = Color.Black;
            btn_agregar.ForeColor = Color.White;
        }

        private void btn_agregar_MouseMove(object sender, MouseEventArgs e)
        {
            btn_agregar.BackColor = Color.Black;
            btn_agregar.ForeColor = Color.White;
        }

        private void btn_agregar_MouseLeave(object sender, EventArgs e)
        {
            btn_agregar.BackColor = Color.FromArgb(224, 236, 235);
            btn_agregar.ForeColor = Color.Black;
        }

        private void txt_preciokilo_TextChanged(object sender, EventArgs e)
        {

        }

        private void quitarColor()
        {
            textBox1.BackColor = Color.White;
            txt_cantidad.BackColor = Color.White;
            txt_costokg.BackColor = Color.White;
            txt_kg.BackColor = Color.White;
            txt_costokgfinal.BackColor = Color.White;
            txt_pago.BackColor = Color.White;
            txt_cambio.BackColor = Color.White;
            

        }

        private void btn_agregarkilo_Click(object sender, EventArgs e)
        {
            string productox = "";
            if (!String.IsNullOrWhiteSpace(txt_costokgfinal.Text))
            {
                if (tot_articulos2.Text=="")
                {
                    productox = "1";
                }
                else
                {
                    productox = (int.Parse(tot_articulos2.Text) + 1) +"";
                }
                if (!String.IsNullOrWhiteSpace(txt_costokg.Text) && (!String.IsNullOrWhiteSpace(txt_kg.Text)))
                {
                    dataGridView1.Rows.Add(txt_costokg.Text, "PRODUCTO " + productox, txt_kg.Text, (float)Convert.ToDouble(txt_costokgfinal.Text));
                    tot_articulos2.Text = int.Parse(tot_articulos2.Text) + 1 + "";
                }
                else
                {
                    //para si agrega un producto sin kg
                    dataGridView1.Rows.Add((float)Convert.ToDouble(txt_costokgfinal.Text), "PRODUCTO " + productox, "1", (float)Convert.ToDouble(txt_costokgfinal.Text));
                    tot_articulos2.Text = int.Parse(tot_articulos2.Text) + 1 + "";
                }

                

            }
            else
            {
                MessageBox.Show("No se puede añadir, por que el cuadro no tiene valor");
                
                
            }
            quitarColor();
            textBox1.BackColor = Color.Orange;
            textBox1.Focus();
            textbox_focused = 1;
            textbox_focused2 = 1;
            calculartotal();

            if (dataGridView1.Rows.Count > 0)
            {
                dataGridView1.CurrentCell = dataGridView1.Rows[dataGridView1.Rows.Count - 1].Cells[0];
            }
            SendKeys.Send("{DOWN}");

        }



        private void btn_calcular_Click(object sender, EventArgs e)
        {
            if (!String.IsNullOrWhiteSpace(txt_costokg.Text) && !String.IsNullOrWhiteSpace(txt_kg.Text))
            {
                float costoporkg = (float)Convert.ToDouble(txt_costokg.Text);
                float kg = (float)Convert.ToDouble(txt_kg.Text);
                txt_costokgfinal.Text = costoporkg * kg + "";
            }
            quitarColor();
            btn_agregarkilo.Focus();


        }

        private void txt_costokg_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                quitarColor();
                txt_kg.BackColor = Color.Orange;
                txt_kg.Focus();

            }
        }

        private void txt_kg_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btn_agregarkilo.Focus();
                txt_kg.BackColor = Color.White;

            }
        }

        private void btn_calcular_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btn_agregar.Focus();

            }
        }

        private void btn_agregarkilo_KeyDown(object sender, KeyEventArgs e)
        {

        }

        private void txt_pago_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btn_registrarventa.Focus();

            }
        }

        private void btn_calcularcambio_Click(object sender, EventArgs e)
        {


            DateTime date = DateTime.Now;
            string day = date.ToString("dd");
            string month = date.ToString("MM");
            if (int.Parse(day)<10)
            {
                day = day.Replace("0", "");
            }
            if (int.Parse(month)<10)
            {
                month = month.Replace("0", "");
            }
            
            string year = date.ToString("yyyy");
            string time = date.ToString("h:mm tt");
           
            if (!String.IsNullOrWhiteSpace(txt_total.Text) && txt_total.Text != "0")
            {
                float total = (float)Convert.ToDouble(txt_total.Text);

                DialogResult dialogResult = MessageBox.Show("¿QUIERES REGISTRAR LA VENTA?", "REGISTRAR VENTA", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (dialogResult== DialogResult.Yes)
                {
                    MySqlConnection conexionBD = conexion.conexio();
                    conexionBD.Open();
                    string sql = "insert into ventas(total,day,month,year,time) values ('" + total + "','" + day + "','" + month
                        + "','" + year + "','" + time +"')";


                    try
                    {
                        MySqlCommand cmd = new MySqlCommand(sql, conexionBD);
                        cmd.ExecuteNonQuery();
                        //MessageBox.Show("Registro guardado exitosamente");
                        nuevaVenta();


                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error al registrar venta " + ex.Message);
                    }
                    finally
                    {
                        conexionBD.Close();
                    }


                }
                else if (dialogResult == DialogResult.No)
                {
                    nuevaVenta();
                }


            }
            else
            {
                MessageBox.Show("NO SE PUEDE REGISTRAR UNA VENTA VACIA");
            }
            quitarColor();
            textBox1.BackColor = Color.Orange;
            textBox1.Focus();


        }

        private void txt_pago_TextChanged(object sender, EventArgs e)
        {
            quitarColor();
            txt_pago.BackColor = Color.Orange;
            if (!String.IsNullOrWhiteSpace(txt_pago.Text) && (!String.IsNullOrWhiteSpace(txt_total.Text)))
            {
                float total = (float)Convert.ToDouble(txt_total.Text);

                if (txt_pago.Text.Length > 0 && txt_pago.Text[0] == '.')
                {
                    txt_cambio.Text = ((float)Convert.ToDouble("0" + txt_pago.Text) - total) + "";
                }
                else
                {
                    txt_cambio.Text = ((float)Convert.ToDouble(txt_pago.Text) - total) + "";
                }
                
            }
            else
            {
                txt_cambio.Text = "";
            }

        }

        private void txt_pago_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) &&
                (e.KeyChar != '.'))
            {
                e.Handled = true;
            }

            // only allow one decimal point
            if ((e.KeyChar == '.') && ((sender as TextBox).Text.IndexOf('.') > -1))
            {
                e.Handled = true;
            }

        }

        private void nuevaVenta(){
            textBox1.Text = "";
            txt_cantidad.Text = "1";
            txt_costokg.Text = "";
            txt_costokgfinal.Text = "";

            txt_pago.Text = "";
            txt_total.Text = "0";
            txt_cambio.Text = "0";
            tot_articulos2.Text = "0";
            dataGridView1.Rows.Clear();
            quitarColor();
            textBox1.BackColor = Color.Orange;
            textBox1.Focus();
            textbox_focused = 1;
            textbox_focused2 = 1;
    }

        private void calculartodo()
        {
            float totaltemporal = 0.0f;
            float cantidad = 0;
            float total = 0.0f;
            float cantidad_articulos = 0;
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                totaltemporal = (float)Convert.ToDouble(row.Cells[0].Value.ToString());
                cantidad = (float)Convert.ToDouble(row.Cells[2].Value.ToString());
                total += (totaltemporal * cantidad);
                row.Cells[3].Value = totaltemporal * cantidad;
                tot_articulos2.Text = (int.Parse(tot_articulos2.Text) + cantidad + "");
                cantidad_articulos += cantidad;
            }

            tot_articulos2.Text = cantidad_articulos + "";
            calculartotal();
            calcularCambio();
        }

       

        private void txt_costokg_TextChanged(object sender, EventArgs e)
        {
            quitarColor();
            txt_costokg.BackColor = Color.Orange;
            if (!String.IsNullOrWhiteSpace(txt_kg.Text) && (!String.IsNullOrWhiteSpace(txt_costokg.Text)))
            {
                txt_costokgfinal.Text = ((float)Convert.ToDouble(txt_kg.Text) * (float)Convert.ToDouble(txt_costokg.Text)) + "";
            }
            else
            {
                txt_costokgfinal.Text = "";
            }
        }

        private void txt_costokg_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) &&
                   (e.KeyChar != '.'))
            {
                e.Handled = true;
            }

            // only allow one decimal point
            if ((e.KeyChar == '.') && ((sender as TextBox).Text.IndexOf('.') > -1))
            {
                e.Handled = true;
            }
        }

        private void txt_kg_TextChanged(object sender, EventArgs e)
        {
            quitarColor();
            txt_kg.BackColor = Color.Orange;
            if (!String.IsNullOrWhiteSpace(txt_kg.Text) && (!String.IsNullOrWhiteSpace(txt_costokg.Text)))
            {
                if (txt_kg.Text.Length > 0 && txt_kg.Text[0] == '.')
                {
                    txt_costokgfinal.Text = ((float)Convert.ToDouble("0" + txt_kg.Text) * (float)Convert.ToDouble(txt_costokg.Text)) + "";
                }
                else
                {
                    txt_costokgfinal.Text = ((float)Convert.ToDouble(txt_kg.Text) * (float)Convert.ToDouble(txt_costokg.Text)) + "";
                }
                    
            }
            else
            {
                txt_costokgfinal.Text = "";
            }
        }

        private void txt_kg_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) &&
                   (e.KeyChar != '.'))
            {
                e.Handled = true;
            }

            // only allow one decimal point
            if ((e.KeyChar == '.') && ((sender as TextBox).Text.IndexOf('.') > -1))
            {
                e.Handled = true;
            }
        }

        private void btn_confirmar_Click(object sender, EventArgs e)
        {
            
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            var current = dataGridView1.CurrentRow;
            if (current != null) // Means that you've not clicked the column header
            {
                DataGridView dgv = sender as DataGridView;
                if (dgv == null)
                    return;


                if (dgv.CurrentRow.Selected)
                {
                    string nombredelproducto = "";
                    float totaltemporal = 0;
                    int index = 0;
                    int cantidad = 0;
                    float cantidad_fraccion = 0;
                    foreach (DataGridViewRow row in dataGridView1.SelectedRows)
                    {

                        nombredelproducto = row.Cells[1].Value.ToString();
                        totaltemporal = (float)Convert.ToDouble(row.Cells[3].Value.ToString());
                        cantidad_fraccion = (float)Convert.ToDouble(row.Cells[3].Value);
                        if (cantidad_fraccion < 1)
                        {
                            cantidad = 1;
                        }
                        else
                        {
                            cantidad = int.Parse(row.Cells[2].Value.ToString());
                        }
                        
                        
                        index = row.Index;

                    }

                    if (MessageBox.Show("¿QUITAR '" + nombredelproducto + "'CON COSTO $" + totaltemporal + " DE LA COMPRA?", "QUITAR PRODUCTO",
                        MessageBoxButtons.YesNo,
                       MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        txt_total.Text = ((float)Convert.ToDouble(txt_total.Text) - totaltemporal) + "";
                        tot_articulos2.Text = (int.Parse(tot_articulos2.Text) - cantidad) + "";


                        dataGridView1.Rows.RemoveAt(index);
                        quitarColor();
                        textBox1.BackColor = Color.Orange;
                        textBox1.Focus();
                        textbox_focused = 1;
                        textbox_focused2 = 1;

                    }
                    else
                    {
                        quitarColor();
                        textBox1.BackColor = Color.Orange;
                        textBox1.Focus();
                        textbox_focused = 1;
                        textbox_focused2 = 1;
                    }
                    

                }

                dataGridView1.ClearSelection();
                calcularCambio();
            }
            else
            {
              //  MessageBox.Show("estas clickeando el header");
            }
        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {

           
        }

        private void dataGridView1_KeyDown(object sender, KeyEventArgs e)
        {
           
        }

        private void dataGridView1_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            float totaltemporal = 0.0f;
            float cantidad = 0;
            float total = 0.0f;
            float cantidad_articulos = 0;
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                totaltemporal =  (float)Convert.ToDouble(row.Cells[0].Value.ToString());
                cantidad = (float)Convert.ToDouble(row.Cells[2].Value.ToString());
                total += (totaltemporal * cantidad);
                row.Cells[3].Value = totaltemporal * cantidad;
                tot_articulos2.Text = (int.Parse(tot_articulos2.Text) + cantidad +"");
                cantidad_articulos += cantidad;
            }

            tot_articulos2.Text = cantidad_articulos + "";
            calculartotal();
            calcularCambio();
           
        }

        private void txt_costokgfinal_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void txt_costokgfinal_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btn_agregarkilo.Focus();

            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            listBox1.Visible = false;
            buscarPrecio();
            
        }

        private void comboBox1_TextChanged(object sender, EventArgs e)
        {
         
            // get the keyword to search
            string textToSearch = comboBox1.Text.ToLower();
            listBox1.Visible = false; // hide the listbox, see below for why doing that
            if (String.IsNullOrEmpty(textToSearch))
                return; // return with listbox hidden if the keyword is empty
                        //search
            string[] result = (from i in productname
                               where i.ToLower().Contains(textToSearch)
                               select i).ToArray();
            if (result.Length == 0)
                return; // return with listbox hidden if nothing found

            listBox1.Items.Clear(); // remember to Clear before Add
            listBox1.Items.AddRange(result);
            listBox1.Visible = true; // show the listbox again
            
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            comboBox1.SelectedItem = listBox1.SelectedItem;
            quitarColor();
            txt_cantidad.BackColor = Color.Orange;
            txt_cantidad.Focus();
            listBox1.Visible = false;
            textBox1.Text = "";
            buscarPrecio();
            
        }

        public void wait(int milliseconds)
        {
            var timer2 = new System.Windows.Forms.Timer();
            if (milliseconds == 0 || milliseconds < 0) return;

            // Console.WriteLine("start wait timer");
            timer2.Interval = milliseconds;
            timer2.Enabled = true;
            timer2.Start();

            timer2.Tick += (s, e) =>
            {
                timer2.Enabled = false;
                timer2.Stop();
                // Console.WriteLine("stop wait timer");
            };

            while (timer2.Enabled)
            {
                Application.DoEvents();
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            quitarColor();
            textBox1.BackColor = Color.Orange;

            lbl_precio.Visible = false;
           if (!String.IsNullOrWhiteSpace(textBox1.Text))
            {
                string codigo = textBox1.Text;
                
                for (int i = 0; i < productcode.Count; i++)
                {
                    if (codigo==productcode[i])
                    {
                        if (btn_auto.Text.Equals("AUTO"))
                        {
                            //no se si vaya a haber problemas
                            if (txt_cantidad.Text == "")
                            {
                                MessageBox.Show("La cantidad minima solo puede ser '1'");
                            }
                            else
                            {
                                wait(200);
                                buscarProductos();
                                    dataGridView1.AutoResizeColumns();
                         
                            }
                            break;
                        }
                        comboBox1.Text = productname[i];
                        lbl_precio.Text = "PRECIO UNITARIO: $" + productprice[i];
                        lbl_precio.Visible = true;
                        break;
                    }
                    else
                    {
                        comboBox1.Text = "";
                    }
                }
               
                
            }
               
            
        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                  
            {
                e.Handled = true;
                
            }
        }

        private void txt_costokgfinal_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) &&
                  (e.KeyChar != '.'))
            {
                e.Handled = true;
            }

            // only allow one decimal point
            if ((e.KeyChar == '.') && ((sender as TextBox).Text.IndexOf('.') > -1))
            {
                e.Handled = true;
            }
        }

        private void buscarPrecio()
        {
            if (!String.IsNullOrWhiteSpace(comboBox1.Text))
            {
                string name = comboBox1.Text;
                for (int i = 0; i < productname.Count; i++)
                {
                    if (name == (productname[i]))
                    {
                        lbl_precio.Text = "PRECIO UNITARIO: $" + productprice[i];
                        lbl_precio.Visible = true;
                        break;
                    }
                    
                }


            }
            else
            {
                lbl_precio.Visible = false;
            }
        }

        private void comboBox1_SelectionChangeCommitted(object sender, EventArgs e)
        {
            textBox1.Text = "";
            buscarPrecio();
        }

        private void btn_auto_Click(object sender, EventArgs e)
        {
            if (btn_auto.Text.Equals("AUTO"))
            {
                btn_auto.Text = "MANUAL";
                btn_auto.BackColor = Color.FromArgb(244, 115, 66);
            }
            else
            {
                btn_auto.Text = "AUTO";
                btn_auto.BackColor = Color.FromArgb(107, 170, 255);
            }
            quitarColor();
            textBox1.BackColor = Color.Orange;
            textBox1.Focus();
            textBox1.Clear();


        }

        private void borrar_ultimo()
        {
            if (dataGridView1.Rows.Count > 0)
            {
                dataGridView1.Rows.RemoveAt(dataGridView1.Rows.Count - 1);
                if (dataGridView1.Rows.Count > 0)
                {
                    calculartodo();
                }
                else
                {
                    nuevaVenta();
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            borrar_ultimo();
            
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            
             
            
        }

        private void Form1_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                borrar_ultimo();
            }

            if (e.KeyCode == Keys.Space)
            {
                if (btn_auto.Text.Equals("AUTO"))
                {
                    quitarColor();
                    txt_costokgfinal.BackColor = Color.Orange;
                    txt_costokgfinal.Focus();
                    txt_costokgfinal.SelectionStart = 0;
                    txt_costokgfinal.SelectionLength = txt_pago.Text.Length;
                    textbox_focused = 2;
                }
                
            }

            

            if (e.KeyCode == Keys.F1)
            {
               
                if (textbox_focused==1)
                {
                    quitarColor();
                    txt_pago.BackColor = Color.Orange;
                    txt_pago.Focus();
                    txt_pago.SelectionStart = 0;
                    txt_pago.SelectionLength = txt_pago.Text.Length;
                    textbox_focused = 2;
                }
                else
                {
                    textBox1.Clear();
                    comboBox1.SelectedIndex = -1;
                    quitarColor();
                    textBox1.BackColor = Color.Orange;
                    textBox1.Focus();
                    textBox1.SelectionStart = 0;
                    textBox1.SelectionLength = textBox1.Text.Length;
                    textbox_focused = 1;
                }
                
            }

            if (e.KeyCode == Keys.F2)
            {
                if (textbox_focused2 == 1)
                {
                    quitarColor();
                    txt_cantidad.BackColor = Color.Orange;//falta enviar al siguiente recuadro
                    txt_cantidad.Focus();
                    txt_cantidad.SelectionStart = 0;
                    txt_cantidad.SelectionLength = txt_cantidad.Text.Length;
                    textbox_focused2 = 2;
                }
                else if(textbox_focused2 == 2)
                {
                    txt_costokg.Clear();                   
                    quitarColor();
                    txt_costokg.BackColor = Color.Orange;
                    txt_costokg.Focus();
                    txt_costokg.SelectionStart = 0;
                    txt_costokg.SelectionLength = txt_costokg.Text.Length;
                    textbox_focused2 = 3;
                }
                else if (textbox_focused2 == 3)
                {
                    txt_kg.Clear();
                    quitarColor();
                    txt_kg.BackColor = Color.Orange;
                    txt_kg.Focus();
                    txt_kg.SelectionStart = 0;
                    txt_kg.SelectionLength = txt_kg.Text.Length;
                    textbox_focused2 = 4;
                }
                else if (textbox_focused2 == 4)
                {
                    txt_costokgfinal.Clear();
                    quitarColor();
                    txt_costokgfinal.BackColor = Color.Orange;
                    txt_costokgfinal.Focus();
                    txt_costokgfinal.SelectionStart = 0;
                    txt_costokgfinal.SelectionLength = txt_costokgfinal.Text.Length;
                    textbox_focused2 = 5;
                }
                else if (textbox_focused2 == 5)
                {
                    txt_pago.Clear();
                    quitarColor();
                    txt_pago.BackColor = Color.Orange;
                    txt_pago.Focus();
                    txt_pago.SelectionStart = 0;
                    txt_pago.SelectionLength = txt_pago.Text.Length;
                    textbox_focused2 = 6;
                }
                else if (textbox_focused2 == 6)
                {
                    textBox1.Clear();
                    comboBox1.SelectedIndex = -1;
                    quitarColor();
                    textBox1.BackColor = Color.Orange;
                    textBox1.Focus();
                    textBox1.SelectionStart = 0;
                    textBox1.SelectionLength = textBox1.Text.Length;
                    textbox_focused2 = 1;
                    textbox_focused = 1;
                }
            }

            if (e.KeyCode == Keys.F3)
            {
               

            }

            if (e.KeyCode == Keys.F4)
            {
            

            }

            if (e.KeyCode == Keys.F5)
            {
                nuevaVenta();
            }

            if (e.KeyCode == Keys.Tab)
            {
                quitarColor();
            }
        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            conteo++;
            cont_label.Text = conteo.ToString();
        }

        private void Form1_FormClosed(object sender, FormClosedEventArgs e)
        {
            timer1.Stop();
            timer2.Stop();
        }

        private void txt_cantidad_MouseHover(object sender, EventArgs e)
        {
            
        }

        private void txt_cantidad_MouseLeave(object sender, EventArgs e)
        {
            
        }

        private void txt_costokg_MouseHover(object sender, EventArgs e)
        {
            
        }

        private void txt_costokg_MouseLeave(object sender, EventArgs e)
        {
            
        }

        private void txt_kg_MouseHover(object sender, EventArgs e)
        {
            
        }

        private void txt_kg_MouseLeave(object sender, EventArgs e)
        {
            
        }

        private void txt_costokgfinal_MouseHover(object sender, EventArgs e)
        {
            
        }

        private void txt_costokgfinal_MouseLeave(object sender, EventArgs e)
        {
           
        }

        private void txt_pago_MouseHover(object sender, EventArgs e)
        {
            
        }

        private void txt_pago_MouseLeave(object sender, EventArgs e)
        {
            
        }

        private void txt_total_MouseHover(object sender, EventArgs e)
        {
            
        }

        private void txt_total_MouseLeave(object sender, EventArgs e)
        {
            
        }

        private void txt_cambio_MouseHover(object sender, EventArgs e)
        {
            
        }

        private void txt_cambio_MouseLeave(object sender, EventArgs e)
        {
           
        }

        private void btn_registrarventa_MouseHover(object sender, EventArgs e)
        {
            btn_registrarventa.BackColor = Color.Black;
            btn_registrarventa.ForeColor = Color.White;
        }

        private void btn_registrarventa_MouseLeave(object sender, EventArgs e)
        {
            btn_registrarventa.BackColor = Color.FromArgb(224, 236, 235);
            btn_registrarventa.ForeColor = Color.Black;
        }

        private void btn_registrarventa_MouseMove(object sender, MouseEventArgs e)
        {
            btn_registrarventa.BackColor = Color.Black;
            btn_registrarventa.ForeColor = Color.White;
        }


        private void Cantidad_KeyPress(object sender, KeyPressEventArgs e)
        {
            //allow number, backspace and dot
            if (!(char.IsDigit(e.KeyChar) || e.KeyChar == (char)Keys.Back || e.KeyChar == '.'))
            {
                e.Handled = true;

            }
            //allow only one dot
            if (e.KeyChar == '.' && (sender as TextBox).Text.Contains("."))
            {
                e.Handled = true;

            }
        }

        private void dataGridView1_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            
        }

        private void txt_total_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void txt_cambio_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void textBox1_MouseUp(object sender, MouseEventArgs e)
        {
            quitarColor();
            textBox1.BackColor = Color.Orange;
        }

        private void txt_cantidad_MouseUp(object sender, MouseEventArgs e)
        {
            quitarColor();
            txt_cantidad.BackColor = Color.Orange;
        }

        private void txt_costokg_MouseUp(object sender, MouseEventArgs e)
        {
            quitarColor();
            txt_costokg.BackColor = Color.Orange;
        }

        private void txt_kg_MouseUp(object sender, MouseEventArgs e)
        {
            quitarColor();
            txt_kg.BackColor = Color.Orange;
        }

        private void txt_costokgfinal_MouseUp(object sender, MouseEventArgs e)
        {
            quitarColor();
            txt_costokgfinal.BackColor = Color.Orange;
        }

        private void txt_pago_MouseUp(object sender, MouseEventArgs e)
        {
            quitarColor();
            txt_pago.BackColor = Color.Orange;
        }

        private void txt_total_MouseUp(object sender, MouseEventArgs e)
        {
            
        }

        private void txt_cambio_MouseUp(object sender, MouseEventArgs e)
        {
            quitarColor();
            txt_cambio.BackColor = Color.Orange;
        }

        private void btn_agregarkilo_MouseHover(object sender, EventArgs e)
        {
            btn_agregarkilo.BackColor = Color.Black;
            btn_agregarkilo.ForeColor = Color.White;

        }

        private void btn_agregarkilo_MouseLeave(object sender, EventArgs e)
        {
            btn_agregarkilo.BackColor = Color.FromArgb(224, 236, 235);
            btn_agregarkilo.ForeColor = Color.Black;
        }

        private void btn_agregarkilo_MouseMove(object sender, MouseEventArgs e)
        {
            btn_agregarkilo.BackColor = Color.Black;
            btn_agregarkilo.ForeColor = Color.White;
        }

        private void btn_registrarventa_Enter(object sender, EventArgs e)
        {
            btn_registrarventa.BackColor = Color.Black;
            btn_registrarventa.ForeColor = Color.White;
        }

        private void btn_registrarventa_Leave(object sender, EventArgs e)
        {
            btn_registrarventa.BackColor = Color.FromArgb(224, 236, 235);
            btn_registrarventa.ForeColor = Color.Black;
        }

        private void btn_agregar_Enter(object sender, EventArgs e)
        {
            btn_agregar.BackColor = Color.Black;
            btn_agregar.ForeColor = Color.White;
        }

        private void btn_agregar_Leave(object sender, EventArgs e)
        {
            btn_agregar.BackColor = Color.FromArgb(224, 236, 235);
            btn_agregar.ForeColor = Color.Black;
        }

        private void btn_agregarkilo_Enter(object sender, EventArgs e)
        {
            btn_agregarkilo.BackColor = Color.Black;
            btn_agregarkilo.ForeColor = Color.White;
        }

        private void btn_agregarkilo_Leave(object sender, EventArgs e)
        {
            btn_agregarkilo.BackColor = Color.FromArgb(224, 236, 235);
            btn_agregarkilo.ForeColor = Color.Black;
        }

        private void dataGridView1_CellMouseMove(object sender, DataGridViewCellMouseEventArgs e)
        {
            
        }

       
    }
}
