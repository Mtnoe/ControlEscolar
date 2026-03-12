namespace GestorEscolar
{
    partial class FormAlumnos
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            panelSuperior = new Panel();
            btnBuscar = new Button();
            txtBuscar = new TextBox();
            lblTitulo = new Label();
            panelDerecho = new Panel();
            btnEliminar = new Button();
            btnEditar = new Button();
            btnGuardar = new Button();
            btnNuevo = new Button();
            txtTelefonoTutor = new TextBox();
            lblTelefonoTutor = new Label();
            txtTutor = new TextBox();
            lblTutor = new Label();
            txtCorreo = new TextBox();
            lblCorreo = new Label();
            txtTelefono = new TextBox();
            lblTelefono = new Label();
            txtSemestre = new TextBox();
            lblSemestre = new Label();
            txtApellidos = new TextBox();
            lblApellidos = new Label();
            txtNombre = new TextBox();
            lblNombre = new Label();
            txtMatricula = new TextBox();
            lblMatricula = new Label();
            lblDetalleTitulo = new Label();
            dgvAlumnos = new DataGridView();
            panelSuperior.SuspendLayout();
            panelDerecho.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAlumnos).BeginInit();
            SuspendLayout();
            // 
            // panelSuperior
            // 
            panelSuperior.BackColor = Color.White;
            panelSuperior.Controls.Add(btnBuscar);
            panelSuperior.Controls.Add(txtBuscar);
            panelSuperior.Controls.Add(lblTitulo);
            panelSuperior.Dock = DockStyle.Top;
            panelSuperior.Location = new Point(0, 0);
            panelSuperior.Margin = new Padding(4, 5, 4, 5);
            panelSuperior.Name = "panelSuperior";
            panelSuperior.Size = new Size(1019, 92);
            panelSuperior.TabIndex = 0;
            // 
            // btnBuscar
            // 
            btnBuscar.BackColor = Color.FromArgb(26, 54, 135);
            btnBuscar.FlatAppearance.BorderSize = 0;
            btnBuscar.FlatStyle = FlatStyle.Flat;
            btnBuscar.ForeColor = Color.White;
            btnBuscar.Location = new Point(680, 28);
            btnBuscar.Margin = new Padding(4, 5, 4, 5);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(107, 42);
            btnBuscar.TabIndex = 2;
            btnBuscar.Text = "🔍 Buscar";
            btnBuscar.UseVisualStyleBackColor = false;
            // 
            // txtBuscar
            // 
            txtBuscar.Font = new Font("Segoe UI", 10F);
            txtBuscar.Location = new Point(333, 29);
            txtBuscar.Margin = new Padding(4, 5, 4, 5);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(332, 30);
            txtBuscar.TabIndex = 1;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.FromArgb(26, 54, 135);
            lblTitulo.Location = new Point(27, 28);
            lblTitulo.Margin = new Padding(4, 0, 4, 0);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(286, 32);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "👨‍🎓 Gestión de Alumnos";
            // 
            // panelDerecho
            // 
            panelDerecho.AutoScroll = true;
            panelDerecho.BackColor = Color.WhiteSmoke;
            panelDerecho.Controls.Add(btnEliminar);
            panelDerecho.Controls.Add(btnEditar);
            panelDerecho.Controls.Add(btnGuardar);
            panelDerecho.Controls.Add(btnNuevo);
            panelDerecho.Controls.Add(txtTelefonoTutor);
            panelDerecho.Controls.Add(lblTelefonoTutor);
            panelDerecho.Controls.Add(txtTutor);
            panelDerecho.Controls.Add(lblTutor);
            panelDerecho.Controls.Add(txtCorreo);
            panelDerecho.Controls.Add(lblCorreo);
            panelDerecho.Controls.Add(txtTelefono);
            panelDerecho.Controls.Add(lblTelefono);
            panelDerecho.Controls.Add(txtSemestre);
            panelDerecho.Controls.Add(lblSemestre);
            panelDerecho.Controls.Add(txtApellidos);
            panelDerecho.Controls.Add(lblApellidos);
            panelDerecho.Controls.Add(txtNombre);
            panelDerecho.Controls.Add(lblNombre);
            panelDerecho.Controls.Add(txtMatricula);
            panelDerecho.Controls.Add(lblMatricula);
            panelDerecho.Controls.Add(lblDetalleTitulo);
            panelDerecho.Dock = DockStyle.Right;
            panelDerecho.Location = new Point(619, 92);
            panelDerecho.Margin = new Padding(4, 5, 4, 5);
            panelDerecho.Name = "panelDerecho";
            panelDerecho.Size = new Size(400, 723);
            panelDerecho.TabIndex = 1;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.Tomato;
            btnEliminar.FlatAppearance.BorderSize = 0;
            btnEliminar.FlatStyle = FlatStyle.Flat;
            btnEliminar.ForeColor = Color.White;
            btnEliminar.Location = new Point(192, 692);
            btnEliminar.Margin = new Padding(4, 5, 4, 5);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(147, 54);
            btnEliminar.TabIndex = 12;
            btnEliminar.Text = "🗑️ Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            // 
            // btnEditar
            // 
            btnEditar.BackColor = Color.SteelBlue;
            btnEditar.FlatAppearance.BorderSize = 0;
            btnEditar.FlatStyle = FlatStyle.Flat;
            btnEditar.ForeColor = Color.White;
            btnEditar.Location = new Point(32, 692);
            btnEditar.Margin = new Padding(4, 5, 4, 5);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(147, 54);
            btnEditar.TabIndex = 11;
            btnEditar.Text = "✏️ Editar";
            btnEditar.UseVisualStyleBackColor = false;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.SeaGreen;
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.ForeColor = Color.White;
            btnGuardar.Location = new Point(192, 623);
            btnGuardar.Margin = new Padding(4, 5, 4, 5);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(147, 54);
            btnGuardar.TabIndex = 10;
            btnGuardar.Text = "💾 Guardar";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnNuevo
            // 
            btnNuevo.BackColor = Color.LightGray;
            btnNuevo.FlatAppearance.BorderSize = 0;
            btnNuevo.FlatStyle = FlatStyle.Flat;
            btnNuevo.Location = new Point(32, 623);
            btnNuevo.Margin = new Padding(4, 5, 4, 5);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(147, 54);
            btnNuevo.TabIndex = 9;
            btnNuevo.Text = "➕ Nuevo";
            btnNuevo.UseVisualStyleBackColor = false;
            // 
            // txtTelefonoTutor
            // 
            txtTelefonoTutor.Location = new Point(32, 557);
            txtTelefonoTutor.Margin = new Padding(4, 5, 4, 5);
            txtTelefonoTutor.Name = "txtTelefonoTutor";
            txtTelefonoTutor.Size = new Size(305, 27);
            txtTelefonoTutor.TabIndex = 20;
            // 
            // lblTelefonoTutor
            // 
            lblTelefonoTutor.AutoSize = true;
            lblTelefonoTutor.Location = new Point(28, 532);
            lblTelefonoTutor.Margin = new Padding(4, 0, 4, 0);
            lblTelefonoTutor.Name = "lblTelefonoTutor";
            lblTelefonoTutor.Size = new Size(109, 20);
            lblTelefonoTutor.TabIndex = 19;
            lblTelefonoTutor.Text = "Teléfono Tutor:";
            // 
            // txtTutor
            // 
            txtTutor.Location = new Point(32, 491);
            txtTutor.Margin = new Padding(4, 5, 4, 5);
            txtTutor.Name = "txtTutor";
            txtTutor.Size = new Size(305, 27);
            txtTutor.TabIndex = 18;
            // 
            // lblTutor
            // 
            lblTutor.AutoSize = true;
            lblTutor.Location = new Point(28, 466);
            lblTutor.Margin = new Padding(4, 0, 4, 0);
            lblTutor.Name = "lblTutor";
            lblTutor.Size = new Size(139, 20);
            lblTutor.TabIndex = 17;
            lblTutor.Text = "Padre/Madre/Tutor:";
            // 
            // txtCorreo
            // 
            txtCorreo.Location = new Point(32, 425);
            txtCorreo.Margin = new Padding(4, 5, 4, 5);
            txtCorreo.Name = "txtCorreo";
            txtCorreo.Size = new Size(305, 27);
            txtCorreo.TabIndex = 16;
            // 
            // lblCorreo
            // 
            lblCorreo.AutoSize = true;
            lblCorreo.Location = new Point(28, 400);
            lblCorreo.Margin = new Padding(4, 0, 4, 0);
            lblCorreo.Name = "lblCorreo";
            lblCorreo.Size = new Size(57, 20);
            lblCorreo.TabIndex = 15;
            lblCorreo.Text = "Correo:";
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(32, 358);
            txtTelefono.Margin = new Padding(4, 5, 4, 5);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(305, 27);
            txtTelefono.TabIndex = 14;
            // 
            // lblTelefono
            // 
            lblTelefono.AutoSize = true;
            lblTelefono.Location = new Point(28, 334);
            lblTelefono.Margin = new Padding(4, 0, 4, 0);
            lblTelefono.Name = "lblTelefono";
            lblTelefono.Size = new Size(70, 20);
            lblTelefono.TabIndex = 13;
            lblTelefono.Text = "Teléfono:";
            // 
            // txtSemestre
            // 
            txtSemestre.Location = new Point(32, 292);
            txtSemestre.Margin = new Padding(4, 5, 4, 5);
            txtSemestre.Name = "txtSemestre";
            txtSemestre.Size = new Size(305, 27);
            txtSemestre.TabIndex = 8;
            // 
            // lblSemestre
            // 
            lblSemestre.AutoSize = true;
            lblSemestre.Location = new Point(28, 268);
            lblSemestre.Margin = new Padding(4, 0, 4, 0);
            lblSemestre.Name = "lblSemestre";
            lblSemestre.Size = new Size(73, 20);
            lblSemestre.TabIndex = 7;
            lblSemestre.Text = "Semestre:";
            // 
            // txtApellidos
            // 
            txtApellidos.Location = new Point(32, 226);
            txtApellidos.Margin = new Padding(4, 5, 4, 5);
            txtApellidos.Name = "txtApellidos";
            txtApellidos.Size = new Size(305, 27);
            txtApellidos.TabIndex = 6;
            // 
            // lblApellidos
            // 
            lblApellidos.AutoSize = true;
            lblApellidos.Location = new Point(28, 202);
            lblApellidos.Margin = new Padding(4, 0, 4, 0);
            lblApellidos.Name = "lblApellidos";
            lblApellidos.Size = new Size(75, 20);
            lblApellidos.TabIndex = 5;
            lblApellidos.Text = "Apellidos:";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(32, 160);
            txtNombre.Margin = new Padding(4, 5, 4, 5);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(305, 27);
            txtNombre.TabIndex = 4;
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(28, 135);
            lblNombre.Margin = new Padding(4, 0, 4, 0);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(83, 20);
            lblNombre.TabIndex = 3;
            lblNombre.Text = "Nombre(s):";
            // 
            // txtMatricula
            // 
            txtMatricula.Location = new Point(32, 94);
            txtMatricula.Margin = new Padding(4, 5, 4, 5);
            txtMatricula.Name = "txtMatricula";
            txtMatricula.Size = new Size(305, 27);
            txtMatricula.TabIndex = 2;
            // 
            // lblMatricula
            // 
            lblMatricula.AutoSize = true;
            lblMatricula.Location = new Point(28, 69);
            lblMatricula.Margin = new Padding(4, 0, 4, 0);
            lblMatricula.Name = "lblMatricula";
            lblMatricula.Size = new Size(74, 20);
            lblMatricula.TabIndex = 1;
            lblMatricula.Text = "Matrícula:";
            // 
            // lblDetalleTitulo
            // 
            lblDetalleTitulo.AutoSize = true;
            lblDetalleTitulo.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblDetalleTitulo.ForeColor = Color.FromArgb(64, 64, 64);
            lblDetalleTitulo.Location = new Point(27, 23);
            lblDetalleTitulo.Margin = new Padding(4, 0, 4, 0);
            lblDetalleTitulo.Name = "lblDetalleTitulo";
            lblDetalleTitulo.Size = new Size(182, 28);
            lblDetalleTitulo.TabIndex = 0;
            lblDetalleTitulo.Text = "Datos del Alumno";
            // 
            // dgvAlumnos
            // 
            dgvAlumnos.AllowUserToAddRows = false;
            dgvAlumnos.AllowUserToDeleteRows = false;
            dgvAlumnos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAlumnos.BackgroundColor = Color.White;
            dgvAlumnos.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(26, 54, 135);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9.75F);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvAlumnos.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvAlumnos.ColumnHeadersHeight = 35;
            dgvAlumnos.Dock = DockStyle.Fill;
            dgvAlumnos.EnableHeadersVisualStyles = false;
            dgvAlumnos.Location = new Point(0, 92);
            dgvAlumnos.Margin = new Padding(4, 5, 4, 5);
            dgvAlumnos.Name = "dgvAlumnos";
            dgvAlumnos.ReadOnly = true;
            dgvAlumnos.RowHeadersVisible = false;
            dgvAlumnos.RowHeadersWidth = 51;
            dgvAlumnos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAlumnos.Size = new Size(619, 723);
            dgvAlumnos.TabIndex = 2;
            // 
            // FormAlumnos
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1019, 815);
            Controls.Add(dgvAlumnos);
            Controls.Add(panelDerecho);
            Controls.Add(panelSuperior);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(4, 5, 4, 5);
            Name = "FormAlumnos";
            Text = "FormAlumnos";
            panelSuperior.ResumeLayout(false);
            panelSuperior.PerformLayout();
            panelDerecho.ResumeLayout(false);
            panelDerecho.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAlumnos).EndInit();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelSuperior;
        private System.Windows.Forms.Panel panelDerecho;
        private System.Windows.Forms.DataGridView dgvAlumnos;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.TextBox txtBuscar;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.Label lblDetalleTitulo;
        private System.Windows.Forms.TextBox txtMatricula;
        private System.Windows.Forms.Label lblMatricula;
        private System.Windows.Forms.TextBox txtSemestre;
        private System.Windows.Forms.Label lblSemestre;
        private System.Windows.Forms.TextBox txtApellidos;
        private System.Windows.Forms.Label lblApellidos;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Button btnEditar;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnNuevo;

        private System.Windows.Forms.TextBox txtTutor;
        private System.Windows.Forms.Label lblTutor;
        private System.Windows.Forms.TextBox txtCorreo;
        private System.Windows.Forms.Label lblCorreo;
        private System.Windows.Forms.TextBox txtTelefono;
        private System.Windows.Forms.Label lblTelefono;
        // La nueva variable
        private System.Windows.Forms.TextBox txtTelefonoTutor;
        private System.Windows.Forms.Label lblTelefonoTutor;
    }
}