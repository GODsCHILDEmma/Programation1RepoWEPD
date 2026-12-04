namespace Registro.WindowsForms
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            pnlheader = new Panel();
            lblTitulo = new Label();
            picLogo = new PictureBox();
            lblEslogan = new Label();
            lblEmpresa = new Label();
            grpParticipante = new GroupBox();
            btnLimpiar = new Button();
            btnEliminar = new Button();
            btnEditar = new Button();
            btnAgregar = new Button();
            cmbCurso = new ComboBox();
            numEdad = new NumericUpDown();
            txtNombre = new TextBox();
            txtApellido = new TextBox();
            txtId = new TextBox();
            lblCurso = new Label();
            lblEdad = new Label();
            lblApellido = new Label();
            lblNombre = new Label();
            lbliD = new Label();
            lblInscritos = new Label();
            txtBuscar = new TextBox();
            btnBuscar = new Button();
            btnListar = new Button();
            dgvInscritos = new DataGridView();
            pnlheader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            grpParticipante.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numEdad).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvInscritos).BeginInit();
            SuspendLayout();
            // 
            // pnlheader
            // 
            pnlheader.BackColor = Color.FromArgb(20, 43, 80);
            pnlheader.Controls.Add(lblTitulo);
            pnlheader.Controls.Add(picLogo);
            pnlheader.Controls.Add(lblEslogan);
            pnlheader.Controls.Add(lblEmpresa);
            pnlheader.Dock = DockStyle.Top;
            pnlheader.Location = new Point(0, 0);
            pnlheader.Margin = new Padding(3, 4, 3, 4);
            pnlheader.Name = "pnlheader";
            pnlheader.Size = new Size(1125, 118);
            pnlheader.TabIndex = 0;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.BackColor = Color.Transparent;
            lblTitulo.Font = new Font("Segoe UI", 12.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(560, 40);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(297, 23);
            lblTitulo.TabIndex = 3;
            lblTitulo.Text = "Sistema de Gestión de Participantes";
            // 
            // picLogo
            // 
            picLogo.BackColor = Color.Transparent;
            picLogo.Image = (Image)resources.GetObject("picLogo.Image");
            picLogo.Location = new Point(12, 0);
            picLogo.Margin = new Padding(3, 4, 3, 4);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(107, 101);
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picLogo.TabIndex = 2;
            picLogo.TabStop = false;
            picLogo.Click += picLogo_Click;
            // 
            // lblEslogan
            // 
            lblEslogan.AutoSize = true;
            lblEslogan.BackColor = Color.FromArgb(20, 43, 80);
            lblEslogan.Font = new Font("Segoe UI", 11F);
            lblEslogan.ForeColor = Color.FromArgb(185, 212, 243);
            lblEslogan.Location = new Point(134, 68);
            lblEslogan.Name = "lblEslogan";
            lblEslogan.Size = new Size(151, 20);
            lblEslogan.TabIndex = 1;
            lblEslogan.Text = "Impulsando tu futuro.";
            lblEslogan.Click += lblEslogan_Click;
            // 
            // lblEmpresa
            // 
            lblEmpresa.AutoSize = true;
            lblEmpresa.BackColor = Color.Transparent;
            lblEmpresa.Font = new Font("Segoe UI", 27.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEmpresa.ForeColor = Color.White;
            lblEmpresa.Location = new Point(125, 18);
            lblEmpresa.Name = "lblEmpresa";
            lblEmpresa.Size = new Size(171, 50);
            lblEmpresa.TabIndex = 1;
            lblEmpresa.Text = "Edunova";
            lblEmpresa.Click += lblEmpresa_Click;
            // 
            // grpParticipante
            // 
            grpParticipante.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpParticipante.BackColor = Color.White;
            grpParticipante.Controls.Add(btnLimpiar);
            grpParticipante.Controls.Add(btnEliminar);
            grpParticipante.Controls.Add(btnEditar);
            grpParticipante.Controls.Add(btnAgregar);
            grpParticipante.Controls.Add(cmbCurso);
            grpParticipante.Controls.Add(numEdad);
            grpParticipante.Controls.Add(txtNombre);
            grpParticipante.Controls.Add(txtApellido);
            grpParticipante.Controls.Add(txtId);
            grpParticipante.Controls.Add(lblCurso);
            grpParticipante.Controls.Add(lblEdad);
            grpParticipante.Controls.Add(lblApellido);
            grpParticipante.Controls.Add(lblNombre);
            grpParticipante.Controls.Add(lbliD);
            grpParticipante.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpParticipante.ForeColor = Color.FromArgb(20, 43, 80);
            grpParticipante.Location = new Point(21, 125);
            grpParticipante.Margin = new Padding(3, 4, 3, 4);
            grpParticipante.Name = "grpParticipante";
            grpParticipante.Padding = new Padding(3, 4, 3, 4);
            grpParticipante.Size = new Size(1080, 135);
            grpParticipante.TabIndex = 1;
            grpParticipante.TabStop = false;
            grpParticipante.Text = "Información del participante";
            // 
            // btnLimpiar
            // 
            btnLimpiar.BackColor = Color.LightSteelBlue;
            btnLimpiar.Cursor = Cursors.Hand;
            btnLimpiar.FlatAppearance.BorderSize = 0;
            btnLimpiar.FlatStyle = FlatStyle.Flat;
            btnLimpiar.Font = new Font("Segoe UI", 10F);
            btnLimpiar.ForeColor = Color.White;
            btnLimpiar.Location = new Point(405, 95);
            btnLimpiar.Margin = new Padding(3, 4, 3, 4);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(120, 31);
            btnLimpiar.TabIndex = 13;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = false;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.FromArgb(185, 28, 28);
            btnEliminar.Cursor = Cursors.Hand;
            btnEliminar.FlatAppearance.BorderSize = 0;
            btnEliminar.FlatStyle = FlatStyle.Flat;
            btnEliminar.Font = new Font("Segoe UI", 10F);
            btnEliminar.ForeColor = Color.White;
            btnEliminar.Location = new Point(275, 95);
            btnEliminar.Margin = new Padding(3, 4, 3, 4);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(120, 31);
            btnEliminar.TabIndex = 12;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnEditar
            // 
            btnEditar.BackColor = Color.LightSeaGreen;
            btnEditar.Cursor = Cursors.Hand;
            btnEditar.FlatAppearance.BorderSize = 0;
            btnEditar.FlatStyle = FlatStyle.Flat;
            btnEditar.Font = new Font("Segoe UI", 10F);
            btnEditar.ForeColor = Color.White;
            btnEditar.Location = new Point(145, 95);
            btnEditar.Margin = new Padding(3, 4, 3, 4);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(120, 31);
            btnEditar.TabIndex = 11;
            btnEditar.Text = "Editar";
            btnEditar.UseVisualStyleBackColor = false;
            btnEditar.Click += btnEditar_Click;
            // 
            // btnAgregar
            // 
            btnAgregar.BackColor = Color.RoyalBlue;
            btnAgregar.Cursor = Cursors.Hand;
            btnAgregar.FlatAppearance.BorderSize = 0;
            btnAgregar.FlatStyle = FlatStyle.Flat;
            btnAgregar.Font = new Font("Segoe UI", 10F);
            btnAgregar.ForeColor = Color.White;
            btnAgregar.Location = new Point(15, 95);
            btnAgregar.Margin = new Padding(3, 4, 3, 4);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(120, 31);
            btnAgregar.TabIndex = 10;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = false;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // cmbCurso
            // 
            cmbCurso.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCurso.Font = new Font("Segoe UI", 11F);
            cmbCurso.FormattingEnabled = true;
            cmbCurso.Location = new Point(619, 55);
            cmbCurso.Margin = new Padding(3, 4, 3, 4);
            cmbCurso.Name = "cmbCurso";
            cmbCurso.Size = new Size(300, 28);
            cmbCurso.TabIndex = 9;
            // 
            // numEdad
            // 
            numEdad.Font = new Font("Segoe UI", 11F);
            numEdad.Location = new Point(520, 55);
            numEdad.Maximum = new decimal(new int[] { 120, 0, 0, 0 });
            numEdad.Name = "numEdad";
            numEdad.Size = new Size(80, 27);
            numEdad.TabIndex = 8;
            // 
            // txtNombre
            // 
            txtNombre.Font = new Font("Segoe UI", 11F);
            txtNombre.Location = new Point(101, 55);
            txtNombre.Margin = new Padding(3, 4, 3, 4);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(190, 27);
            txtNombre.TabIndex = 7;
            // 
            // txtApellido
            // 
            txtApellido.Font = new Font("Segoe UI", 11F);
            txtApellido.Location = new Point(310, 55);
            txtApellido.Margin = new Padding(3, 4, 3, 4);
            txtApellido.Name = "txtApellido";
            txtApellido.Size = new Size(190, 27);
            txtApellido.TabIndex = 6;
            // 
            // txtId
            // 
            txtId.Font = new Font("Segoe UI", 11F);
            txtId.Location = new Point(15, 55);
            txtId.Margin = new Padding(3, 4, 3, 4);
            txtId.Name = "txtId";
            txtId.ReadOnly = true;
            txtId.Size = new Size(65, 27);
            txtId.TabIndex = 5;
            // 
            // lblCurso
            // 
            lblCurso.AutoSize = true;
            lblCurso.Font = new Font("Segoe UI", 10F);
            lblCurso.Location = new Point(619, 31);
            lblCurso.Name = "lblCurso";
            lblCurso.Size = new Size(45, 19);
            lblCurso.TabIndex = 4;
            lblCurso.Text = "Curso";
            // 
            // lblEdad
            // 
            lblEdad.AutoSize = true;
            lblEdad.Font = new Font("Segoe UI", 10F);
            lblEdad.Location = new Point(520, 31);
            lblEdad.Name = "lblEdad";
            lblEdad.Size = new Size(39, 19);
            lblEdad.TabIndex = 3;
            lblEdad.Text = "Edad";
            // 
            // lblApellido
            // 
            lblApellido.AutoSize = true;
            lblApellido.Font = new Font("Segoe UI", 10F);
            lblApellido.Location = new Point(310, 31);
            lblApellido.Name = "lblApellido";
            lblApellido.Size = new Size(58, 19);
            lblApellido.TabIndex = 2;
            lblApellido.Text = "Apellido";
            lblApellido.Click += lblApellido_Click;
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Font = new Font("Segoe UI", 10F);
            lblNombre.Location = new Point(101, 31);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(59, 19);
            lblNombre.TabIndex = 1;
            lblNombre.Text = "Nombre";
            // 
            // lbliD
            // 
            lbliD.AutoSize = true;
            lbliD.Font = new Font("Segoe UI", 10F);
            lbliD.Location = new Point(15, 31);
            lbliD.Name = "lbliD";
            lbliD.Size = new Size(23, 19);
            lbliD.TabIndex = 0;
            lbliD.Text = "ID";
            lbliD.Click += label1_Click;
            // 
            // lblInscritos
            // 
            lblInscritos.AutoSize = true;
            lblInscritos.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblInscritos.ForeColor = Color.FromArgb(20, 43, 80);
            lblInscritos.Location = new Point(20, 280);
            lblInscritos.Name = "lblInscritos";
            lblInscritos.Size = new Size(208, 25);
            lblInscritos.TabIndex = 2;
            lblInscritos.Text = "Participantes Inscritos";
            // 
            // txtBuscar
            // 
            txtBuscar.Location = new Point(510, 280);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.PlaceholderText = "\tBuscar por ID o nombre";
            txtBuscar.Size = new Size(230, 27);
            txtBuscar.TabIndex = 15;
            // 
            // btnBuscar
            // 
            btnBuscar.BackColor = Color.MidnightBlue;
            btnBuscar.ForeColor = Color.White;
            btnBuscar.Location = new Point(750, 280);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(100, 30);
            btnBuscar.TabIndex = 16;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = false;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // btnListar
            // 
            btnListar.BackColor = Color.MidnightBlue;
            btnListar.ForeColor = Color.White;
            btnListar.Location = new Point(860, 280);
            btnListar.Name = "btnListar";
            btnListar.Size = new Size(100, 30);
            btnListar.TabIndex = 17;
            btnListar.Text = "Listar";
            btnListar.UseVisualStyleBackColor = false;
            btnListar.Click += btnListar_Click;
            // 
            // dgvInscritos
            // 
            dgvInscritos.AllowUserToAddRows = false;
            dgvInscritos.AllowUserToDeleteRows = false;
            dgvInscritos.AllowUserToResizeColumns = false;
            dgvInscritos.AllowUserToResizeRows = false;
            dgvInscritos.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvInscritos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvInscritos.BackgroundColor = Color.White;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(20, 43, 80);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(20, 43, 80);
            dataGridViewCellStyle1.SelectionForeColor = Color.White;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvInscritos.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvInscritos.ColumnHeadersHeight = 35;
            dgvInscritos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvInscritos.EnableHeadersVisualStyles = false;
            dgvInscritos.GridColor = Color.FromArgb(220, 226, 235);
            dgvInscritos.Location = new Point(20, 325);
            dgvInscritos.MultiSelect = false;
            dgvInscritos.Name = "dgvInscritos";
            dgvInscritos.ReadOnly = true;
            dgvInscritos.RowHeadersVisible = false;
            dgvInscritos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvInscritos.Size = new Size(1080, 450);
            dgvInscritos.TabIndex = 18;
            dgvInscritos.CellClick += dgvInscritos_CellClick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 251);
            ClientSize = new Size(1125, 814);
            Controls.Add(dgvInscritos);
            Controls.Add(btnListar);
            Controls.Add(btnBuscar);
            Controls.Add(txtBuscar);
            Controls.Add(lblInscritos);
            Controls.Add(grpParticipante);
            Controls.Add(pnlheader);
            Font = new Font("Segoe UI", 11F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "\tEdunova - Registro de Participantes";
            pnlheader.ResumeLayout(false);
            pnlheader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            grpParticipante.ResumeLayout(false);
            grpParticipante.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numEdad).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvInscritos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlheader;
        private Label lblEmpresa;
        private Label lblEslogan;
        private PictureBox picLogo;
        private Label lblTitulo;
        private GroupBox grpParticipante;
        private Label lblCurso;
        private Label lblEdad;
        private Label lblApellido;
        private Label lblNombre;
        private Label lbliD;
        private TextBox txtNombre;
        private TextBox txtApellido;
        private TextBox txtId;
        private ComboBox comboBox1;
        private NumericUpDown numEdad;
        private ComboBox cmbCurso;
        private Button btnLimpiar;
        private Button btnEliminar;
        private Button btnEditar;
        private Button btnAgregar;
        private Label lblInscritos;
        private TextBox txtBuscar;
        private Button btnBuscar;
        private Button btnListar;
        private DataGridView dgvInscritos;
    }
}
