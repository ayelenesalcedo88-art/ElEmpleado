namespace ElEmpleado
{
    partial class Form1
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

        private void InitializeComponent()
        {
            this.groupDatos = new System.Windows.Forms.GroupBox();
            this.lblNombre = new System.Windows.Forms.Label();
            this.lblApellido = new System.Windows.Forms.Label();
            this.lblSexo = new System.Windows.Forms.Label();
            this.lblNacimiento = new System.Windows.Forms.Label();
            this.lblIngreso = new System.Windows.Forms.Label();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.txtApellido = new System.Windows.Forms.TextBox();
            this.cmbSexo = new System.Windows.Forms.ComboBox();
            this.dtpNacimiento = new System.Windows.Forms.DateTimePicker();
            this.dtpIngreso = new System.Windows.Forms.DateTimePicker();
            this.picEmpleado = new System.Windows.Forms.PictureBox();
            this.groupSalario = new System.Windows.Forms.GroupBox();
            this.lblSalario = new System.Windows.Forms.Label();
            this.txtSalario = new System.Windows.Forms.TextBox();
            this.btnModificar = new System.Windows.Forms.Button();
            this.groupCalculos = new System.Windows.Forms.GroupBox();
            this.btnEdad = new System.Windows.Forms.Button();
            this.btnAntiguedad = new System.Windows.Forms.Button();
            this.btnPrestaciones = new System.Windows.Forms.Button();
            this.txtEdad = new System.Windows.Forms.TextBox();
            this.txtAntiguedad = new System.Windows.Forms.TextBox();
            this.txtPrestaciones = new System.Windows.Forms.TextBox();
            this.groupExtension = new System.Windows.Forms.GroupBox();
            this.btnOpcion1 = new System.Windows.Forms.Button();
            this.btnOpcion2 = new System.Windows.Forms.Button();
            this.groupDatos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picEmpleado)).BeginInit();
            this.groupSalario.SuspendLayout();
            this.groupCalculos.SuspendLayout();
            this.groupExtension.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupDatos
            // 
            this.groupDatos.Controls.Add(this.lblNombre);
            this.groupDatos.Controls.Add(this.lblApellido);
            this.groupDatos.Controls.Add(this.lblSexo);
            this.groupDatos.Controls.Add(this.lblNacimiento);
            this.groupDatos.Controls.Add(this.lblIngreso);
            this.groupDatos.Controls.Add(this.txtNombre);
            this.groupDatos.Controls.Add(this.txtApellido);
            this.groupDatos.Controls.Add(this.cmbSexo);
            this.groupDatos.Controls.Add(this.dtpNacimiento);
            this.groupDatos.Controls.Add(this.dtpIngreso);
            this.groupDatos.Controls.Add(this.picEmpleado);
            this.groupDatos.Location = new System.Drawing.Point(13, 7);
            this.groupDatos.Margin = new System.Windows.Forms.Padding(4);
            this.groupDatos.Name = "groupDatos";
            this.groupDatos.Padding = new System.Windows.Forms.Padding(4);
            this.groupDatos.Size = new System.Drawing.Size(636, 287);
            this.groupDatos.TabIndex = 0;
            this.groupDatos.TabStop = false;
            this.groupDatos.Text = "Datos Personales";
            // 
            // lblNombre
            // 
            this.lblNombre.Location = new System.Drawing.Point(26, 37);
            this.lblNombre.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Size = new System.Drawing.Size(154, 27);
            this.lblNombre.TabIndex = 0;
            this.lblNombre.Text = "Nombre:";
            // 
            // lblApellido
            // 
            this.lblApellido.Location = new System.Drawing.Point(26, 77);
            this.lblApellido.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblApellido.Name = "lblApellido";
            this.lblApellido.Size = new System.Drawing.Size(154, 27);
            this.lblApellido.TabIndex = 1;
            this.lblApellido.Text = "Apellido:";
            // 
            // lblSexo
            // 
            this.lblSexo.Location = new System.Drawing.Point(26, 117);
            this.lblSexo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSexo.Name = "lblSexo";
            this.lblSexo.Size = new System.Drawing.Size(154, 27);
            this.lblSexo.TabIndex = 2;
            this.lblSexo.Text = "Sexo:";
            // 
            // lblNacimiento
            // 
            this.lblNacimiento.Location = new System.Drawing.Point(4, 160);
            this.lblNacimiento.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblNacimiento.Name = "lblNacimiento";
            this.lblNacimiento.Size = new System.Drawing.Size(181, 27);
            this.lblNacimiento.TabIndex = 3;
            this.lblNacimiento.Text = "Fecha de Nacimiento:";
            // 
            // lblIngreso
            // 
            this.lblIngreso.Location = new System.Drawing.Point(26, 224);
            this.lblIngreso.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblIngreso.Name = "lblIngreso";
            this.lblIngreso.Size = new System.Drawing.Size(161, 27);
            this.lblIngreso.TabIndex = 4;
            this.lblIngreso.Text = "Fecha de Ingreso:";
            // 
            // txtNombre
            // 
            this.txtNombre.Location = new System.Drawing.Point(193, 33);
            this.txtNombre.Margin = new System.Windows.Forms.Padding(4);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(217, 26);
            this.txtNombre.TabIndex = 5;
            // 
            // txtApellido
            // 
            this.txtApellido.Location = new System.Drawing.Point(193, 73);
            this.txtApellido.Margin = new System.Windows.Forms.Padding(4);
            this.txtApellido.Name = "txtApellido";
            this.txtApellido.Size = new System.Drawing.Size(217, 26);
            this.txtApellido.TabIndex = 6;
            // 
            // cmbSexo
            // 
            this.cmbSexo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSexo.Items.AddRange(new object[] {
            "Femenino",
            "Masculino"});
            this.cmbSexo.Location = new System.Drawing.Point(193, 113);
            this.cmbSexo.Margin = new System.Windows.Forms.Padding(4);
            this.cmbSexo.Name = "cmbSexo";
            this.cmbSexo.Size = new System.Drawing.Size(153, 28);
            this.cmbSexo.TabIndex = 7;
            // 
            // dtpNacimiento
            // 
            this.dtpNacimiento.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpNacimiento.Location = new System.Drawing.Point(193, 160);
            this.dtpNacimiento.Margin = new System.Windows.Forms.Padding(4);
            this.dtpNacimiento.Name = "dtpNacimiento";
            this.dtpNacimiento.Size = new System.Drawing.Size(153, 26);
            this.dtpNacimiento.TabIndex = 8;
            // 
            // dtpIngreso
            // 
            this.dtpIngreso.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpIngreso.Location = new System.Drawing.Point(193, 220);
            this.dtpIngreso.Margin = new System.Windows.Forms.Padding(4);
            this.dtpIngreso.Name = "dtpIngreso";
            this.dtpIngreso.Size = new System.Drawing.Size(153, 26);
            this.dtpIngreso.TabIndex = 9;
            // 
            // picEmpleado
            // 
            this.picEmpleado.Image = global::ElEmpleado.Properties.Resources.images;
            this.picEmpleado.Location = new System.Drawing.Point(424, 29);
            this.picEmpleado.Margin = new System.Windows.Forms.Padding(4);
            this.picEmpleado.Name = "picEmpleado";
            this.picEmpleado.Size = new System.Drawing.Size(206, 213);
            this.picEmpleado.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picEmpleado.TabIndex = 10;
            this.picEmpleado.TabStop = false;
            // 
            // groupSalario
            // 
            this.groupSalario.Controls.Add(this.lblSalario);
            this.groupSalario.Controls.Add(this.txtSalario);
            this.groupSalario.Controls.Add(this.btnModificar);
            this.groupSalario.Location = new System.Drawing.Point(13, 307);
            this.groupSalario.Margin = new System.Windows.Forms.Padding(4);
            this.groupSalario.Name = "groupSalario";
            this.groupSalario.Padding = new System.Windows.Forms.Padding(4);
            this.groupSalario.Size = new System.Drawing.Size(636, 80);
            this.groupSalario.TabIndex = 1;
            this.groupSalario.TabStop = false;
            this.groupSalario.Text = "Salario";
            // 
            // lblSalario
            // 
            this.lblSalario.Location = new System.Drawing.Point(148, 35);
            this.lblSalario.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSalario.Name = "lblSalario";
            this.lblSalario.Size = new System.Drawing.Size(90, 27);
            this.lblSalario.TabIndex = 0;
            this.lblSalario.Text = "Salario:";
            // 
            // txtSalario
            // 
            this.txtSalario.Location = new System.Drawing.Point(238, 31);
            this.txtSalario.Margin = new System.Windows.Forms.Padding(4);
            this.txtSalario.Name = "txtSalario";
            this.txtSalario.Size = new System.Drawing.Size(147, 26);
            this.txtSalario.TabIndex = 1;
            // 
            // btnModificar
            // 
            this.btnModificar.Location = new System.Drawing.Point(399, 28);
            this.btnModificar.Margin = new System.Windows.Forms.Padding(4);
            this.btnModificar.Name = "btnModificar";
            this.btnModificar.Size = new System.Drawing.Size(109, 35);
            this.btnModificar.TabIndex = 2;
            this.btnModificar.Text = "Modificar";
            this.btnModificar.Click += new System.EventHandler(this.btnModificar_Click);
            // 
            // groupCalculos
            // 
            this.groupCalculos.Controls.Add(this.btnEdad);
            this.groupCalculos.Controls.Add(this.btnAntiguedad);
            this.groupCalculos.Controls.Add(this.btnPrestaciones);
            this.groupCalculos.Controls.Add(this.txtEdad);
            this.groupCalculos.Controls.Add(this.txtAntiguedad);
            this.groupCalculos.Controls.Add(this.txtPrestaciones);
            this.groupCalculos.Location = new System.Drawing.Point(13, 400);
            this.groupCalculos.Margin = new System.Windows.Forms.Padding(4);
            this.groupCalculos.Name = "groupCalculos";
            this.groupCalculos.Padding = new System.Windows.Forms.Padding(4);
            this.groupCalculos.Size = new System.Drawing.Size(636, 193);
            this.groupCalculos.TabIndex = 2;
            this.groupCalculos.TabStop = false;
            this.groupCalculos.Text = "Cálculos";
            // 
            // btnEdad
            // 
            this.btnEdad.Location = new System.Drawing.Point(122, 29);
            this.btnEdad.Margin = new System.Windows.Forms.Padding(4);
            this.btnEdad.Name = "btnEdad";
            this.btnEdad.Size = new System.Drawing.Size(244, 37);
            this.btnEdad.TabIndex = 0;
            this.btnEdad.Text = "Calcular Edad";
            this.btnEdad.Click += new System.EventHandler(this.btnEdad_Click);
            // 
            // btnAntiguedad
            // 
            this.btnAntiguedad.Location = new System.Drawing.Point(122, 83);
            this.btnAntiguedad.Margin = new System.Windows.Forms.Padding(4);
            this.btnAntiguedad.Name = "btnAntiguedad";
            this.btnAntiguedad.Size = new System.Drawing.Size(244, 37);
            this.btnAntiguedad.TabIndex = 1;
            this.btnAntiguedad.Text = "Calcular Antigüedad";
            this.btnAntiguedad.Click += new System.EventHandler(this.btnAntiguedad_Click);
            // 
            // btnPrestaciones
            // 
            this.btnPrestaciones.Location = new System.Drawing.Point(122, 136);
            this.btnPrestaciones.Margin = new System.Windows.Forms.Padding(4);
            this.btnPrestaciones.Name = "btnPrestaciones";
            this.btnPrestaciones.Size = new System.Drawing.Size(244, 37);
            this.btnPrestaciones.TabIndex = 2;
            this.btnPrestaciones.Text = "Calcular Prestaciones";
            this.btnPrestaciones.Click += new System.EventHandler(this.btnPrestaciones_Click);
            // 
            // txtEdad
            // 
            this.txtEdad.Location = new System.Drawing.Point(386, 33);
            this.txtEdad.Margin = new System.Windows.Forms.Padding(4);
            this.txtEdad.Name = "txtEdad";
            this.txtEdad.ReadOnly = true;
            this.txtEdad.Size = new System.Drawing.Size(147, 26);
            this.txtEdad.TabIndex = 3;
            // 
            // txtAntiguedad
            // 
            this.txtAntiguedad.Location = new System.Drawing.Point(386, 87);
            this.txtAntiguedad.Margin = new System.Windows.Forms.Padding(4);
            this.txtAntiguedad.Name = "txtAntiguedad";
            this.txtAntiguedad.ReadOnly = true;
            this.txtAntiguedad.Size = new System.Drawing.Size(147, 26);
            this.txtAntiguedad.TabIndex = 4;
            // 
            // txtPrestaciones
            // 
            this.txtPrestaciones.Location = new System.Drawing.Point(386, 140);
            this.txtPrestaciones.Margin = new System.Windows.Forms.Padding(4);
            this.txtPrestaciones.Name = "txtPrestaciones";
            this.txtPrestaciones.ReadOnly = true;
            this.txtPrestaciones.Size = new System.Drawing.Size(147, 26);
            this.txtPrestaciones.TabIndex = 5;
            // 
            // groupExtension
            // 
            this.groupExtension.Controls.Add(this.btnOpcion1);
            this.groupExtension.Controls.Add(this.btnOpcion2);
            this.groupExtension.Location = new System.Drawing.Point(13, 607);
            this.groupExtension.Margin = new System.Windows.Forms.Padding(4);
            this.groupExtension.Name = "groupExtension";
            this.groupExtension.Padding = new System.Windows.Forms.Padding(4);
            this.groupExtension.Size = new System.Drawing.Size(636, 77);
            this.groupExtension.TabIndex = 3;
            this.groupExtension.TabStop = false;
            this.groupExtension.Text = "Puntos de Extensión";
            // 
            // btnOpcion1
            // 
            this.btnOpcion1.Location = new System.Drawing.Point(206, 27);
            this.btnOpcion1.Margin = new System.Windows.Forms.Padding(4);
            this.btnOpcion1.Name = "btnOpcion1";
            this.btnOpcion1.Size = new System.Drawing.Size(116, 35);
            this.btnOpcion1.TabIndex = 0;
            this.btnOpcion1.Text = "Opción 1";
            this.btnOpcion1.Click += new System.EventHandler(this.btnOpcion1_Click);
            // 
            // btnOpcion2
            // 
            this.btnOpcion2.Location = new System.Drawing.Point(334, 27);
            this.btnOpcion2.Margin = new System.Windows.Forms.Padding(4);
            this.btnOpcion2.Name = "btnOpcion2";
            this.btnOpcion2.Size = new System.Drawing.Size(116, 35);
            this.btnOpcion2.TabIndex = 1;
            this.btnOpcion2.Text = "Opción 2";
            this.btnOpcion2.Click += new System.EventHandler(this.btnOpcion2_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(662, 693);
            this.Controls.Add(this.groupDatos);
            this.Controls.Add(this.groupSalario);
            this.Controls.Add(this.groupCalculos);
            this.Controls.Add(this.groupExtension);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Sistema de Empleados";
            this.groupDatos.ResumeLayout(false);
            this.groupDatos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picEmpleado)).EndInit();
            this.groupSalario.ResumeLayout(false);
            this.groupSalario.PerformLayout();
            this.groupCalculos.ResumeLayout(false);
            this.groupCalculos.PerformLayout();
            this.groupExtension.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.GroupBox groupDatos;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.Label lblApellido;
        private System.Windows.Forms.Label lblSexo;
        private System.Windows.Forms.Label lblNacimiento;
        private System.Windows.Forms.Label lblIngreso;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.TextBox txtApellido;
        private System.Windows.Forms.ComboBox cmbSexo;
        private System.Windows.Forms.DateTimePicker dtpNacimiento;
        private System.Windows.Forms.DateTimePicker dtpIngreso;
        private System.Windows.Forms.PictureBox picEmpleado;
        private System.Windows.Forms.GroupBox groupSalario;
        private System.Windows.Forms.Label lblSalario;
        private System.Windows.Forms.TextBox txtSalario;
        private System.Windows.Forms.Button btnModificar;
        private System.Windows.Forms.GroupBox groupCalculos;
        private System.Windows.Forms.Button btnEdad;
        private System.Windows.Forms.Button btnAntiguedad;
        private System.Windows.Forms.Button btnPrestaciones;
        private System.Windows.Forms.TextBox txtEdad;
        private System.Windows.Forms.TextBox txtAntiguedad;
        private System.Windows.Forms.TextBox txtPrestaciones;
        private System.Windows.Forms.GroupBox groupExtension;
        private System.Windows.Forms.Button btnOpcion1;
        private System.Windows.Forms.Button btnOpcion2;
    }
}
