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
    public partial class inicio : Form
    {
        public inicio()
        {
            InitializeComponent();
        }

        private void btn_puntoventa_Click(object sender, EventArgs e)
        {
            Form1 puntoDeVenta = new Form1();
            puntoDeVenta.Show();
            this.Hide();
        }

        private void inicio_Load(object sender, EventArgs e)
        {
            btn_puntoventa.Height = this.Height * 3 / 23;
            btn_puntoventa.Width = this.Width * 1 / 4;
            btn_agregar.Height = this.Height * 3 / 23;
            btn_agregar.Width = this.Width * 1 / 4;
            btn_modificar.Height = this.Height * 3 / 23;
            btn_modificar.Width = this.Width * 1 / 4;
            btn_ventas.Height = this.Height * 3 / 23;
            btn_ventas.Width = this.Width * 1 / 4;
            btn_cerrar.Height = this.Height * 2 / 21;
            btn_cerrar.Width = this.Width * 1 / 10;
            btn_puntoventa.Location = new Point((this.Width / 2) - btn_puntoventa.Width / 2, this.Height * 2/23 );
            
            btn_agregar.Location = new Point((this.Width/2) - btn_agregar.Width/2, this.Height * 7/23);
           
           
            btn_modificar.Location = new Point((this.Width / 2) - btn_modificar.Width / 2, this.Height * 12 / 23);

            btn_ventas.Location = new Point((this.Width / 2) - btn_ventas.Width / 2, this.Height * 17 / 23);

            btn_cerrar.Location = new Point(this.Width - btn_cerrar.Width * 3/2, this.Height - btn_cerrar.Height * 2);

        }

        private void btn_cerrar_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btn_agregar_Click(object sender, EventArgs e)
        {
            agregar add = new agregar();
            add.Show();
            this.Hide();
            
        }

        private void btn_modificar_Click(object sender, EventArgs e)
        {
            modificar edit = new modificar();
            edit.Show();
            this.Hide();
        }

        private void btn_ventas_Click(object sender, EventArgs e)
        {
            ventas verventas = new ventas();
            verventas.Show();
            this.Hide();
        }

        private void btn_puntoventa_MouseMove(object sender, MouseEventArgs e)
        {
            btn_puntoventa.BackColor = Color.Yellow;
            btn_agregar.BackColor = Color.FloralWhite;
            btn_modificar.BackColor = Color.FloralWhite;
          
            btn_ventas.BackColor = Color.FloralWhite;
        }

        private void btn_puntoventa_MouseLeave(object sender, EventArgs e)
        {
            btn_puntoventa.BackColor = Color.FloralWhite;
        }

        private void btn_puntoventa_Leave(object sender, EventArgs e)
        {
            btn_puntoventa.BackColor = Color.FloralWhite;
        }

        private void btn_puntoventa_Enter(object sender, EventArgs e)
        {
            btn_puntoventa.BackColor = Color.Yellow;
            btn_agregar.BackColor = Color.FloralWhite;
            btn_modificar.BackColor = Color.FloralWhite;
           
            btn_ventas.BackColor = Color.FloralWhite;
        }

        private void btn_agregar_MouseLeave(object sender, EventArgs e)
        {
            btn_agregar.BackColor = Color.FloralWhite;
        }

        private void btn_agregar_MouseMove(object sender, MouseEventArgs e)
        {
            btn_agregar.BackColor = Color.Yellow;
            
            btn_modificar.BackColor = Color.FloralWhite;
            btn_puntoventa.BackColor = Color.FloralWhite;
            btn_ventas.BackColor = Color.FloralWhite;
        }

        private void btn_agregar_Enter(object sender, EventArgs e)
        {
            btn_agregar.BackColor = Color.Yellow;
            
            btn_modificar.BackColor = Color.FloralWhite;
            btn_puntoventa.BackColor = Color.FloralWhite;
            btn_ventas.BackColor = Color.FloralWhite;
        }

        private void btn_agregar_Leave(object sender, EventArgs e)
        {
            btn_agregar.BackColor = Color.FloralWhite;
        }

        private void btn_modificar_MouseLeave(object sender, EventArgs e)
        {
            btn_modificar.BackColor = Color.FloralWhite;
        }

        private void btn_modificar_MouseMove(object sender, MouseEventArgs e)
        {
            btn_modificar.BackColor = Color.Yellow;
            btn_agregar.BackColor = Color.FloralWhite;
            
            btn_puntoventa.BackColor = Color.FloralWhite;
            btn_ventas.BackColor = Color.FloralWhite;
        }

        private void btn_modificar_Enter(object sender, EventArgs e)
        {
            btn_modificar.BackColor = Color.Yellow;
            btn_agregar.BackColor = Color.FloralWhite;
            
            btn_puntoventa.BackColor = Color.FloralWhite;
            btn_ventas.BackColor = Color.FloralWhite;
        }

        private void btn_modificar_Leave(object sender, EventArgs e)
        {
            btn_modificar.BackColor = Color.FloralWhite;
        }

        private void btn_ventas_MouseMove(object sender, MouseEventArgs e)
        {
            btn_ventas.BackColor = Color.Yellow;
            btn_agregar.BackColor = Color.FloralWhite;
            btn_modificar.BackColor = Color.FloralWhite;
            btn_puntoventa.BackColor = Color.FloralWhite;
            
        }

        private void btn_ventas_MouseLeave(object sender, EventArgs e)
        {
            btn_ventas.BackColor = Color.FloralWhite;
        }

        private void btn_ventas_Enter(object sender, EventArgs e)
        {
            btn_ventas.BackColor = Color.Yellow;
            btn_agregar.BackColor = Color.FloralWhite;
            btn_modificar.BackColor = Color.FloralWhite;
            btn_puntoventa.BackColor = Color.FloralWhite;
            
        }

        private void btn_ventas_Leave(object sender, EventArgs e)
        {
            btn_ventas.BackColor = Color.FloralWhite;
        }
    }
}
