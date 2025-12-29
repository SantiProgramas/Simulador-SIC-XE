namespace Practica03
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.contador = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CP = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.FORMATO = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ETIQUETA = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.INSTRUCCION = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.OPERANDO = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.MODO_O_ERROR = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CODOB = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ERRORESCODOB = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.BLOQUE = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SECCION = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridView2 = new System.Windows.Forms.DataGridView();
            this.DIRECCION = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DIRECCION_TAMBSIM = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TIPO = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NUMBLOQUE = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SE = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CONTROLSE = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.toolStripButton1 = new System.Windows.Forms.ToolStripButton();
            this.toolStripButton2 = new System.Windows.Forms.ToolStripSplitButton();
            this.guardarArchivoIntermedioToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.guardarProgramaObjetoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripDropDownButton1 = new System.Windows.Forms.ToolStripDropDownButton();
            this.análisisSintácticoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.erPasoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.doPasoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.programaObjetoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ensamblarToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripButton3 = new System.Windows.Forms.ToolStripButton();
            this.toolStripButton4 = new System.Windows.Forms.ToolStripButton();
            this.toolStripButton5 = new System.Windows.Forms.ToolStripButton();
            this.VALORCP = new System.Windows.Forms.Label();
            this.dataGridView3 = new System.Windows.Forms.DataGridView();
            this.NUMEROBLOQUE = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NAMEBLOQUE = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.INICIOBLOQUE = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.FINBLOQUE = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SIZEBLOQUE = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DIRINICIO = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CONTROLBLOQUE = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label1 = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.button3 = new System.Windows.Forms.Button();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.richTextBox1 = new System.Windows.Forms.RichTextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.dataGridView5 = new System.Windows.Forms.DataGridView();
            this.NOMBRESECCION = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TAMSECCION = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CONTROLSECCION = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.richTextBox2 = new System.Windows.Forms.RichTextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).BeginInit();
            this.toolStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView5)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.contador,
            this.CP,
            this.FORMATO,
            this.ETIQUETA,
            this.INSTRUCCION,
            this.OPERANDO,
            this.MODO_O_ERROR,
            this.CODOB,
            this.ERRORESCODOB,
            this.BLOQUE,
            this.SECCION});
            this.dataGridView1.Location = new System.Drawing.Point(12, 78);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 62;
            this.dataGridView1.Size = new System.Drawing.Size(1581, 276);
            this.dataGridView1.TabIndex = 1;
            // 
            // contador
            // 
            this.contador.HeaderText = "Num. Linea";
            this.contador.MinimumWidth = 8;
            this.contador.Name = "contador";
            this.contador.Width = 150;
            // 
            // CP
            // 
            this.CP.HeaderText = "CP";
            this.CP.MinimumWidth = 8;
            this.CP.Name = "CP";
            this.CP.Width = 150;
            // 
            // FORMATO
            // 
            this.FORMATO.HeaderText = "Formato";
            this.FORMATO.MinimumWidth = 8;
            this.FORMATO.Name = "FORMATO";
            this.FORMATO.Width = 150;
            // 
            // ETIQUETA
            // 
            this.ETIQUETA.HeaderText = "Etiqueta";
            this.ETIQUETA.MinimumWidth = 8;
            this.ETIQUETA.Name = "ETIQUETA";
            this.ETIQUETA.Width = 150;
            // 
            // INSTRUCCION
            // 
            this.INSTRUCCION.HeaderText = "Instruccion";
            this.INSTRUCCION.MinimumWidth = 8;
            this.INSTRUCCION.Name = "INSTRUCCION";
            this.INSTRUCCION.Width = 150;
            // 
            // OPERANDO
            // 
            this.OPERANDO.HeaderText = "Operando";
            this.OPERANDO.MinimumWidth = 8;
            this.OPERANDO.Name = "OPERANDO";
            this.OPERANDO.Width = 150;
            // 
            // MODO_O_ERROR
            // 
            this.MODO_O_ERROR.HeaderText = "Modo de direccionamiento o error de programa";
            this.MODO_O_ERROR.MinimumWidth = 8;
            this.MODO_O_ERROR.Name = "MODO_O_ERROR";
            this.MODO_O_ERROR.Width = 200;
            // 
            // CODOB
            // 
            this.CODOB.HeaderText = "Codigo objeto";
            this.CODOB.MinimumWidth = 8;
            this.CODOB.Name = "CODOB";
            this.CODOB.Width = 150;
            // 
            // ERRORESCODOB
            // 
            this.ERRORESCODOB.HeaderText = "Error de codigo objeto";
            this.ERRORESCODOB.MinimumWidth = 8;
            this.ERRORESCODOB.Name = "ERRORESCODOB";
            this.ERRORESCODOB.Width = 150;
            // 
            // BLOQUE
            // 
            this.BLOQUE.HeaderText = "No. bloque";
            this.BLOQUE.MinimumWidth = 8;
            this.BLOQUE.Name = "BLOQUE";
            this.BLOQUE.Width = 150;
            // 
            // SECCION
            // 
            this.SECCION.HeaderText = "Sección";
            this.SECCION.Name = "SECCION";
            // 
            // dataGridView2
            // 
            this.dataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView2.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.DIRECCION,
            this.DIRECCION_TAMBSIM,
            this.TIPO,
            this.NUMBLOQUE,
            this.SE,
            this.CONTROLSE});
            this.dataGridView2.Location = new System.Drawing.Point(12, 374);
            this.dataGridView2.Name = "dataGridView2";
            this.dataGridView2.RowHeadersWidth = 62;
            this.dataGridView2.Size = new System.Drawing.Size(474, 280);
            this.dataGridView2.TabIndex = 1;
            // 
            // DIRECCION
            // 
            this.DIRECCION.HeaderText = "Simbolo";
            this.DIRECCION.MinimumWidth = 8;
            this.DIRECCION.Name = "DIRECCION";
            this.DIRECCION.Width = 125;
            // 
            // DIRECCION_TAMBSIM
            // 
            this.DIRECCION_TAMBSIM.HeaderText = "Direccion";
            this.DIRECCION_TAMBSIM.MinimumWidth = 8;
            this.DIRECCION_TAMBSIM.Name = "DIRECCION_TAMBSIM";
            this.DIRECCION_TAMBSIM.Width = 60;
            // 
            // TIPO
            // 
            this.TIPO.HeaderText = "Tipo";
            this.TIPO.MinimumWidth = 8;
            this.TIPO.Name = "TIPO";
            this.TIPO.Width = 150;
            // 
            // NUMBLOQUE
            // 
            this.NUMBLOQUE.HeaderText = "No. Bloque";
            this.NUMBLOQUE.MinimumWidth = 8;
            this.NUMBLOQUE.Name = "NUMBLOQUE";
            this.NUMBLOQUE.Width = 150;
            // 
            // SE
            // 
            this.SE.HeaderText = "Símbolo Externo";
            this.SE.MinimumWidth = 8;
            this.SE.Name = "SE";
            this.SE.Width = 150;
            // 
            // CONTROLSE
            // 
            this.CONTROLSE.HeaderText = "Sección";
            this.CONTROLSE.MinimumWidth = 8;
            this.CONTROLSE.Name = "CONTROLSE";
            this.CONTROLSE.Width = 150;
            // 
            // toolStrip1
            // 
            this.toolStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripButton1,
            this.toolStripButton2,
            this.toolStripDropDownButton1,
            this.toolStripButton3,
            this.toolStripButton4,
            this.toolStripButton5});
            this.toolStrip1.Location = new System.Drawing.Point(0, 0);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Padding = new System.Windows.Forms.Padding(0, 0, 2, 0);
            this.toolStrip1.Size = new System.Drawing.Size(1594, 31);
            this.toolStrip1.TabIndex = 2;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // toolStripButton1
            // 
            this.toolStripButton1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolStripButton1.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton1.Image")));
            this.toolStripButton1.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton1.Name = "toolStripButton1";
            this.toolStripButton1.Size = new System.Drawing.Size(28, 28);
            this.toolStripButton1.Text = "toolStripButton1";
            this.toolStripButton1.Click += new System.EventHandler(this.toolStripButton1_Click);
            // 
            // toolStripButton2
            // 
            this.toolStripButton2.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolStripButton2.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.guardarArchivoIntermedioToolStripMenuItem,
            this.guardarProgramaObjetoToolStripMenuItem});
            this.toolStripButton2.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton2.Image")));
            this.toolStripButton2.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton2.Name = "toolStripButton2";
            this.toolStripButton2.Size = new System.Drawing.Size(40, 28);
            this.toolStripButton2.Text = "toolStripButton2";
            // 
            // guardarArchivoIntermedioToolStripMenuItem
            // 
            this.guardarArchivoIntermedioToolStripMenuItem.Name = "guardarArchivoIntermedioToolStripMenuItem";
            this.guardarArchivoIntermedioToolStripMenuItem.Size = new System.Drawing.Size(221, 22);
            this.guardarArchivoIntermedioToolStripMenuItem.Text = "Guardar Archivo Intermedio";
            this.guardarArchivoIntermedioToolStripMenuItem.Click += new System.EventHandler(this.guardarArchivoIntermedioToolStripMenuItem_Click);
            // 
            // guardarProgramaObjetoToolStripMenuItem
            // 
            this.guardarProgramaObjetoToolStripMenuItem.Name = "guardarProgramaObjetoToolStripMenuItem";
            this.guardarProgramaObjetoToolStripMenuItem.Size = new System.Drawing.Size(221, 22);
            this.guardarProgramaObjetoToolStripMenuItem.Text = "Guardar Programa Objeto";
            this.guardarProgramaObjetoToolStripMenuItem.Click += new System.EventHandler(this.guardarProgramaObjetoToolStripMenuItem_Click);
            // 
            // toolStripDropDownButton1
            // 
            this.toolStripDropDownButton1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolStripDropDownButton1.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.análisisSintácticoToolStripMenuItem,
            this.erPasoToolStripMenuItem,
            this.doPasoToolStripMenuItem,
            this.programaObjetoToolStripMenuItem,
            this.ensamblarToolStripMenuItem});
            this.toolStripDropDownButton1.Image = ((System.Drawing.Image)(resources.GetObject("toolStripDropDownButton1.Image")));
            this.toolStripDropDownButton1.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripDropDownButton1.Name = "toolStripDropDownButton1";
            this.toolStripDropDownButton1.Size = new System.Drawing.Size(37, 28);
            this.toolStripDropDownButton1.Text = "toolStripDropDownButton1";
            // 
            // análisisSintácticoToolStripMenuItem
            // 
            this.análisisSintácticoToolStripMenuItem.Name = "análisisSintácticoToolStripMenuItem";
            this.análisisSintácticoToolStripMenuItem.Size = new System.Drawing.Size(169, 22);
            this.análisisSintácticoToolStripMenuItem.Text = "Análisis Sintáctico";
            this.análisisSintácticoToolStripMenuItem.Click += new System.EventHandler(this.análisisSintácticoToolStripMenuItem_Click);
            // 
            // erPasoToolStripMenuItem
            // 
            this.erPasoToolStripMenuItem.Name = "erPasoToolStripMenuItem";
            this.erPasoToolStripMenuItem.Size = new System.Drawing.Size(169, 22);
            this.erPasoToolStripMenuItem.Text = "1er Paso";
            this.erPasoToolStripMenuItem.Click += new System.EventHandler(this.erPasoToolStripMenuItem_Click);
            // 
            // doPasoToolStripMenuItem
            // 
            this.doPasoToolStripMenuItem.Name = "doPasoToolStripMenuItem";
            this.doPasoToolStripMenuItem.Size = new System.Drawing.Size(169, 22);
            this.doPasoToolStripMenuItem.Text = "2do Paso";
            this.doPasoToolStripMenuItem.Click += new System.EventHandler(this.doPasoToolStripMenuItem_Click);
            // 
            // programaObjetoToolStripMenuItem
            // 
            this.programaObjetoToolStripMenuItem.Name = "programaObjetoToolStripMenuItem";
            this.programaObjetoToolStripMenuItem.Size = new System.Drawing.Size(169, 22);
            this.programaObjetoToolStripMenuItem.Text = "Programa Objeto";
            this.programaObjetoToolStripMenuItem.Click += new System.EventHandler(this.programaObjetoToolStripMenuItem_Click);
            // 
            // ensamblarToolStripMenuItem
            // 
            this.ensamblarToolStripMenuItem.Name = "ensamblarToolStripMenuItem";
            this.ensamblarToolStripMenuItem.Size = new System.Drawing.Size(169, 22);
            this.ensamblarToolStripMenuItem.Text = "Ensamblar";
            this.ensamblarToolStripMenuItem.Click += new System.EventHandler(this.ensamblarToolStripMenuItem_Click);
            // 
            // toolStripButton3
            // 
            this.toolStripButton3.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolStripButton3.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton3.Image")));
            this.toolStripButton3.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton3.Name = "toolStripButton3";
            this.toolStripButton3.Size = new System.Drawing.Size(28, 28);
            this.toolStripButton3.Text = "toolStripButton3";
            this.toolStripButton3.Click += new System.EventHandler(this.toolStripButton3_Click);
            // 
            // toolStripButton4
            // 
            this.toolStripButton4.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolStripButton4.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton4.Image")));
            this.toolStripButton4.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton4.Name = "toolStripButton4";
            this.toolStripButton4.Size = new System.Drawing.Size(28, 28);
            this.toolStripButton4.Text = "toolStripButton4";
            this.toolStripButton4.Click += new System.EventHandler(this.toolStripButton4_Click);
            // 
            // toolStripButton5
            // 
            this.toolStripButton5.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolStripButton5.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton5.Image")));
            this.toolStripButton5.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton5.Name = "toolStripButton5";
            this.toolStripButton5.Size = new System.Drawing.Size(28, 28);
            this.toolStripButton5.Text = "toolStripButton5";
            // 
            // VALORCP
            // 
            this.VALORCP.AutoSize = true;
            this.VALORCP.Location = new System.Drawing.Point(499, 641);
            this.VALORCP.Name = "VALORCP";
            this.VALORCP.Size = new System.Drawing.Size(110, 13);
            this.VALORCP.TabIndex = 4;
            this.VALORCP.Text = "Tamaño del programa";
            // 
            // dataGridView3
            // 
            this.dataGridView3.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView3.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.NUMEROBLOQUE,
            this.NAMEBLOQUE,
            this.INICIOBLOQUE,
            this.FINBLOQUE,
            this.SIZEBLOQUE,
            this.DIRINICIO,
            this.CONTROLBLOQUE});
            this.dataGridView3.Location = new System.Drawing.Point(492, 374);
            this.dataGridView3.Name = "dataGridView3";
            this.dataGridView3.RowHeadersWidth = 62;
            this.dataGridView3.Size = new System.Drawing.Size(444, 264);
            this.dataGridView3.TabIndex = 8;
            // 
            // NUMEROBLOQUE
            // 
            this.NUMEROBLOQUE.HeaderText = "No. Bloque";
            this.NUMEROBLOQUE.MinimumWidth = 8;
            this.NUMEROBLOQUE.Name = "NUMEROBLOQUE";
            this.NUMEROBLOQUE.Width = 150;
            // 
            // NAMEBLOQUE
            // 
            this.NAMEBLOQUE.HeaderText = "Nombre del bloque";
            this.NAMEBLOQUE.MinimumWidth = 8;
            this.NAMEBLOQUE.Name = "NAMEBLOQUE";
            this.NAMEBLOQUE.Width = 150;
            // 
            // INICIOBLOQUE
            // 
            this.INICIOBLOQUE.HeaderText = "Inicio";
            this.INICIOBLOQUE.MinimumWidth = 8;
            this.INICIOBLOQUE.Name = "INICIOBLOQUE";
            this.INICIOBLOQUE.Visible = false;
            this.INICIOBLOQUE.Width = 150;
            // 
            // FINBLOQUE
            // 
            this.FINBLOQUE.HeaderText = "Fin";
            this.FINBLOQUE.MinimumWidth = 8;
            this.FINBLOQUE.Name = "FINBLOQUE";
            this.FINBLOQUE.Visible = false;
            this.FINBLOQUE.Width = 150;
            // 
            // SIZEBLOQUE
            // 
            this.SIZEBLOQUE.HeaderText = "Longitud";
            this.SIZEBLOQUE.MinimumWidth = 8;
            this.SIZEBLOQUE.Name = "SIZEBLOQUE";
            this.SIZEBLOQUE.Width = 150;
            // 
            // DIRINICIO
            // 
            this.DIRINICIO.HeaderText = "Direccion inicio (relativa)";
            this.DIRINICIO.MinimumWidth = 8;
            this.DIRINICIO.Name = "DIRINICIO";
            this.DIRINICIO.Width = 150;
            // 
            // CONTROLBLOQUE
            // 
            this.CONTROLBLOQUE.HeaderText = "Sección";
            this.CONTROLBLOQUE.MinimumWidth = 8;
            this.CONTROLBLOQUE.Name = "CONTROLBLOQUE";
            this.CONTROLBLOQUE.Width = 150;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(159, 36);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(46, 13);
            this.label1.TabIndex = 10;
            this.label1.Text = "Etiqueta";
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(162, 53);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(100, 20);
            this.textBox1.TabIndex = 11;
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(268, 53);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(100, 20);
            this.textBox2.TabIndex = 14;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(265, 36);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(59, 13);
            this.label2.TabIndex = 13;
            this.label2.Text = "Instrucción";
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(482, 49);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(75, 23);
            this.button3.TabIndex = 18;
            this.button3.Text = "Agregar";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // textBox3
            // 
            this.textBox3.Location = new System.Drawing.Point(376, 53);
            this.textBox3.Name = "textBox3";
            this.textBox3.Size = new System.Drawing.Size(100, 20);
            this.textBox3.TabIndex = 17;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(373, 36);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(54, 13);
            this.label3.TabIndex = 16;
            this.label3.Text = "Operando";
            // 
            // richTextBox1
            // 
            this.richTextBox1.Location = new System.Drawing.Point(563, 53);
            this.richTextBox1.Name = "richTextBox1";
            this.richTextBox1.Size = new System.Drawing.Size(561, 20);
            this.richTextBox1.TabIndex = 19;
            this.richTextBox1.Text = "";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(563, 36);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(92, 13);
            this.label4.TabIndex = 20;
            this.label4.Text = "Análisis Sintáctico";
            // 
            // dataGridView5
            // 
            this.dataGridView5.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView5.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.NOMBRESECCION,
            this.TAMSECCION,
            this.CONTROLSECCION});
            this.dataGridView5.Location = new System.Drawing.Point(1351, 374);
            this.dataGridView5.Margin = new System.Windows.Forms.Padding(2);
            this.dataGridView5.Name = "dataGridView5";
            this.dataGridView5.RowHeadersWidth = 62;
            this.dataGridView5.RowTemplate.Height = 28;
            this.dataGridView5.Size = new System.Drawing.Size(243, 280);
            this.dataGridView5.TabIndex = 21;
            // 
            // NOMBRESECCION
            // 
            this.NOMBRESECCION.HeaderText = "Sección";
            this.NOMBRESECCION.MinimumWidth = 8;
            this.NOMBRESECCION.Name = "NOMBRESECCION";
            this.NOMBRESECCION.Width = 150;
            // 
            // TAMSECCION
            // 
            this.TAMSECCION.HeaderText = "Tamaño";
            this.TAMSECCION.MinimumWidth = 8;
            this.TAMSECCION.Name = "TAMSECCION";
            this.TAMSECCION.Width = 150;
            // 
            // CONTROLSECCION
            // 
            this.CONTROLSECCION.HeaderText = "Índice";
            this.CONTROLSECCION.MinimumWidth = 8;
            this.CONTROLSECCION.Name = "CONTROLSECCION";
            this.CONTROLSECCION.Width = 150;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(9, 62);
            this.label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(95, 13);
            this.label5.TabIndex = 22;
            this.label5.Text = "Archivo Intermedio";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(15, 358);
            this.label6.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(94, 13);
            this.label6.TabIndex = 23;
            this.label6.Text = "Tabla de símbolos";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(499, 358);
            this.label7.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(89, 13);
            this.label7.TabIndex = 24;
            this.label7.Text = "Tabla de bloques";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(947, 358);
            this.label8.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(86, 13);
            this.label8.TabIndex = 25;
            this.label8.Text = "Programa Objeto";
            // 
            // richTextBox2
            // 
            this.richTextBox2.Location = new System.Drawing.Point(950, 375);
            this.richTextBox2.Name = "richTextBox2";
            this.richTextBox2.Size = new System.Drawing.Size(396, 279);
            this.richTextBox2.TabIndex = 26;
            this.richTextBox2.Text = "";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(1283, 682);
            this.Controls.Add(this.richTextBox2);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.dataGridView5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.richTextBox1);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.textBox3);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.textBox2);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dataGridView3);
            this.Controls.Add(this.VALORCP);
            this.Controls.Add(this.toolStrip1);
            this.Controls.Add(this.dataGridView2);
            this.Controls.Add(this.dataGridView1);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).EndInit();
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView5)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        public System.Windows.Forms.DataGridView dataGridView1;
        public System.Windows.Forms.DataGridView dataGridView2;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton toolStripButton1;
        public System.Windows.Forms.Label VALORCP;
        public System.Windows.Forms.DataGridView dataGridView3;
        private System.Windows.Forms.DataGridViewTextBoxColumn contador;
        private System.Windows.Forms.DataGridViewTextBoxColumn CP;
        private System.Windows.Forms.DataGridViewTextBoxColumn FORMATO;
        private System.Windows.Forms.DataGridViewTextBoxColumn ETIQUETA;
        private System.Windows.Forms.DataGridViewTextBoxColumn INSTRUCCION;
        private System.Windows.Forms.DataGridViewTextBoxColumn OPERANDO;
        private System.Windows.Forms.DataGridViewTextBoxColumn MODO_O_ERROR;
        private System.Windows.Forms.DataGridViewTextBoxColumn CODOB;
        private System.Windows.Forms.DataGridViewTextBoxColumn ERRORESCODOB;
        private System.Windows.Forms.DataGridViewTextBoxColumn BLOQUE;
        private System.Windows.Forms.ToolStripDropDownButton toolStripDropDownButton1;
        private System.Windows.Forms.ToolStripMenuItem análisisSintácticoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem erPasoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem doPasoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem programaObjetoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem ensamblarToolStripMenuItem;
        private System.Windows.Forms.ToolStripButton toolStripButton3;
        private System.Windows.Forms.ToolStripSplitButton toolStripButton2;
        private System.Windows.Forms.ToolStripMenuItem guardarArchivoIntermedioToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem guardarProgramaObjetoToolStripMenuItem;
        private System.Windows.Forms.DataGridViewTextBoxColumn DIRECCION;
        private System.Windows.Forms.DataGridViewTextBoxColumn DIRECCION_TAMBSIM;
        private System.Windows.Forms.DataGridViewTextBoxColumn TIPO;
        private System.Windows.Forms.DataGridViewTextBoxColumn NUMBLOQUE;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.TextBox textBox3;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.RichTextBox richTextBox1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ToolStripButton toolStripButton4;
        private System.Windows.Forms.ToolStripButton toolStripButton5;
        private System.Windows.Forms.DataGridViewTextBoxColumn SE;
        private System.Windows.Forms.DataGridViewTextBoxColumn CONTROLSE;
        public System.Windows.Forms.DataGridView dataGridView5;
        private System.Windows.Forms.DataGridViewTextBoxColumn NOMBRESECCION;
        private System.Windows.Forms.DataGridViewTextBoxColumn TAMSECCION;
        private System.Windows.Forms.DataGridViewTextBoxColumn CONTROLSECCION;
        private System.Windows.Forms.DataGridViewTextBoxColumn NUMEROBLOQUE;
        private System.Windows.Forms.DataGridViewTextBoxColumn NAMEBLOQUE;
        private System.Windows.Forms.DataGridViewTextBoxColumn INICIOBLOQUE;
        private System.Windows.Forms.DataGridViewTextBoxColumn FINBLOQUE;
        private System.Windows.Forms.DataGridViewTextBoxColumn SIZEBLOQUE;
        private System.Windows.Forms.DataGridViewTextBoxColumn DIRINICIO;
        private System.Windows.Forms.DataGridViewTextBoxColumn CONTROLBLOQUE;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        public System.Windows.Forms.RichTextBox richTextBox2;
        private System.Windows.Forms.DataGridViewTextBoxColumn SECCION;
    }
}

