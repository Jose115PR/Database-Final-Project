<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form3
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form3))
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.TextBox1 = New System.Windows.Forms.TextBox()
        Me.Actualizar = New System.Windows.Forms.Button()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.email = New System.Windows.Forms.TextBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.numeroCelular = New System.Windows.Forms.TextBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.textboxFechaNacimiento = New System.Windows.Forms.TextBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.zipCode = New System.Windows.Forms.TextBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.pueblo = New System.Windows.Forms.TextBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.direccionPostal = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.direccionFisica = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.nombreInicial = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.apellidoMaterno = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.apellidoPaterno = New System.Windows.Forms.TextBox()
        Me.apellido = New System.Windows.Forms.Label()
        Me.DataGridView1 = New System.Windows.Forms.DataGridView()
        Me.Buscar = New System.Windows.Forms.Button()
        Me.MenuStrip1 = New System.Windows.Forms.MenuStrip()
        Me.MENUToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.AGREGARDATOSToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ELIMINARDATOSToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.INORMACIONPROGRAMAToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.Salir = New System.Windows.Forms.Button()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox1.SuspendLayout()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.MenuStrip1.SuspendLayout()
        Me.SuspendLayout()
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), System.Drawing.Image)
        Me.PictureBox1.Location = New System.Drawing.Point(-1001, -689)
        Me.PictureBox1.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(3092, 1690)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.PictureBox1.TabIndex = 0
        Me.PictureBox1.TabStop = False
        '
        'TextBox1
        '
        Me.TextBox1.BackColor = System.Drawing.Color.LightSkyBlue
        Me.TextBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TextBox1.Font = New System.Drawing.Font("Microsoft Sans Serif", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox1.Location = New System.Drawing.Point(364, 54)
        Me.TextBox1.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.TextBox1.Name = "TextBox1"
        Me.TextBox1.Size = New System.Drawing.Size(598, 46)
        Me.TextBox1.TabIndex = 2
        Me.TextBox1.Text = "ACTUALIZACION DE SU DATOS"
        '
        'Actualizar
        '
        Me.Actualizar.BackColor = System.Drawing.Color.LightSkyBlue
        Me.Actualizar.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Actualizar.ForeColor = System.Drawing.Color.Black
        Me.Actualizar.Location = New System.Drawing.Point(364, 729)
        Me.Actualizar.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.Actualizar.Name = "Actualizar"
        Me.Actualizar.Size = New System.Drawing.Size(140, 59)
        Me.Actualizar.TabIndex = 4
        Me.Actualizar.Text = "Actualizar"
        Me.Actualizar.UseVisualStyleBackColor = False
        '
        'GroupBox1
        '
        Me.GroupBox1.BackColor = System.Drawing.Color.LightSkyBlue
        Me.GroupBox1.Controls.Add(Me.email)
        Me.GroupBox1.Controls.Add(Me.Label10)
        Me.GroupBox1.Controls.Add(Me.numeroCelular)
        Me.GroupBox1.Controls.Add(Me.Label9)
        Me.GroupBox1.Controls.Add(Me.textboxFechaNacimiento)
        Me.GroupBox1.Controls.Add(Me.Label8)
        Me.GroupBox1.Controls.Add(Me.zipCode)
        Me.GroupBox1.Controls.Add(Me.Label7)
        Me.GroupBox1.Controls.Add(Me.pueblo)
        Me.GroupBox1.Controls.Add(Me.Label6)
        Me.GroupBox1.Controls.Add(Me.direccionPostal)
        Me.GroupBox1.Controls.Add(Me.Label5)
        Me.GroupBox1.Controls.Add(Me.direccionFisica)
        Me.GroupBox1.Controls.Add(Me.Label4)
        Me.GroupBox1.Controls.Add(Me.nombreInicial)
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Controls.Add(Me.apellidoMaterno)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.apellidoPaterno)
        Me.GroupBox1.Controls.Add(Me.apellido)
        Me.GroupBox1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold)
        Me.GroupBox1.Location = New System.Drawing.Point(33, 129)
        Me.GroupBox1.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Padding = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.GroupBox1.Size = New System.Drawing.Size(492, 576)
        Me.GroupBox1.TabIndex = 7
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Ingrese los datos"
        '
        'email
        '
        Me.email.Location = New System.Drawing.Point(104, 507)
        Me.email.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.email.Name = "email"
        Me.email.Size = New System.Drawing.Size(324, 30)
        Me.email.TabIndex = 22
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Location = New System.Drawing.Point(19, 511)
        Me.Label10.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(72, 25)
        Me.Label10.TabIndex = 21
        Me.Label10.Text = "Email:"
        '
        'numeroCelular
        '
        Me.numeroCelular.Location = New System.Drawing.Point(259, 455)
        Me.numeroCelular.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.numeroCelular.Name = "numeroCelular"
        Me.numeroCelular.Size = New System.Drawing.Size(169, 30)
        Me.numeroCelular.TabIndex = 20
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(12, 459)
        Me.Label9.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(215, 25)
        Me.Label9.TabIndex = 18
        Me.Label9.Text = "Numero de Telefono:"
        '
        'textboxFechaNacimiento
        '
        Me.textboxFechaNacimiento.Location = New System.Drawing.Point(259, 406)
        Me.textboxFechaNacimiento.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.textboxFechaNacimiento.Name = "textboxFechaNacimiento"
        Me.textboxFechaNacimiento.Size = New System.Drawing.Size(169, 30)
        Me.textboxFechaNacimiento.TabIndex = 17
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(8, 410)
        Me.Label8.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(222, 25)
        Me.Label8.TabIndex = 16
        Me.Label8.Text = "Fecha de Nacimiento:"
        '
        'zipCode
        '
        Me.zipCode.Location = New System.Drawing.Point(208, 351)
        Me.zipCode.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.zipCode.Name = "zipCode"
        Me.zipCode.Size = New System.Drawing.Size(131, 30)
        Me.zipCode.TabIndex = 15
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(8, 354)
        Me.Label7.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(154, 25)
        Me.Label7.TabIndex = 14
        Me.Label7.Text = "Codigo Postal:"
        '
        'pueblo
        '
        Me.pueblo.Location = New System.Drawing.Point(208, 297)
        Me.pueblo.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.pueblo.Name = "pueblo"
        Me.pueblo.Size = New System.Drawing.Size(119, 30)
        Me.pueblo.TabIndex = 13
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(8, 297)
        Me.Label6.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(86, 25)
        Me.Label6.TabIndex = 12
        Me.Label6.Text = "Pueblo:"
        '
        'direccionPostal
        '
        Me.direccionPostal.Location = New System.Drawing.Point(208, 244)
        Me.direccionPostal.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.direccionPostal.Name = "direccionPostal"
        Me.direccionPostal.Size = New System.Drawing.Size(253, 30)
        Me.direccionPostal.TabIndex = 11
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(8, 247)
        Me.Label5.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(175, 25)
        Me.Label5.TabIndex = 10
        Me.Label5.Text = "Direccion Postal:"
        Me.Label5.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'direccionFisica
        '
        Me.direccionFisica.Location = New System.Drawing.Point(208, 198)
        Me.direccionFisica.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.direccionFisica.Name = "direccionFisica"
        Me.direccionFisica.Size = New System.Drawing.Size(253, 30)
        Me.direccionFisica.TabIndex = 9
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(8, 198)
        Me.Label4.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(172, 25)
        Me.Label4.TabIndex = 8
        Me.Label4.Text = "Direccion Fisica:"
        '
        'nombreInicial
        '
        Me.nombreInicial.Location = New System.Drawing.Point(208, 145)
        Me.nombreInicial.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.nombreInicial.Name = "nombreInicial"
        Me.nombreInicial.Size = New System.Drawing.Size(132, 30)
        Me.nombreInicial.TabIndex = 7
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(8, 150)
        Me.Label3.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(158, 25)
        Me.Label3.TabIndex = 6
        Me.Label3.Text = "Nombre Iniciar:"
        '
        'apellidoMaterno
        '
        Me.apellidoMaterno.Location = New System.Drawing.Point(208, 91)
        Me.apellidoMaterno.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.apellidoMaterno.Name = "apellidoMaterno"
        Me.apellidoMaterno.Size = New System.Drawing.Size(132, 30)
        Me.apellidoMaterno.TabIndex = 5
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(8, 98)
        Me.Label2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(182, 25)
        Me.Label2.TabIndex = 4
        Me.Label2.Text = "Apellido Materno:"
        '
        'apellidoPaterno
        '
        Me.apellidoPaterno.Location = New System.Drawing.Point(208, 39)
        Me.apellidoPaterno.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.apellidoPaterno.Name = "apellidoPaterno"
        Me.apellidoPaterno.Size = New System.Drawing.Size(132, 30)
        Me.apellidoPaterno.TabIndex = 3
        '
        'apellido
        '
        Me.apellido.AutoSize = True
        Me.apellido.Location = New System.Drawing.Point(8, 47)
        Me.apellido.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.apellido.Name = "apellido"
        Me.apellido.Size = New System.Drawing.Size(178, 25)
        Me.apellido.TabIndex = 2
        Me.apellido.Text = "Apellido Paterno:"
        '
        'DataGridView1
        '
        Me.DataGridView1.AllowUserToOrderColumns = True
        Me.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridView1.Location = New System.Drawing.Point(533, 129)
        Me.DataGridView1.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.DataGridView1.Name = "DataGridView1"
        Me.DataGridView1.RowHeadersWidth = 51
        Me.DataGridView1.Size = New System.Drawing.Size(1247, 576)
        Me.DataGridView1.TabIndex = 9
        '
        'Buscar
        '
        Me.Buscar.BackColor = System.Drawing.Color.LightSkyBlue
        Me.Buscar.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Buscar.Location = New System.Drawing.Point(533, 729)
        Me.Buscar.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.Buscar.Name = "Buscar"
        Me.Buscar.Size = New System.Drawing.Size(123, 59)
        Me.Buscar.TabIndex = 10
        Me.Buscar.Text = "Buscar"
        Me.Buscar.UseVisualStyleBackColor = False
        '
        'MenuStrip1
        '
        Me.MenuStrip1.BackgroundImage = CType(resources.GetObject("MenuStrip1.BackgroundImage"), System.Drawing.Image)
        Me.MenuStrip1.ImageScalingSize = New System.Drawing.Size(20, 20)
        Me.MenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.MENUToolStripMenuItem})
        Me.MenuStrip1.Location = New System.Drawing.Point(0, 0)
        Me.MenuStrip1.Name = "MenuStrip1"
        Me.MenuStrip1.Padding = New System.Windows.Forms.Padding(5, 2, 0, 2)
        Me.MenuStrip1.Size = New System.Drawing.Size(1793, 33)
        Me.MenuStrip1.TabIndex = 11
        Me.MenuStrip1.Text = "MenuStrip1"
        '
        'MENUToolStripMenuItem
        '
        Me.MENUToolStripMenuItem.BackColor = System.Drawing.Color.LightSkyBlue
        Me.MENUToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.AGREGARDATOSToolStripMenuItem, Me.ELIMINARDATOSToolStripMenuItem, Me.INORMACIONPROGRAMAToolStripMenuItem})
        Me.MENUToolStripMenuItem.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold)
        Me.MENUToolStripMenuItem.Name = "MENUToolStripMenuItem"
        Me.MENUToolStripMenuItem.Size = New System.Drawing.Size(88, 29)
        Me.MENUToolStripMenuItem.Text = "MENU"
        '
        'AGREGARDATOSToolStripMenuItem
        '
        Me.AGREGARDATOSToolStripMenuItem.BackColor = System.Drawing.Color.CadetBlue
        Me.AGREGARDATOSToolStripMenuItem.Name = "AGREGARDATOSToolStripMenuItem"
        Me.AGREGARDATOSToolStripMenuItem.Size = New System.Drawing.Size(366, 30)
        Me.AGREGARDATOSToolStripMenuItem.Text = "AGREGAR DATOS"
        '
        'ELIMINARDATOSToolStripMenuItem
        '
        Me.ELIMINARDATOSToolStripMenuItem.BackColor = System.Drawing.Color.Firebrick
        Me.ELIMINARDATOSToolStripMenuItem.Name = "ELIMINARDATOSToolStripMenuItem"
        Me.ELIMINARDATOSToolStripMenuItem.Size = New System.Drawing.Size(366, 30)
        Me.ELIMINARDATOSToolStripMenuItem.Text = "ELIMINAR DATOS"
        '
        'INORMACIONPROGRAMAToolStripMenuItem
        '
        Me.INORMACIONPROGRAMAToolStripMenuItem.BackColor = System.Drawing.SystemColors.Highlight
        Me.INORMACIONPROGRAMAToolStripMenuItem.Name = "INORMACIONPROGRAMAToolStripMenuItem"
        Me.INORMACIONPROGRAMAToolStripMenuItem.Size = New System.Drawing.Size(366, 30)
        Me.INORMACIONPROGRAMAToolStripMenuItem.Text = "INORMACION PROGRAMA"
        '
        'Salir
        '
        Me.Salir.BackColor = System.Drawing.Color.LightSkyBlue
        Me.Salir.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold)
        Me.Salir.Location = New System.Drawing.Point(679, 729)
        Me.Salir.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.Salir.Name = "Salir"
        Me.Salir.Size = New System.Drawing.Size(121, 59)
        Me.Salir.TabIndex = 12
        Me.Salir.Text = "Salir"
        Me.Salir.UseVisualStyleBackColor = False
        '
        'Form3
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1793, 832)
        Me.Controls.Add(Me.Salir)
        Me.Controls.Add(Me.Buscar)
        Me.Controls.Add(Me.DataGridView1)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.Actualizar)
        Me.Controls.Add(Me.TextBox1)
        Me.Controls.Add(Me.MenuStrip1)
        Me.Controls.Add(Me.PictureBox1)
        Me.MainMenuStrip = Me.MenuStrip1
        Me.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.Name = "Form3"
        Me.Text = "Form3"
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.MenuStrip1.ResumeLayout(False)
        Me.MenuStrip1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents Actualizar As Button
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents email As TextBox
    Friend WithEvents Label10 As Label
    Friend WithEvents numeroCelular As TextBox
    Friend WithEvents Label9 As Label
    Friend WithEvents textboxFechaNacimiento As TextBox
    Friend WithEvents Label8 As Label
    Friend WithEvents zipCode As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents pueblo As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents direccionPostal As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents direccionFisica As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents nombreInicial As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents apellidoMaterno As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents apellidoPaterno As TextBox
    Friend WithEvents apellido As Label
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents Buscar As Button
    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents MENUToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents AGREGARDATOSToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ELIMINARDATOSToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents INORMACIONPROGRAMAToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents Salir As Button
End Class
