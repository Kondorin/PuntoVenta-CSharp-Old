namespace Punto_Venta
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            this.label2 = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.Precio = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Nombre = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Cantidad = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Total = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.lbl_total = new System.Windows.Forms.Label();
            this.btn_cerrar = new System.Windows.Forms.Button();
            this.lbl_cantidad = new System.Windows.Forms.Label();
            this.lbl_producto = new System.Windows.Forms.Label();
            this.lbl_codigo = new System.Windows.Forms.Label();
            this.txt_cantidad = new System.Windows.Forms.TextBox();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.btn_agregar = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.lbl_preciofinalkg = new System.Windows.Forms.Label();
            this.txt_costokgfinal = new System.Windows.Forms.TextBox();
            this.btn_agregarkilo = new System.Windows.Forms.Button();
            this.txt_kg = new System.Windows.Forms.TextBox();
            this.txt_costokg = new System.Windows.Forms.TextBox();
            this.lbl_kilos = new System.Windows.Forms.Label();
            this.lbl_precioporkilo = new System.Windows.Forms.Label();
            this.lbl_pago = new System.Windows.Forms.Label();
            this.lbl_cambio = new System.Windows.Forms.Label();
            this.txt_pago = new System.Windows.Forms.TextBox();
            this.lbl_cambio2 = new System.Windows.Forms.Label();
            this.txt_total = new System.Windows.Forms.TextBox();
            this.txt_cambio = new System.Windows.Forms.TextBox();
            this.btn_registrarventa = new System.Windows.Forms.Button();
            this.listBox1 = new System.Windows.Forms.ListBox();
            this.lbl_precio = new System.Windows.Forms.Label();
            this.tot_articulos = new System.Windows.Forms.Label();
            this.tot_articulos2 = new System.Windows.Forms.Label();
            this.btn_auto = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.cont_label = new System.Windows.Forms.Label();
            this.timer2 = new System.Windows.Forms.Timer(this.components);
            this.lbl_comandos = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Location = new System.Drawing.Point(62, 9);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(85, 29);
            this.label2.TabIndex = 1;
            this.label2.Text = "label2";
            this.label2.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowDrop = true;
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Verdana", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dataGridView1.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dataGridView1.BackgroundColor = System.Drawing.Color.AliceBlue;
            this.dataGridView1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.dataGridView1.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Sunken;
            this.dataGridView1.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.SandyBrown;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.DodgerBlue;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Precio,
            this.Nombre,
            this.Cantidad,
            this.Total});
            this.dataGridView1.Cursor = System.Windows.Forms.Cursors.Hand;
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle7.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle7.Font = new System.Drawing.Font("Verdana", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle7.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle7.SelectionBackColor = System.Drawing.Color.Yellow;
            dataGridViewCellStyle7.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridView1.DefaultCellStyle = dataGridViewCellStyle7;
            this.dataGridView1.EnableHeadersVisualStyles = false;
            this.dataGridView1.Location = new System.Drawing.Point(12, 162);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = System.Drawing.Color.Snow;
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle8.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView1.RowHeadersDefaultCellStyle = dataGridViewCellStyle8;
            dataGridViewCellStyle9.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle9.Font = new System.Drawing.Font("Verdana", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle9.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle9.SelectionBackColor = System.Drawing.Color.DodgerBlue;
            dataGridViewCellStyle9.SelectionForeColor = System.Drawing.Color.Black;
            this.dataGridView1.RowsDefaultCellStyle = dataGridViewCellStyle9;
            this.dataGridView1.RowTemplate.DefaultCellStyle.BackColor = System.Drawing.Color.Snow;
            this.dataGridView1.RowTemplate.DefaultCellStyle.Font = new System.Drawing.Font("Verdana", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dataGridView1.RowTemplate.DefaultCellStyle.Padding = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.dataGridView1.RowTemplate.DividerHeight = 2;
            this.dataGridView1.Size = new System.Drawing.Size(577, 273);
            this.dataGridView1.TabIndex = 2;
            this.dataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick_1);
            this.dataGridView1.CellMouseMove += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dataGridView1_CellMouseMove);
            this.dataGridView1.CellValidating += new System.Windows.Forms.DataGridViewCellValidatingEventHandler(this.dataGridView1_CellValidating);
            this.dataGridView1.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellValueChanged);
            this.dataGridView1.SelectionChanged += new System.EventHandler(this.dataGridView1_SelectionChanged);
            this.dataGridView1.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dataGridView1_KeyDown);
            // 
            // Precio
            // 
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Precio.DefaultCellStyle = dataGridViewCellStyle3;
            this.Precio.HeaderText = "Precio";
            this.Precio.Name = "Precio";
            this.Precio.ReadOnly = true;
            this.Precio.ToolTipText = "aa";
            // 
            // Nombre
            // 
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Nombre.DefaultCellStyle = dataGridViewCellStyle4;
            this.Nombre.HeaderText = "Nombre";
            this.Nombre.Name = "Nombre";
            this.Nombre.ReadOnly = true;
            // 
            // Cantidad
            // 
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Cantidad.DefaultCellStyle = dataGridViewCellStyle5;
            this.Cantidad.DividerWidth = 1;
            this.Cantidad.HeaderText = "Cantidad";
            this.Cantidad.Name = "Cantidad";
            this.Cantidad.ReadOnly = true;
            // 
            // Total
            // 
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Total.DefaultCellStyle = dataGridViewCellStyle6;
            this.Total.HeaderText = "Total";
            this.Total.Name = "Total";
            this.Total.ReadOnly = true;
            // 
            // textBox1
            // 
            this.textBox1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.textBox1.Cursor = System.Windows.Forms.Cursors.NoMove2D;
            this.textBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 18.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox1.Location = new System.Drawing.Point(426, 68);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(100, 36);
            this.textBox1.TabIndex = 3;
            this.textBox1.Tag = "";
            this.textBox1.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            this.textBox1.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textBox1_KeyDown);
            this.textBox1.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBox1_KeyPress);
            this.textBox1.MouseUp += new System.Windows.Forms.MouseEventHandler(this.textBox1_MouseUp);
            // 
            // lbl_total
            // 
            this.lbl_total.AutoSize = true;
            this.lbl_total.Font = new System.Drawing.Font("Tahoma", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_total.Location = new System.Drawing.Point(595, 396);
            this.lbl_total.Name = "lbl_total";
            this.lbl_total.Size = new System.Drawing.Size(111, 39);
            this.lbl_total.TabIndex = 4;
            this.lbl_total.Text = "Total:";
            this.lbl_total.Click += new System.EventHandler(this.label3_Click);
            // 
            // btn_cerrar
            // 
            this.btn_cerrar.BackColor = System.Drawing.Color.Red;
            this.btn_cerrar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_cerrar.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_cerrar.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btn_cerrar.Location = new System.Drawing.Point(999, 3);
            this.btn_cerrar.Name = "btn_cerrar";
            this.btn_cerrar.Size = new System.Drawing.Size(59, 37);
            this.btn_cerrar.TabIndex = 6;
            this.btn_cerrar.Text = "X";
            this.btn_cerrar.UseVisualStyleBackColor = false;
            this.btn_cerrar.Click += new System.EventHandler(this.btn_cerrar_Click);
            // 
            // lbl_cantidad
            // 
            this.lbl_cantidad.AutoSize = true;
            this.lbl_cantidad.BackColor = System.Drawing.Color.Transparent;
            this.lbl_cantidad.Font = new System.Drawing.Font("Tahoma", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_cantidad.Location = new System.Drawing.Point(505, 60);
            this.lbl_cantidad.Name = "lbl_cantidad";
            this.lbl_cantidad.Size = new System.Drawing.Size(135, 33);
            this.lbl_cantidad.TabIndex = 8;
            this.lbl_cantidad.Text = "Cantidad";
            // 
            // lbl_producto
            // 
            this.lbl_producto.AutoSize = true;
            this.lbl_producto.Font = new System.Drawing.Font("Tahoma", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_producto.Location = new System.Drawing.Point(12, 63);
            this.lbl_producto.Name = "lbl_producto";
            this.lbl_producto.Size = new System.Drawing.Size(138, 33);
            this.lbl_producto.TabIndex = 9;
            this.lbl_producto.Text = "Producto";
            // 
            // lbl_codigo
            // 
            this.lbl_codigo.AutoSize = true;
            this.lbl_codigo.Font = new System.Drawing.Font("Tahoma", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_codigo.Location = new System.Drawing.Point(302, 61);
            this.lbl_codigo.Name = "lbl_codigo";
            this.lbl_codigo.Size = new System.Drawing.Size(109, 33);
            this.lbl_codigo.TabIndex = 10;
            this.lbl_codigo.Text = "Codigo";
            // 
            // txt_cantidad
            // 
            this.txt_cantidad.BackColor = System.Drawing.Color.White;
            this.txt_cantidad.Cursor = System.Windows.Forms.Cursors.NoMove2D;
            this.txt_cantidad.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_cantidad.Location = new System.Drawing.Point(657, 60);
            this.txt_cantidad.Name = "txt_cantidad";
            this.txt_cantidad.Size = new System.Drawing.Size(100, 44);
            this.txt_cantidad.TabIndex = 11;
            this.txt_cantidad.Text = "1";
            this.txt_cantidad.TextChanged += new System.EventHandler(this.txt_cantidad_TextChanged);
            this.txt_cantidad.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txt_cantidad_KeyDown);
            this.txt_cantidad.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txt_cantidad_KeyPress);
            this.txt_cantidad.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txt_cantidad_KeyUp);
            this.txt_cantidad.MouseLeave += new System.EventHandler(this.txt_cantidad_MouseLeave);
            this.txt_cantidad.MouseHover += new System.EventHandler(this.txt_cantidad_MouseHover);
            this.txt_cantidad.MouseUp += new System.Windows.Forms.MouseEventHandler(this.txt_cantidad_MouseUp);
            // 
            // comboBox1
            // 
            this.comboBox1.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.comboBox1.BackColor = System.Drawing.Color.SeaShell;
            this.comboBox1.Cursor = System.Windows.Forms.Cursors.NoMove2D;
            this.comboBox1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.comboBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new System.Drawing.Point(181, 69);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(121, 33);
            this.comboBox1.TabIndex = 12;
            this.comboBox1.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            this.comboBox1.SelectionChangeCommitted += new System.EventHandler(this.comboBox1_SelectionChangeCommitted);
            this.comboBox1.TextChanged += new System.EventHandler(this.comboBox1_TextChanged);
            this.comboBox1.KeyDown += new System.Windows.Forms.KeyEventHandler(this.comboBox1_KeyDown);
            // 
            // btn_agregar
            // 
            this.btn_agregar.BackColor = System.Drawing.Color.Gold;
            this.btn_agregar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_agregar.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_agregar.Location = new System.Drawing.Point(592, 113);
            this.btn_agregar.Name = "btn_agregar";
            this.btn_agregar.Size = new System.Drawing.Size(165, 43);
            this.btn_agregar.TabIndex = 13;
            this.btn_agregar.Text = "AGREGAR";
            this.btn_agregar.UseVisualStyleBackColor = false;
            this.btn_agregar.Click += new System.EventHandler(this.btn_agregar_Click);
            this.btn_agregar.Enter += new System.EventHandler(this.btn_agregar_Enter);
            this.btn_agregar.KeyDown += new System.Windows.Forms.KeyEventHandler(this.btn_agregar_KeyDown);
            this.btn_agregar.KeyUp += new System.Windows.Forms.KeyEventHandler(this.btn_agregar_KeyUp);
            this.btn_agregar.Leave += new System.EventHandler(this.btn_agregar_Leave);
            this.btn_agregar.MouseLeave += new System.EventHandler(this.btn_agregar_MouseLeave);
            this.btn_agregar.MouseHover += new System.EventHandler(this.btn_agregar_MouseHover);
            this.btn_agregar.MouseMove += new System.Windows.Forms.MouseEventHandler(this.btn_agregar_MouseMove);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.lbl_preciofinalkg);
            this.groupBox1.Controls.Add(this.txt_costokgfinal);
            this.groupBox1.Controls.Add(this.btn_agregarkilo);
            this.groupBox1.Controls.Add(this.txt_kg);
            this.groupBox1.Controls.Add(this.txt_costokg);
            this.groupBox1.Controls.Add(this.lbl_kilos);
            this.groupBox1.Controls.Add(this.lbl_precioporkilo);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(603, 171);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(276, 188);
            this.groupBox1.TabIndex = 15;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "CALCULAR POR KILOGRAMO";
            // 
            // lbl_preciofinalkg
            // 
            this.lbl_preciofinalkg.AutoSize = true;
            this.lbl_preciofinalkg.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_preciofinalkg.Location = new System.Drawing.Point(108, 94);
            this.lbl_preciofinalkg.Name = "lbl_preciofinalkg";
            this.lbl_preciofinalkg.Size = new System.Drawing.Size(27, 29);
            this.lbl_preciofinalkg.TabIndex = 18;
            this.lbl_preciofinalkg.Text = "$";
            // 
            // txt_costokgfinal
            // 
            this.txt_costokgfinal.Cursor = System.Windows.Forms.Cursors.NoMove2D;
            this.txt_costokgfinal.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_costokgfinal.Location = new System.Drawing.Point(141, 94);
            this.txt_costokgfinal.Name = "txt_costokgfinal";
            this.txt_costokgfinal.Size = new System.Drawing.Size(100, 31);
            this.txt_costokgfinal.TabIndex = 17;
            this.txt_costokgfinal.TextChanged += new System.EventHandler(this.txt_costokgfinal_TextChanged);
            this.txt_costokgfinal.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txt_costokgfinal_KeyDown);
            this.txt_costokgfinal.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txt_costokgfinal_KeyPress);
            this.txt_costokgfinal.MouseLeave += new System.EventHandler(this.txt_costokgfinal_MouseLeave);
            this.txt_costokgfinal.MouseHover += new System.EventHandler(this.txt_costokgfinal_MouseHover);
            this.txt_costokgfinal.MouseUp += new System.Windows.Forms.MouseEventHandler(this.txt_costokgfinal_MouseUp);
            // 
            // btn_agregarkilo
            // 
            this.btn_agregarkilo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btn_agregarkilo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_agregarkilo.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_agregarkilo.Location = new System.Drawing.Point(9, 135);
            this.btn_agregarkilo.Name = "btn_agregarkilo";
            this.btn_agregarkilo.Size = new System.Drawing.Size(232, 34);
            this.btn_agregarkilo.TabIndex = 16;
            this.btn_agregarkilo.Text = "AÑADIR";
            this.btn_agregarkilo.UseVisualStyleBackColor = false;
            this.btn_agregarkilo.Click += new System.EventHandler(this.btn_agregarkilo_Click);
            this.btn_agregarkilo.Enter += new System.EventHandler(this.btn_agregarkilo_Enter);
            this.btn_agregarkilo.KeyDown += new System.Windows.Forms.KeyEventHandler(this.btn_agregarkilo_KeyDown);
            this.btn_agregarkilo.Leave += new System.EventHandler(this.btn_agregarkilo_Leave);
            this.btn_agregarkilo.MouseLeave += new System.EventHandler(this.btn_agregarkilo_MouseLeave);
            this.btn_agregarkilo.MouseHover += new System.EventHandler(this.btn_agregarkilo_MouseHover);
            this.btn_agregarkilo.MouseMove += new System.Windows.Forms.MouseEventHandler(this.btn_agregarkilo_MouseMove);
            // 
            // txt_kg
            // 
            this.txt_kg.Cursor = System.Windows.Forms.Cursors.NoMove2D;
            this.txt_kg.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_kg.Location = new System.Drawing.Point(141, 54);
            this.txt_kg.Name = "txt_kg";
            this.txt_kg.Size = new System.Drawing.Size(100, 31);
            this.txt_kg.TabIndex = 3;
            this.txt_kg.TextChanged += new System.EventHandler(this.txt_kg_TextChanged);
            this.txt_kg.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txt_kg_KeyDown);
            this.txt_kg.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txt_kg_KeyPress);
            this.txt_kg.MouseLeave += new System.EventHandler(this.txt_kg_MouseLeave);
            this.txt_kg.MouseHover += new System.EventHandler(this.txt_kg_MouseHover);
            this.txt_kg.MouseUp += new System.Windows.Forms.MouseEventHandler(this.txt_kg_MouseUp);
            // 
            // txt_costokg
            // 
            this.txt_costokg.Cursor = System.Windows.Forms.Cursors.NoMove2D;
            this.txt_costokg.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_costokg.Location = new System.Drawing.Point(141, 16);
            this.txt_costokg.Name = "txt_costokg";
            this.txt_costokg.Size = new System.Drawing.Size(100, 31);
            this.txt_costokg.TabIndex = 2;
            this.txt_costokg.TextChanged += new System.EventHandler(this.txt_costokg_TextChanged);
            this.txt_costokg.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txt_costokg_KeyDown);
            this.txt_costokg.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txt_costokg_KeyPress);
            this.txt_costokg.MouseLeave += new System.EventHandler(this.txt_costokg_MouseLeave);
            this.txt_costokg.MouseHover += new System.EventHandler(this.txt_costokg_MouseHover);
            this.txt_costokg.MouseUp += new System.Windows.Forms.MouseEventHandler(this.txt_costokg_MouseUp);
            // 
            // lbl_kilos
            // 
            this.lbl_kilos.AutoSize = true;
            this.lbl_kilos.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_kilos.Location = new System.Drawing.Point(6, 54);
            this.lbl_kilos.Name = "lbl_kilos";
            this.lbl_kilos.Size = new System.Drawing.Size(114, 24);
            this.lbl_kilos.TabIndex = 1;
            this.lbl_kilos.Text = "Kilogramos";
            // 
            // lbl_precioporkilo
            // 
            this.lbl_precioporkilo.AutoSize = true;
            this.lbl_precioporkilo.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_precioporkilo.Location = new System.Drawing.Point(4, 16);
            this.lbl_precioporkilo.Name = "lbl_precioporkilo";
            this.lbl_precioporkilo.Size = new System.Drawing.Size(131, 24);
            this.lbl_precioporkilo.TabIndex = 0;
            this.lbl_precioporkilo.Text = "Costo por Kg";
            // 
            // lbl_pago
            // 
            this.lbl_pago.AutoSize = true;
            this.lbl_pago.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_pago.Location = new System.Drawing.Point(595, 354);
            this.lbl_pago.Name = "lbl_pago";
            this.lbl_pago.Size = new System.Drawing.Size(106, 37);
            this.lbl_pago.TabIndex = 16;
            this.lbl_pago.Text = "Pago:";
            // 
            // lbl_cambio
            // 
            this.lbl_cambio.AutoSize = true;
            this.lbl_cambio.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_cambio.Location = new System.Drawing.Point(596, 441);
            this.lbl_cambio.Name = "lbl_cambio";
            this.lbl_cambio.Size = new System.Drawing.Size(144, 37);
            this.lbl_cambio.TabIndex = 17;
            this.lbl_cambio.Text = "Cambio:";
            // 
            // txt_pago
            // 
            this.txt_pago.Cursor = System.Windows.Forms.Cursors.NoMove2D;
            this.txt_pago.Font = new System.Drawing.Font("Microsoft Sans Serif", 24.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_pago.Location = new System.Drawing.Point(825, 360);
            this.txt_pago.Name = "txt_pago";
            this.txt_pago.Size = new System.Drawing.Size(100, 45);
            this.txt_pago.TabIndex = 18;
            this.txt_pago.TextChanged += new System.EventHandler(this.txt_pago_TextChanged);
            this.txt_pago.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txt_pago_KeyDown);
            this.txt_pago.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txt_pago_KeyPress);
            this.txt_pago.MouseLeave += new System.EventHandler(this.txt_pago_MouseLeave);
            this.txt_pago.MouseHover += new System.EventHandler(this.txt_pago_MouseHover);
            this.txt_pago.MouseUp += new System.Windows.Forms.MouseEventHandler(this.txt_pago_MouseUp);
            // 
            // lbl_cambio2
            // 
            this.lbl_cambio2.AutoSize = true;
            this.lbl_cambio2.Font = new System.Drawing.Font("Microsoft Sans Serif", 27.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_cambio2.Location = new System.Drawing.Point(807, 441);
            this.lbl_cambio2.Name = "lbl_cambio2";
            this.lbl_cambio2.Size = new System.Drawing.Size(0, 42);
            this.lbl_cambio2.TabIndex = 19;
            // 
            // txt_total
            // 
            this.txt_total.Cursor = System.Windows.Forms.Cursors.NoMove2D;
            this.txt_total.Font = new System.Drawing.Font("Microsoft Sans Serif", 24.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_total.Location = new System.Drawing.Point(825, 404);
            this.txt_total.Name = "txt_total";
            this.txt_total.Size = new System.Drawing.Size(100, 45);
            this.txt_total.TabIndex = 20;
            this.txt_total.TextChanged += new System.EventHandler(this.txt_total_TextChanged);
            this.txt_total.MouseLeave += new System.EventHandler(this.txt_total_MouseLeave);
            this.txt_total.MouseHover += new System.EventHandler(this.txt_total_MouseHover);
            this.txt_total.MouseUp += new System.Windows.Forms.MouseEventHandler(this.txt_total_MouseUp);
            // 
            // txt_cambio
            // 
            this.txt_cambio.Cursor = System.Windows.Forms.Cursors.NoMove2D;
            this.txt_cambio.Font = new System.Drawing.Font("Microsoft Sans Serif", 24.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_cambio.Location = new System.Drawing.Point(825, 449);
            this.txt_cambio.Name = "txt_cambio";
            this.txt_cambio.ReadOnly = true;
            this.txt_cambio.Size = new System.Drawing.Size(100, 45);
            this.txt_cambio.TabIndex = 21;
            this.txt_cambio.TextChanged += new System.EventHandler(this.txt_cambio_TextChanged);
            this.txt_cambio.MouseLeave += new System.EventHandler(this.txt_cambio_MouseLeave);
            this.txt_cambio.MouseHover += new System.EventHandler(this.txt_cambio_MouseHover);
            this.txt_cambio.MouseUp += new System.Windows.Forms.MouseEventHandler(this.txt_cambio_MouseUp);
            // 
            // btn_registrarventa
            // 
            this.btn_registrarventa.BackColor = System.Drawing.Color.Gold;
            this.btn_registrarventa.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_registrarventa.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_registrarventa.Location = new System.Drawing.Point(931, 412);
            this.btn_registrarventa.Name = "btn_registrarventa";
            this.btn_registrarventa.Size = new System.Drawing.Size(185, 75);
            this.btn_registrarventa.TabIndex = 22;
            this.btn_registrarventa.Text = "TERMINAR VENTA";
            this.btn_registrarventa.UseVisualStyleBackColor = false;
            this.btn_registrarventa.Click += new System.EventHandler(this.btn_calcularcambio_Click);
            this.btn_registrarventa.Enter += new System.EventHandler(this.btn_registrarventa_Enter);
            this.btn_registrarventa.Leave += new System.EventHandler(this.btn_registrarventa_Leave);
            this.btn_registrarventa.MouseLeave += new System.EventHandler(this.btn_registrarventa_MouseLeave);
            this.btn_registrarventa.MouseHover += new System.EventHandler(this.btn_registrarventa_MouseHover);
            this.btn_registrarventa.MouseMove += new System.Windows.Forms.MouseEventHandler(this.btn_registrarventa_MouseMove);
            // 
            // listBox1
            // 
            this.listBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.listBox1.FormattingEnabled = true;
            this.listBox1.HorizontalScrollbar = true;
            this.listBox1.ItemHeight = 24;
            this.listBox1.Location = new System.Drawing.Point(182, 98);
            this.listBox1.Name = "listBox1";
            this.listBox1.ScrollAlwaysVisible = true;
            this.listBox1.Size = new System.Drawing.Size(120, 52);
            this.listBox1.Sorted = true;
            this.listBox1.TabIndex = 23;
            this.listBox1.SelectedIndexChanged += new System.EventHandler(this.listBox1_SelectedIndexChanged);
            // 
            // lbl_precio
            // 
            this.lbl_precio.AutoSize = true;
            this.lbl_precio.BackColor = System.Drawing.Color.Yellow;
            this.lbl_precio.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_precio.Location = new System.Drawing.Point(389, 3);
            this.lbl_precio.Name = "lbl_precio";
            this.lbl_precio.Size = new System.Drawing.Size(418, 37);
            this.lbl_precio.TabIndex = 24;
            this.lbl_precio.Text = "PRECIO DEL PRODUCTO";
            // 
            // tot_articulos
            // 
            this.tot_articulos.AutoSize = true;
            this.tot_articulos.BackColor = System.Drawing.Color.Transparent;
            this.tot_articulos.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tot_articulos.Location = new System.Drawing.Point(63, 457);
            this.tot_articulos.Name = "tot_articulos";
            this.tot_articulos.Size = new System.Drawing.Size(404, 37);
            this.tot_articulos.TabIndex = 25;
            this.tot_articulos.Text = "TOTAL DE ARTICULOS :";
            // 
            // tot_articulos2
            // 
            this.tot_articulos2.AutoSize = true;
            this.tot_articulos2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tot_articulos2.Location = new System.Drawing.Point(292, 457);
            this.tot_articulos2.Name = "tot_articulos2";
            this.tot_articulos2.Size = new System.Drawing.Size(0, 24);
            this.tot_articulos2.TabIndex = 26;
            // 
            // btn_auto
            // 
            this.btn_auto.BackColor = System.Drawing.Color.GreenYellow;
            this.btn_auto.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_auto.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_auto.Location = new System.Drawing.Point(835, 3);
            this.btn_auto.Name = "btn_auto";
            this.btn_auto.Size = new System.Drawing.Size(75, 43);
            this.btn_auto.TabIndex = 27;
            this.btn_auto.Text = "AUTO";
            this.btn_auto.UseVisualStyleBackColor = false;
            this.btn_auto.Click += new System.EventHandler(this.btn_auto_Click);
            // 
            // button1
            // 
            this.button1.BackgroundImage = global::Punto_Venta.Properties.Resources.borrarultimo;
            this.button1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.button1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button1.Location = new System.Drawing.Point(501, 337);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 82);
            this.button1.TabIndex = 5;
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // cont_label
            // 
            this.cont_label.AutoSize = true;
            this.cont_label.Location = new System.Drawing.Point(968, 113);
            this.cont_label.Name = "cont_label";
            this.cont_label.Size = new System.Drawing.Size(0, 13);
            this.cont_label.TabIndex = 28;
            // 
            // timer2
            // 
            this.timer2.Interval = 500;
            this.timer2.Tick += new System.EventHandler(this.timer2_Tick);
            // 
            // lbl_comandos
            // 
            this.lbl_comandos.AutoSize = true;
            this.lbl_comandos.BackColor = System.Drawing.Color.Transparent;
            this.lbl_comandos.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_comandos.Location = new System.Drawing.Point(543, 469);
            this.lbl_comandos.Name = "lbl_comandos";
            this.lbl_comandos.Size = new System.Drawing.Size(756, 16);
            this.lbl_comandos.TabIndex = 29;
            this.lbl_comandos.Text = "F1: MOVERSE A PAGO/CODIGO | F2: MOVERSE DE CUADRO | F5: BORRAR TODO | ESC: BORRAR" +
    " ULTIMO";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.MediumAquamarine;
            this.ClientSize = new System.Drawing.Size(1093, 501);
            this.Controls.Add(this.lbl_comandos);
            this.Controls.Add(this.cont_label);
            this.Controls.Add(this.btn_auto);
            this.Controls.Add(this.tot_articulos2);
            this.Controls.Add(this.tot_articulos);
            this.Controls.Add(this.lbl_precio);
            this.Controls.Add(this.listBox1);
            this.Controls.Add(this.btn_registrarventa);
            this.Controls.Add(this.txt_cambio);
            this.Controls.Add(this.txt_total);
            this.Controls.Add(this.lbl_cambio2);
            this.Controls.Add(this.txt_pago);
            this.Controls.Add(this.lbl_cambio);
            this.Controls.Add(this.lbl_pago);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.btn_agregar);
            this.Controls.Add(this.comboBox1);
            this.Controls.Add(this.txt_cantidad);
            this.Controls.Add(this.lbl_codigo);
            this.Controls.Add(this.lbl_producto);
            this.Controls.Add(this.btn_cerrar);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.lbl_total);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lbl_cantidad);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.KeyPreview = true;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form1";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.Form1_FormClosed);
            this.Load += new System.EventHandler(this.Form1_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.Form1_KeyDown);
            this.KeyUp += new System.Windows.Forms.KeyEventHandler(this.Form1_KeyUp);
            this.Resize += new System.EventHandler(this.Form1_Resize);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Label lbl_total;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button btn_cerrar;
        private System.Windows.Forms.Label lbl_cantidad;
        private System.Windows.Forms.Label lbl_producto;
        private System.Windows.Forms.Label lbl_codigo;
        private System.Windows.Forms.TextBox txt_cantidad;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.Button btn_agregar;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox txt_kg;
        private System.Windows.Forms.TextBox txt_costokg;
        private System.Windows.Forms.Label lbl_kilos;
        private System.Windows.Forms.Label lbl_precioporkilo;
        private System.Windows.Forms.Button btn_agregarkilo;
        private System.Windows.Forms.TextBox txt_costokgfinal;
        private System.Windows.Forms.Label lbl_preciofinalkg;
        private System.Windows.Forms.Label lbl_pago;
        private System.Windows.Forms.Label lbl_cambio;
        private System.Windows.Forms.TextBox txt_pago;
        private System.Windows.Forms.Label lbl_cambio2;
        private System.Windows.Forms.TextBox txt_total;
        private System.Windows.Forms.TextBox txt_cambio;
        private System.Windows.Forms.Button btn_registrarventa;
        private System.Windows.Forms.ListBox listBox1;
        private System.Windows.Forms.Label lbl_precio;
        private System.Windows.Forms.Label tot_articulos;
        private System.Windows.Forms.Label tot_articulos2;
        private System.Windows.Forms.Button btn_auto;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Label cont_label;
        private System.Windows.Forms.Timer timer2;
        private System.Windows.Forms.Label lbl_comandos;
        private System.Windows.Forms.DataGridViewTextBoxColumn Precio;
        private System.Windows.Forms.DataGridViewTextBoxColumn Nombre;
        private System.Windows.Forms.DataGridViewTextBoxColumn Cantidad;
        private System.Windows.Forms.DataGridViewTextBoxColumn Total;
    }
}

