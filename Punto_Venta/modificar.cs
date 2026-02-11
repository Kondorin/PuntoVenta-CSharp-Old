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
    public partial class modificar : Form
    {
        List<string> productname = new List<string>();
        List<string> productcode = new List<string>();
        public modificar()
        {
            InitializeComponent();
            fillcombobox();
        }

        private void btn_regresar_Click(object sender, EventArgs e)
        {
            inicio menu = new inicio();
            menu.Show();
            this.Hide();
        }

        public void fillcombobox()
        {
            MySqlConnection conexionBD = conexion.conexio();

            string sql = "select * from productos";
            MySqlCommand cmd = new MySqlCommand(sql, conexionBD);
            MySqlDataReader myreader;
            try
            {
                conexionBD.Open();
                myreader = cmd.ExecuteReader();


                while (myreader.Read())
                {
                    string sname = myreader.GetString(2);
                    productname.Add(sname);
                    productcode.Add(myreader.GetString(1));
                    comboBox1.Items.Add(sname);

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

        private void modificar_Load(object sender, EventArgs e)
        {
            btn_guardar.Height = this.Height * 2 / 21;
            btn_guardar.Width = this.Width * 1 / 6;
            lbl_codigo.Width = (this.Width) * 1 / 17;
            lbl_codigo.Height = (this.Height) * 1 / 20;
            lbl_codigo.Location = new Point((this.Width - this.Width * 9 / 17)+30,  25);
            btn_buscarproducto.Height = this.Height * 2 / 21;
            btn_buscarproducto.Width = this.Width * 1 / 6;
            btn_buscarproducto.Location = new Point(this.Width / 2 + (btn_buscarproducto.Width * 3/2), this.Height / 2 - btn_buscarproducto.Height);

            textBox1.Height = textBox1.Height * 3;
            textBox1.Width = this.Width * 3 / 12;
            textBox1.Location = new Point((this.Width - this.Width * 4 / 9)+60, 30);
            listBox1.Location = new Point((this.Width - this.Width * 9 / 10) + 30, comboBox1.Height + comboBox1.Height * 5 / 3);
            listBox1.Height = this.Height / 2;
            listBox1.Width = this.Width * 5 / 14;
            listBox1.Visible = false;
            listBox1.HorizontalScrollbar = true;
            comboBox1.Location = new Point((this.Width - this.Width * 9 / 10) + 30, 30);
            comboBox1.Height = textBox1.Height * 3;
            comboBox1.Width = this.Width * 5 / 14;

            txt_codigo.Height = this.Height * 3 / 21;
            txt_codigo.Width = this.Width * 2 / 4;
            txt_producto.Height = this.Height * 3 / 21;
            txt_producto.Width = this.Width * 2 / 4;
            txt_precio.Height = this.Height * 3 / 21;
            txt_precio.Width = this.Width * 2 / 4;
            label_codigo.Height = this.Height * 3 / 21;
            label_codigo.Width = this.Width * 1 / 4;
            label_producto.Height = this.Height * 3 / 21;
            label_producto.Width = this.Width * 1 / 4;
            label_precio.Height = this.Height * 3 / 21;
            label_precio.Width = this.Width * 1 / 4;

            btn_regresar.Height = this.Height * 2 / 21;
            btn_regresar.Width = this.Width * 1 / 10;

            label_codigo.Location = new Point((this.Width / 4) - txt_codigo.Width/ 2, this.Height * 5 / 21);
            txt_codigo.Location = new Point((this.Width / 3) - txt_codigo.Width / 3, this.Height * 4 / 21);

            label_producto.Location = new Point((this.Width / 4) - txt_producto.Width/ 2, this.Height * 9 / 21);
            txt_producto.Location = new Point((this.Width / 3) - txt_producto.Width / 3, this.Height * 8 / 21);

            label_precio.Location = new Point((this.Width / 4) - txt_precio.Width / 2, this.Height * 13 / 21);
            txt_precio.Location = new Point((this.Width / 3) - txt_precio.Width / 3, this.Height * 12 / 21);

            btn_regresar.Location = new Point(this.Width - btn_regresar.Width * 3 / 2, this.Height - btn_regresar.Height * 2);

            btn_guardar.Location = new Point(this.Width / 2 + (btn_guardar.Width * 3/2), this.Height / 2 + btn_guardar.Height);
            textBox1.Focus();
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
            listBox1.Visible = false;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {


            if (!String.IsNullOrWhiteSpace(textBox1.Text))
            {
                string codigo = textBox1.Text;
                for (int i = 0; i < productcode.Count; i++)
                {
                    if (codigo == (productcode[i]))
                    {
                        comboBox1.Text = productname[i];
                        listBox1.Visible = false;
                        break;
                    }
                    else
                    {
                        comboBox1.Text = "";
                    }
                }


            }
        }

        private void limpiarCampos()
        {
            txt_codigo.Clear();
            txt_producto.Clear();
            txt_precio.Clear();
            comboBox1.Text = "";
            textBox1.Clear();
        }

        private void btn_guardar_Click(object sender, EventArgs e)
        {
            if (!String.IsNullOrWhiteSpace(txt_codigo.Text) && (!String.IsNullOrWhiteSpace(txt_producto.Text))
                && (!String.IsNullOrWhiteSpace(txt_precio.Text)))
            {
                string codigo = txt_codigo.Text;
                string producto = txt_producto.Text.ToUpper();
                string size = "";
                float precio = (float)Convert.ToDouble(txt_precio.Text);

                MySqlConnection conexionBD = conexion.conexio();
                conexionBD.Open();
                string sql = "UPDATE productos SET producto='" + producto + "', size='" + size + "', precio='" + precio + "'" +
                    " WHERE codigo='" + codigo + "'";


                try
                {
                    MySqlCommand cmd = new MySqlCommand(sql, conexionBD);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Producto actualizado exitosamente");
                    limpiarCampos();


                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al actualizar producto " + ex.Message);
                }
                finally
                {
                    conexionBD.Close();
                }
            }
            else
            {
                MessageBox.Show("No puedes enviar campos vacios");
            }

            textBox1.Focus();
        }

        private void btn_buscarproducto_Click(object sender, EventArgs e)
        {
            String codigo = textBox1.Text;
            String nombreproducto = comboBox1.Text;
            MySqlDataReader reader = null;
            string sql = "";
            bool buscarproducto = false;

            MySqlConnection conexionBD = conexion.conexio();
            conexionBD.Open();

           
            if (codigo != "")
            {
                sql = "SELECT id, codigo, producto, size, precio FROM productos WHERE codigo LIKE'" + codigo + "' LIMIT 1";

                buscarproducto = true;
            }
            else if (nombreproducto != "")
            {
                sql = "SELECT id, codigo, producto, size, precio FROM productos WHERE producto LIKE'" + nombreproducto + "' LIMIT 1";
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
                            string producto = (reader.GetString(2));
                            byte[] bytesUtf8 = Encoding.UTF8.GetBytes(producto);
                            producto = Encoding.UTF8.GetString(bytesUtf8);
                            txt_codigo.Text = reader.GetString(1);
                            txt_producto.Text = producto;
                            txt_precio.Text = reader.GetString(4);

                        }
                        txt_precio.Focus();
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
               
            }
            else
            {
                MessageBox.Show("Ingrese codigo o nombre de producto");
                textBox1.Focus();
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            listBox1.Visible = false;
        }

        private void txt_precio_KeyPress(object sender, KeyPressEventArgs e)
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

        private void txt_producto_TextChanged(object sender, EventArgs e)
        {
            txt_producto.Text = txt_producto.Text.Replace(Environment.NewLine, "");

        }

        private void txt_precio_TextChanged(object sender, EventArgs e)
        {
            txt_precio.Text = txt_precio.Text.Replace(Environment.NewLine, "");

        }

        private void txt_producto_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txt_precio.Focus();
            }
        }

        private void txt_precio_KeyUp(object sender, KeyEventArgs e)
        {
            
        }

        private void txt_precio_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btn_guardar.Focus();
            }
        }

        private void txt_producto_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txt_precio.Focus();
            }
        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))

            {
                e.Handled = true;

            }
        }

        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                    btn_buscarproducto.Focus();
                   
            }
        }
    }
}
