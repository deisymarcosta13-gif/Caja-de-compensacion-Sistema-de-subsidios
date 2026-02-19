namespace Caja_de_Compensacion
{
    partial class Ingreso_Datos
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
            label1 = new Label();
            label2 = new Label();
            groupBox1 = new GroupBox();
            lblreporteDatos = new Label();
            lblcampos = new Label();
            cmbEstructura = new ComboBox();
            cmbEstrato = new ComboBox();
            cmbTipoIdentificacion = new ComboBox();
            txtSalario = new TextBox();
            txtIdentificacio = new TextBox();
            txtValorSubsidio = new TextBox();
            txtnombre = new TextBox();
            dtpFechaAfiliacion = new DateTimePicker();
            btnSalir = new Button();
            btnLimpiar = new Button();
            btnRegistrar = new Button();
            label11 = new Label();
            label10 = new Label();
            groupBox2 = new GroupBox();
            optNo = new RadioButton();
            optSi = new RadioButton();
            label9 = new Label();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            btnEliminarPila = new Button();
            btnReportePila = new Button();
            dataGridView1 = new DataGridView();
            tabPage2 = new TabPage();
            btnEliminarCola = new Button();
            btnReporteCola = new Button();
            dataGridView2 = new DataGridView();
            tabPage3 = new TabPage();
            btnEliminarLista = new Button();
            btnReporteLista = new Button();
            dataGridView3 = new DataGridView();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).BeginInit();
            tabPage3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView3).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.Control;
            label1.Font = new Font("SimSun-ExtB", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(155, 9);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(447, 27);
            label1.TabIndex = 1;
            label1.Text = "CAJA DE COMPENSACION FAMILIAR";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = SystemColors.Control;
            label2.Font = new Font("SimSun-ExtB", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(273, 47);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(152, 19);
            label2.TabIndex = 3;
            label2.Text = "Subsidiar S.A";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(lblreporteDatos);
            groupBox1.Controls.Add(lblcampos);
            groupBox1.Controls.Add(cmbEstructura);
            groupBox1.Controls.Add(cmbEstrato);
            groupBox1.Controls.Add(cmbTipoIdentificacion);
            groupBox1.Controls.Add(txtSalario);
            groupBox1.Controls.Add(txtIdentificacio);
            groupBox1.Controls.Add(txtValorSubsidio);
            groupBox1.Controls.Add(txtnombre);
            groupBox1.Controls.Add(dtpFechaAfiliacion);
            groupBox1.Controls.Add(btnSalir);
            groupBox1.Controls.Add(btnLimpiar);
            groupBox1.Controls.Add(btnRegistrar);
            groupBox1.Controls.Add(label11);
            groupBox1.Controls.Add(label10);
            groupBox1.Controls.Add(groupBox2);
            groupBox1.Controls.Add(label9);
            groupBox1.Controls.Add(label8);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Font = new Font("SimSun-ExtB", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(30, 80);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(817, 259);
            groupBox1.TabIndex = 4;
            groupBox1.TabStop = false;
            groupBox1.Text = "Datos del afiliado";
            groupBox1.Enter += groupBox1_Enter;
            // 
            // lblreporteDatos
            // 
            lblreporteDatos.AutoSize = true;
            lblreporteDatos.Font = new Font("SimSun-ExtB", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblreporteDatos.Location = new Point(151, 213);
            lblreporteDatos.Name = "lblreporteDatos";
            lblreporteDatos.Size = new Size(35, 13);
            lblreporteDatos.TabIndex = 28;
            lblreporteDatos.Text = "hola";
            lblreporteDatos.Visible = false;
            // 
            // lblcampos
            // 
            lblcampos.AutoSize = true;
            lblcampos.BackColor = Color.Transparent;
            lblcampos.Font = new Font("SimSun-ExtB", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblcampos.ForeColor = Color.Red;
            lblcampos.Location = new Point(536, 245);
            lblcampos.Name = "lblcampos";
            lblcampos.Size = new Size(275, 11);
            lblcampos.TabIndex = 27;
            lblcampos.Text = "Los campos marcados con (*) son obligatorios.";
            lblcampos.Visible = false;
            // 
            // cmbEstructura
            // 
            cmbEstructura.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEstructura.Font = new Font("SimSun-ExtB", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbEstructura.FormattingEnabled = true;
            cmbEstructura.Items.AddRange(new object[] { "Pila", "Cola", "Lista" });
            cmbEstructura.Location = new Point(159, 173);
            cmbEstructura.Name = "cmbEstructura";
            cmbEstructura.Size = new Size(121, 21);
            cmbEstructura.TabIndex = 25;
            // 
            // cmbEstrato
            // 
            cmbEstrato.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEstrato.Font = new Font("SimSun-ExtB", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbEstrato.FormattingEnabled = true;
            cmbEstrato.Items.AddRange(new object[] { "1", "2", "3", "4", "5", "6" });
            cmbEstrato.Location = new Point(177, 99);
            cmbEstrato.Name = "cmbEstrato";
            cmbEstrato.Size = new Size(121, 21);
            cmbEstrato.TabIndex = 24;
            cmbEstrato.SelectedIndexChanged += cmbEstrato_SelectedIndexChanged_2;
            // 
            // cmbTipoIdentificacion
            // 
            cmbTipoIdentificacion.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTipoIdentificacion.Font = new Font("SimSun-ExtB", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbTipoIdentificacion.FormattingEnabled = true;
            cmbTipoIdentificacion.Items.AddRange(new object[] { "CC", "CE", "NUIP", "PAS" });
            cmbTipoIdentificacion.Location = new Point(177, 28);
            cmbTipoIdentificacion.Name = "cmbTipoIdentificacion";
            cmbTipoIdentificacion.Size = new Size(121, 21);
            cmbTipoIdentificacion.TabIndex = 23;
            cmbTipoIdentificacion.SelectedIndexChanged += cmbTipoIdentificacion_SelectedIndexChanged;
            // 
            // txtSalario
            // 
            txtSalario.Font = new Font("SimSun-ExtB", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSalario.Location = new Point(468, 63);
            txtSalario.Name = "txtSalario";
            txtSalario.Size = new Size(179, 20);
            txtSalario.TabIndex = 22;
            txtSalario.Text = "\r\n";
            txtSalario.TextChanged += txtSalario_TextChanged_1;
            // 
            // txtIdentificacio
            // 
            txtIdentificacio.Font = new Font("SimSun-ExtB", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtIdentificacio.Location = new Point(544, 29);
            txtIdentificacio.Name = "txtIdentificacio";
            txtIdentificacio.Size = new Size(179, 20);
            txtIdentificacio.TabIndex = 21;
            // 
            // txtValorSubsidio
            // 
            txtValorSubsidio.Font = new Font("SimSun-ExtB", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtValorSubsidio.Location = new Point(177, 135);
            txtValorSubsidio.Name = "txtValorSubsidio";
            txtValorSubsidio.ReadOnly = true;
            txtValorSubsidio.Size = new Size(179, 20);
            txtValorSubsidio.TabIndex = 20;
            txtValorSubsidio.TextChanged += txtValorSubsidio_TextChanged;
            // 
            // txtnombre
            // 
            txtnombre.Font = new Font("SimSun-ExtB", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtnombre.Location = new Point(138, 63);
            txtnombre.Name = "txtnombre";
            txtnombre.Size = new Size(218, 20);
            txtnombre.TabIndex = 19;
            // 
            // dtpFechaAfiliacion
            // 
            dtpFechaAfiliacion.Font = new Font("SimSun-ExtB", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpFechaAfiliacion.Location = new Point(553, 164);
            dtpFechaAfiliacion.Name = "dtpFechaAfiliacion";
            dtpFechaAfiliacion.Size = new Size(200, 20);
            dtpFechaAfiliacion.TabIndex = 18;
            dtpFechaAfiliacion.ValueChanged += dateTimePicker1_ValueChanged;
            // 
            // btnSalir
            // 
            btnSalir.BackColor = SystemColors.Menu;
            btnSalir.Font = new Font("SimSun-ExtB", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSalir.ForeColor = Color.Black;
            btnSalir.Location = new Point(632, 197);
            btnSalir.Margin = new Padding(4);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(91, 29);
            btnSalir.TabIndex = 17;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = false;
            btnSalir.Click += btnSalir_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.BackColor = SystemColors.Menu;
            btnLimpiar.Font = new Font("SimSun-ExtB", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLimpiar.ForeColor = Color.Black;
            btnLimpiar.Location = new Point(514, 197);
            btnLimpiar.Margin = new Padding(4);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(91, 29);
            btnLimpiar.TabIndex = 16;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = false;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnRegistrar
            // 
            btnRegistrar.BackColor = SystemColors.Menu;
            btnRegistrar.Font = new Font("SimSun-ExtB", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRegistrar.ForeColor = Color.Black;
            btnRegistrar.Location = new Point(395, 197);
            btnRegistrar.Margin = new Padding(4);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(91, 29);
            btnRegistrar.TabIndex = 15;
            btnRegistrar.Text = "Registrar";
            btnRegistrar.UseVisualStyleBackColor = false;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("SimSun-ExtB", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label11.Location = new Point(6, 213);
            label11.Name = "label11";
            label11.Size = new Size(143, 13);
            label11.TabIndex = 9;
            label11.Text = "Reporte de datos:";
            label11.Click += label11_Click;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("SimSun-ExtB", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label10.Location = new Point(373, 164);
            label10.Name = "label10";
            label10.Size = new Size(154, 13);
            label10.TabIndex = 8;
            label10.Text = "*Fecha de afiliacion:";
            label10.Click += label10_Click;
            // 
            // groupBox2
            // 
            groupBox2.BackColor = SystemColors.Control;
            groupBox2.Controls.Add(optNo);
            groupBox2.Controls.Add(optSi);
            groupBox2.Font = new Font("SimSun-ExtB", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox2.ForeColor = SystemColors.ActiveCaptionText;
            groupBox2.Location = new Point(373, 102);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(195, 59);
            groupBox2.TabIndex = 7;
            groupBox2.TabStop = false;
            groupBox2.Text = "*¿Afiliado al SISBEN?";
            // 
            // optNo
            // 
            optNo.AutoSize = true;
            optNo.Location = new Point(95, 33);
            optNo.Name = "optNo";
            optNo.Size = new Size(39, 17);
            optNo.TabIndex = 8;
            optNo.TabStop = true;
            optNo.Text = "No";
            optNo.UseVisualStyleBackColor = true;
            // 
            // optSi
            // 
            optSi.AutoSize = true;
            optSi.Location = new Point(22, 33);
            optSi.Name = "optSi";
            optSi.Size = new Size(39, 17);
            optSi.TabIndex = 0;
            optSi.TabStop = true;
            optSi.Text = "Si";
            optSi.UseVisualStyleBackColor = true;
            optSi.CheckedChanged += optSi_CheckedChanged_1;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("SimSun-ExtB", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label9.Location = new Point(373, 66);
            label9.Name = "label9";
            label9.Size = new Size(91, 13);
            label9.TabIndex = 6;
            label9.Text = "*Salario($):";
            label9.Click += label9_Click;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("SimSun-ExtB", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.Location = new Point(373, 32);
            label8.Name = "label8";
            label8.Size = new Size(175, 13);
            label8.TabIndex = 5;
            label8.Text = "*Nro. de identificacion:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("SimSun-ExtB", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.Location = new Point(6, 176);
            label7.Name = "label7";
            label7.Size = new Size(147, 13);
            label7.TabIndex = 4;
            label7.Text = "*Tipo de estructura:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("SimSun-ExtB", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(6, 137);
            label6.Name = "label6";
            label6.Size = new Size(168, 13);
            label6.TabIndex = 3;
            label6.Text = "Valor del subisidio($):";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("SimSun-ExtB", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(6, 102);
            label5.Name = "label5";
            label5.Size = new Size(175, 13);
            label5.TabIndex = 2;
            label5.Text = "*Estrato socioeconomico:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("SimSun-ExtB", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(6, 66);
            label4.Name = "label4";
            label4.Size = new Size(126, 13);
            label4.TabIndex = 1;
            label4.Text = "*Nombre completo:";
            label4.Click += label4_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("SimSun-ExtB", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(6, 32);
            label3.Name = "label3";
            label3.Size = new Size(175, 13);
            label3.TabIndex = 0;
            label3.Text = "*Tipo de identificacion:";
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Controls.Add(tabPage3);
            tabControl1.Font = new Font("SimSun-ExtB", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            tabControl1.Location = new Point(30, 345);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(858, 177);
            tabControl1.TabIndex = 5;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(btnEliminarPila);
            tabPage1.Controls.Add(btnReportePila);
            tabPage1.Controls.Add(dataGridView1);
            tabPage1.Location = new Point(4, 22);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(850, 151);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Pila";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // btnEliminarPila
            // 
            btnEliminarPila.BackColor = SystemColors.Menu;
            btnEliminarPila.Font = new Font("SimSun-ExtB", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEliminarPila.ForeColor = Color.Black;
            btnEliminarPila.Location = new Point(722, 86);
            btnEliminarPila.Margin = new Padding(4);
            btnEliminarPila.Name = "btnEliminarPila";
            btnEliminarPila.Size = new Size(91, 29);
            btnEliminarPila.TabIndex = 17;
            btnEliminarPila.Text = "Eliminar";
            btnEliminarPila.UseVisualStyleBackColor = false;
            btnEliminarPila.Click += btnEliminarPila_Click;
            // 
            // btnReportePila
            // 
            btnReportePila.BackColor = SystemColors.Menu;
            btnReportePila.Font = new Font("SimSun-ExtB", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnReportePila.ForeColor = Color.Black;
            btnReportePila.Location = new Point(722, 33);
            btnReportePila.Margin = new Padding(4);
            btnReportePila.Name = "btnReportePila";
            btnReportePila.Size = new Size(91, 29);
            btnReportePila.TabIndex = 16;
            btnReportePila.Text = "Reporte";
            btnReportePila.UseVisualStyleBackColor = false;
            btnReportePila.Click += btnReporte_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(2, 3);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(703, 146);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(btnEliminarCola);
            tabPage2.Controls.Add(btnReporteCola);
            tabPage2.Controls.Add(dataGridView2);
            tabPage2.Location = new Point(4, 22);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(850, 151);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Cola";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // btnEliminarCola
            // 
            btnEliminarCola.BackColor = SystemColors.Menu;
            btnEliminarCola.Font = new Font("SimSun-ExtB", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEliminarCola.ForeColor = Color.Black;
            btnEliminarCola.Location = new Point(722, 82);
            btnEliminarCola.Margin = new Padding(4);
            btnEliminarCola.Name = "btnEliminarCola";
            btnEliminarCola.Size = new Size(91, 29);
            btnEliminarCola.TabIndex = 18;
            btnEliminarCola.Text = "Eliminar";
            btnEliminarCola.UseVisualStyleBackColor = false;
            btnEliminarCola.Click += btnEliminarCola_Click;
            // 
            // btnReporteCola
            // 
            btnReporteCola.BackColor = SystemColors.Menu;
            btnReporteCola.Font = new Font("SimSun-ExtB", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnReporteCola.ForeColor = Color.Black;
            btnReporteCola.Location = new Point(722, 34);
            btnReporteCola.Margin = new Padding(4);
            btnReporteCola.Name = "btnReporteCola";
            btnReporteCola.Size = new Size(91, 29);
            btnReporteCola.TabIndex = 17;
            btnReporteCola.Text = "Reporte";
            btnReporteCola.UseVisualStyleBackColor = false;
            btnReporteCola.Click += btnReporteCola_Click;
            // 
            // dataGridView2
            // 
            dataGridView2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView2.Location = new Point(2, 0);
            dataGridView2.Name = "dataGridView2";
            dataGridView2.Size = new Size(703, 146);
            dataGridView2.TabIndex = 1;
            // 
            // tabPage3
            // 
            tabPage3.Controls.Add(btnEliminarLista);
            tabPage3.Controls.Add(btnReporteLista);
            tabPage3.Controls.Add(dataGridView3);
            tabPage3.Location = new Point(4, 22);
            tabPage3.Name = "tabPage3";
            tabPage3.Size = new Size(850, 151);
            tabPage3.TabIndex = 2;
            tabPage3.Text = "Lista";
            tabPage3.UseVisualStyleBackColor = true;
            // 
            // btnEliminarLista
            // 
            btnEliminarLista.BackColor = SystemColors.Menu;
            btnEliminarLista.Font = new Font("SimSun-ExtB", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEliminarLista.ForeColor = Color.Black;
            btnEliminarLista.Location = new Point(722, 85);
            btnEliminarLista.Margin = new Padding(4);
            btnEliminarLista.Name = "btnEliminarLista";
            btnEliminarLista.Size = new Size(91, 29);
            btnEliminarLista.TabIndex = 18;
            btnEliminarLista.Text = "Eliminar";
            btnEliminarLista.UseVisualStyleBackColor = false;
            btnEliminarLista.Click += btnEliminarLista_Click;
            // 
            // btnReporteLista
            // 
            btnReporteLista.BackColor = SystemColors.Menu;
            btnReporteLista.Font = new Font("SimSun-ExtB", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnReporteLista.ForeColor = Color.Black;
            btnReporteLista.Location = new Point(722, 29);
            btnReporteLista.Margin = new Padding(4);
            btnReporteLista.Name = "btnReporteLista";
            btnReporteLista.Size = new Size(91, 29);
            btnReporteLista.TabIndex = 17;
            btnReporteLista.Text = "Reporte";
            btnReporteLista.UseVisualStyleBackColor = false;
            btnReporteLista.Click += btnReporteLista_Click;
            // 
            // dataGridView3
            // 
            dataGridView3.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView3.Location = new Point(-4, 0);
            dataGridView3.Name = "dataGridView3";
            dataGridView3.Size = new Size(703, 146);
            dataGridView3.TabIndex = 1;
            dataGridView3.CellContentClick += dataGridView3_CellContentClick;
            // 
            // Ingreso_Datos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            ClientSize = new Size(911, 529);
            Controls.Add(tabControl1);
            Controls.Add(groupBox1);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Ingreso_Datos";
            Text = "Ingreso_Datos";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            tabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView2).EndInit();
            tabPage3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView3).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private GroupBox groupBox1;
        private Label label4;
        private Label label3;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label8;
        private Label label10;
        private GroupBox groupBox2;
        private RadioButton optNo;
        private RadioButton optSi;
        private Label label9;
        private Label label11;
        private Button btnSalir;
        private Button btnLimpiar;
        private Button btnRegistrar;
        private DateTimePicker dtpFechaAfiliacion;
        private ComboBox cmbEstructura;
        private ComboBox cmbEstrato;
        private ComboBox cmbTipoIdentificacion;
        private TextBox txtSalario;
        private TextBox txtIdentificacio;
        private TextBox txtValorSubsidio;
        private TextBox txtnombre;
        private TabControl tabControl1;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private TabPage tabPage3;
        private Button btnEliminarPila;
        private Button btnReportePila;
        private DataGridView dataGridView2;
        private DataGridView dataGridView3;
        private Button btnEliminarCola;
        private Button btnReporteCola;
        private Button btnEliminarLista;
        private Button btnReporteLista;
        private Label lblcampos;
        private DataGridView dataGridView1;
        private Label lblreporteDatos;
    }
}