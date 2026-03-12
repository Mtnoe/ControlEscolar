namespace GestorEscolar.CapaPresentacion
{
    partial class FormMaterias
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
            txtHoras = new TextBox();
            lblHoras = new Label();
            txtCreditos = new TextBox();
            lblCreditos = new Label();
            txtSemestre = new TextBox();
            lblSemestre = new Label();
            txtNombre = new TextBox();
            lblNombre = new Label();
            txtClave = new TextBox();
            lblClave = new Label();
            lblDetalleTitulo = new Label();
            dgvMaterias = new DataGridView();
            panelSuperior.SuspendLayout();
            panelDerecho.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMaterias).BeginInit();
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
            btnBuscar.Size = new Size(107, 41);
            btnBuscar.TabIndex = 2;
            btnBuscar.Text = "🔍 Buscar";
            btnBuscar.UseVisualStyleBackColor = false;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // txtBuscar
            // 
            txtBuscar.Font = new Font("Segoe UI", 10F);
            txtBuscar.Location = new Point(347, 29);
            txtBuscar.Margin = new Padding(4, 5, 4, 5);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(319, 30);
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
            lblTitulo.Size = new Size(283, 32);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "📚 Gestión de Materias";
            // 
            // panelDerecho
            // 
            panelDerecho.AutoScroll = true;
            panelDerecho.BackColor = Color.WhiteSmoke;
            panelDerecho.Controls.Add(btnEliminar);
            panelDerecho.Controls.Add(btnEditar);
            panelDerecho.Controls.Add(btnGuardar);
            panelDerecho.Controls.Add(btnNuevo);
            panelDerecho.Controls.Add(txtHoras);
            panelDerecho.Controls.Add(lblHoras);
            panelDerecho.Controls.Add(txtCreditos);
            panelDerecho.Controls.Add(lblCreditos);
            panelDerecho.Controls.Add(txtSemestre);
            panelDerecho.Controls.Add(lblSemestre);
            panelDerecho.Controls.Add(txtNombre);
            panelDerecho.Controls.Add(lblNombre);
            panelDerecho.Controls.Add(txtClave);
            panelDerecho.Controls.Add(lblClave);
            panelDerecho.Controls.Add(lblDetalleTitulo);
            panelDerecho.Dock = DockStyle.Right;
            panelDerecho.Location = new Point(646, 92);
            panelDerecho.Margin = new Padding(4, 5, 4, 5);
            panelDerecho.Name = "panelDerecho";
            panelDerecho.Size = new Size(373, 723);
            panelDerecho.TabIndex = 1;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.Tomato;
            btnEliminar.FlatAppearance.BorderSize = 0;
            btnEliminar.FlatStyle = FlatStyle.Flat;
            btnEliminar.ForeColor = Color.White;
            btnEliminar.Location = new Point(192, 578);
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
            btnEditar.Location = new Point(32, 578);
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
            btnGuardar.Location = new Point(192, 508);
            btnGuardar.Margin = new Padding(4, 5, 4, 5);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(147, 54);
            btnGuardar.TabIndex = 10;
            btnGuardar.Text = "💾 Guardar";
            btnGuardar.UseVisualStyleBackColor = false;
            // 
            // btnNuevo
            // 
            btnNuevo.BackColor = Color.LightGray;
            btnNuevo.FlatAppearance.BorderSize = 0;
            btnNuevo.FlatStyle = FlatStyle.Flat;
            btnNuevo.Location = new Point(32, 508);
            btnNuevo.Margin = new Padding(4, 5, 4, 5);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(147, 54);
            btnNuevo.TabIndex = 9;
            btnNuevo.Text = "➕ Nuevo";
            btnNuevo.UseVisualStyleBackColor = false;
            // 
            // txtHoras
            // 
            txtHoras.Location = new Point(32, 432);
            txtHoras.Margin = new Padding(4, 5, 4, 5);
            txtHoras.Name = "txtHoras";
            txtHoras.Size = new Size(305, 27);
            txtHoras.TabIndex = 14;
            // 
            // lblHoras
            // 
            lblHoras.AutoSize = true;
            lblHoras.Location = new Point(28, 408);
            lblHoras.Margin = new Padding(4, 0, 4, 0);
            lblHoras.Name = "lblHoras";
            lblHoras.Size = new Size(133, 20);
            lblHoras.TabIndex = 13;
            lblHoras.Text = "Horas por semana:";
            // 
            // txtCreditos
            // 
            txtCreditos.Location = new Point(32, 355);
            txtCreditos.Margin = new Padding(4, 5, 4, 5);
            txtCreditos.Name = "txtCreditos";
            txtCreditos.Size = new Size(305, 27);
            txtCreditos.TabIndex = 8;
            // 
            // lblCreditos
            // 
            lblCreditos.AutoSize = true;
            lblCreditos.Location = new Point(28, 331);
            lblCreditos.Margin = new Padding(4, 0, 4, 0);
            lblCreditos.Name = "lblCreditos";
            lblCreditos.Size = new Size(67, 20);
            lblCreditos.TabIndex = 7;
            lblCreditos.Text = "Créditos:";
            // 
            // txtSemestre
            // 
            txtSemestre.Location = new Point(32, 279);
            txtSemestre.Margin = new Padding(4, 5, 4, 5);
            txtSemestre.Name = "txtSemestre";
            txtSemestre.Size = new Size(305, 27);
            txtSemestre.TabIndex = 6;
            // 
            // lblSemestre
            // 
            lblSemestre.AutoSize = true;
            lblSemestre.Location = new Point(28, 254);
            lblSemestre.Margin = new Padding(4, 0, 4, 0);
            lblSemestre.Name = "lblSemestre";
            lblSemestre.Size = new Size(73, 20);
            lblSemestre.TabIndex = 5;
            lblSemestre.Text = "Semestre:";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(32, 201);
            txtNombre.Margin = new Padding(4, 5, 4, 5);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(305, 27);
            txtNombre.TabIndex = 4;
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(28, 178);
            lblNombre.Margin = new Padding(4, 0, 4, 0);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(159, 20);
            lblNombre.TabIndex = 3;
            lblNombre.Text = "Nombre de la Materia:";
            // 
            // txtClave
            // 
            txtClave.Location = new Point(32, 125);
            txtClave.Margin = new Padding(4, 5, 4, 5);
            txtClave.Name = "txtClave";
            txtClave.Size = new Size(305, 27);
            txtClave.TabIndex = 2;
            // 
            // lblClave
            // 
            lblClave.AutoSize = true;
            lblClave.Location = new Point(28, 100);
            lblClave.Margin = new Padding(4, 0, 4, 0);
            lblClave.Name = "lblClave";
            lblClave.Size = new Size(127, 20);
            lblClave.TabIndex = 1;
            lblClave.Text = "Clave (Ej. MAT01):";
            // 
            // lblDetalleTitulo
            // 
            lblDetalleTitulo.AutoSize = true;
            lblDetalleTitulo.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblDetalleTitulo.ForeColor = Color.FromArgb(64, 64, 64);
            lblDetalleTitulo.Location = new Point(27, 31);
            lblDetalleTitulo.Margin = new Padding(4, 0, 4, 0);
            lblDetalleTitulo.Name = "lblDetalleTitulo";
            lblDetalleTitulo.Size = new Size(199, 28);
            lblDetalleTitulo.TabIndex = 0;
            lblDetalleTitulo.Text = "Datos de la Materia";
            // 
            // dgvMaterias
            // 
            dgvMaterias.AllowUserToAddRows = false;
            dgvMaterias.AllowUserToDeleteRows = false;
            dgvMaterias.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMaterias.BackgroundColor = Color.White;
            dgvMaterias.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(26, 54, 135);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9.75F);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvMaterias.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvMaterias.ColumnHeadersHeight = 35;
            dgvMaterias.Dock = DockStyle.Fill;
            dgvMaterias.EnableHeadersVisualStyles = false;
            dgvMaterias.Location = new Point(0, 92);
            dgvMaterias.Margin = new Padding(4, 5, 4, 5);
            dgvMaterias.Name = "dgvMaterias";
            dgvMaterias.ReadOnly = true;
            dgvMaterias.RowHeadersVisible = false;
            dgvMaterias.RowHeadersWidth = 51;
            dgvMaterias.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMaterias.Size = new Size(646, 723);
            dgvMaterias.TabIndex = 2;
            // 
            // FormMaterias
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1019, 815);
            Controls.Add(dgvMaterias);
            Controls.Add(panelDerecho);
            Controls.Add(panelSuperior);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(4, 5, 4, 5);
            Name = "FormMaterias";
            Text = "1";
            panelSuperior.ResumeLayout(false);
            panelSuperior.PerformLayout();
            panelDerecho.ResumeLayout(false);
            panelDerecho.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMaterias).EndInit();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelSuperior;
        private System.Windows.Forms.Panel panelDerecho;
        private System.Windows.Forms.DataGridView dgvMaterias;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.TextBox txtBuscar;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.Label lblDetalleTitulo;
        private System.Windows.Forms.TextBox txtClave;
        private System.Windows.Forms.Label lblClave;
        private System.Windows.Forms.TextBox txtSemestre;
        private System.Windows.Forms.Label lblSemestre;
        private System.Windows.Forms.TextBox txtCreditos;
        private System.Windows.Forms.Label lblCreditos;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Button btnEditar;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnNuevo;
        private System.Windows.Forms.TextBox txtHoras;
        private System.Windows.Forms.Label lblHoras;
    }
}