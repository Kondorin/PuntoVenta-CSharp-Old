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
    public partial class agregar : Form
    {
        public agregar()
        {
            InitializeComponent();
        }

        private void agregar_Load(object sender, EventArgs e)
        {
            btn_guardar.Height = this.Height * 2 / 21;
            btn_guardar.Width = this.Width * 1 / 6;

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

            btn_atras.Height = this.Height * 2 / 21;
            btn_atras.Width = this.Width * 2 / 10;

            label_codigo.Location = new Point((this.Width / 4) - txt_codigo.Width/2, this.Height * 2 / 21);
            txt_codigo.Location = new Point((this.Width / 3) - txt_codigo.Width / 3, this.Height * 1 / 21);

            label_producto.Location = new Point((this.Width / 4) - txt_producto.Width/ 2, this.Height * 6 / 21);
            txt_producto.Location = new Point((this.Width / 3) - txt_producto.Width / 3, this.Height * 5 / 21);

            label_precio.Location = new Point((this.Width / 4) - txt_precio.Width/ 2, this.Height * 10 / 21);
            txt_precio.Location = new Point((this.Width / 3) - txt_precio.Width / 3, this.Height * 9 / 21);

            btn_atras.Location = new Point(this.Width - btn_atras.Width * 3/2, this.Height - btn_atras.Height * 2);

            btn_guardar.Location = new Point(this.Width/ 2 + (btn_guardar.Width * 3/2), this.Height / 2 - btn_guardar.Height);
        }

        private void btn_atras_Click(object sender, EventArgs e)
        {
            inicio menu = new inicio();
            menu.Show();
            this.Hide();

        }

        private void limpiarCampos()
        {

            txt_codigo.Clear();
                txt_producto.Clear();   
                txt_precio.Clear();
            
        }

        private void btn_guardar_Click(object sender, EventArgs e)
        {
            if (!String.IsNullOrWhiteSpace(txt_codigo.Text) &&(!String.IsNullOrWhiteSpace(txt_producto.Text))
                 && (!String.IsNullOrWhiteSpace(txt_precio.Text)))
            {
                String codigo = txt_codigo.Text;
                String producto = txt_producto.Text.ToUpper();
                String size = "";
                float precio = (float)Convert.ToDouble(txt_precio.Text);

                string sql = "INSERT INTO productos(codigo, producto, size, precio) VALUES(" + codigo +
                    ",'" + producto + "','" + size + "','" + precio + "')";

                MySqlConnection conexionBD = conexion.conexio();
                conexionBD.Open();

                try
                {
                    MySqlCommand comando = new MySqlCommand(sql, conexionBD);
                    comando.ExecuteNonQuery();
                    MessageBox.Show("Registro guardado");
                    limpiarCampos();
                    txt_codigo.Focus();
                }
                catch (MySqlException ex)
                {
                    MessageBox.Show("Error al guardar: " + ex.Message);
                    txt_codigo.Focus();
                    txt_codigo.SelectionStart = 0;
                    txt_codigo.SelectionLength = txt_codigo.Text.Length;
                }
                finally
                {
                    conexionBD.Close();
                }
            }
            else
            {
                MessageBox.Show("Falta completar campos");
                txt_codigo.Focus();
            }
            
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

        private void txt_codigo_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }

            
        }

        private void txt_codigo_KeyUp(object sender, KeyEventArgs e)
        {
            
        }

        private void txt_producto_KeyUp(object sender, KeyEventArgs e)
        {
            
        }

        private void txt_precio_KeyUp(object sender, KeyEventArgs e)
        {
            
        }

        private void txt_codigo_TextChanged(object sender, EventArgs e)
        {
            txt_codigo.Text = txt_codigo.Text.Replace(Environment.NewLine, "");

        }

        private void txt_producto_TextChanged(object sender, EventArgs e)
        {
            txt_producto.Text = txt_producto.Text.Replace(Environment.NewLine, "");

        }

        private void txt_precio_TextChanged(object sender, EventArgs e)
        {
            txt_precio.Text = txt_precio.Text.Replace(Environment.NewLine, "");

        }

        private void txt_codigo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txt_producto.Focus();

            }
        }

        private void txt_producto_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txt_precio.Focus();
            }
        }

        private void txt_precio_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btn_guardar.Focus();
            }
        }
    }
}
