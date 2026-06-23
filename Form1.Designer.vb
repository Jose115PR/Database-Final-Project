<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        Me.Salir = New System.Windows.Forms.Button()
        Me.Entrar = New System.Windows.Forms.Button()
        Me.Contrasena = New System.Windows.Forms.TextBox()
        Me.Usuario = New System.Windows.Forms.TextBox()
        Me.lblContrasena = New System.Windows.Forms.Label()
        Me.lblUsuario = New System.Windows.Forms.Label()
        Me.PictureBox2 = New System.Windows.Forms.PictureBox()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.UpdateUser = New System.Windows.Forms.Button()
        Me.CreateUser = New System.Windows.Forms.Button()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Salir
        '
        Me.Salir.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold)
        Me.Salir.Location = New System.Drawing.Point(81, 396)
        Me.Salir.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.Salir.Name = "Salir"
        Me.Salir.Size = New System.Drawing.Size(100, 63)
        Me.Salir.TabIndex = 15
        Me.Salir.Text = "Salir"
        Me.Salir.UseVisualStyleBackColor = True
        '
        'Entrar
        '
        Me.Entrar.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold)
        Me.Entrar.Location = New System.Drawing.Point(231, 396)
        Me.Entrar.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.Entrar.Name = "Entrar"
        Me.Entrar.Size = New System.Drawing.Size(100, 63)
        Me.Entrar.TabIndex = 14
        Me.Entrar.Text = "Entrar"
        Me.Entrar.UseVisualStyleBackColor = True
        '
        'Contrasena
        '
        Me.Contrasena.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold)
        Me.Contrasena.Location = New System.Drawing.Point(179, 315)
        Me.Contrasena.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.Contrasena.Name = "Contrasena"
        Me.Contrasena.Size = New System.Drawing.Size(151, 30)
        Me.Contrasena.TabIndex = 13
        '
        'Usuario
        '
        Me.Usuario.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold)
        Me.Usuario.Location = New System.Drawing.Point(179, 236)
        Me.Usuario.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.Usuario.Name = "Usuario"
        Me.Usuario.Size = New System.Drawing.Size(151, 30)
        Me.Usuario.TabIndex = 12
        '
        'lblContrasena
        '
        Me.lblContrasena.AutoSize = True
        Me.lblContrasena.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblContrasena.Location = New System.Drawing.Point(16, 319)
        Me.lblContrasena.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblContrasena.Name = "lblContrasena"
        Me.lblContrasena.Size = New System.Drawing.Size(124, 25)
        Me.lblContrasena.TabIndex = 11
        Me.lblContrasena.Text = "Contrasena"
        '
        'lblUsuario
        '
        Me.lblUsuario.AutoSize = True
        Me.lblUsuario.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblUsuario.Location = New System.Drawing.Point(57, 240)
        Me.lblUsuario.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblUsuario.Name = "lblUsuario"
        Me.lblUsuario.Size = New System.Drawing.Size(86, 25)
        Me.lblUsuario.TabIndex = 10
        Me.lblUsuario.Text = "Usuario"
        '
        'PictureBox2
        '
        Me.PictureBox2.BackgroundImage = CType(resources.GetObject("PictureBox2.BackgroundImage"), System.Drawing.Image)
        Me.PictureBox2.Image = CType(resources.GetObject("PictureBox2.Image"), System.Drawing.Image)
        Me.PictureBox2.Location = New System.Drawing.Point(115, 15)
        Me.PictureBox2.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.PictureBox2.Name = "PictureBox2"
        Me.PictureBox2.Size = New System.Drawing.Size(185, 166)
        Me.PictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.PictureBox2.TabIndex = 9
        Me.PictureBox2.TabStop = False
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), System.Drawing.Image)
        Me.PictureBox1.Location = New System.Drawing.Point(-1, -2)
        Me.PictureBox1.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(431, 565)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 8
        Me.PictureBox1.TabStop = False
        '
        'UpdateUser
        '
        Me.UpdateUser.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold)
        Me.UpdateUser.Location = New System.Drawing.Point(11, 476)
        Me.UpdateUser.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.UpdateUser.Name = "UpdateUser"
        Me.UpdateUser.Size = New System.Drawing.Size(171, 63)
        Me.UpdateUser.TabIndex = 14
        Me.UpdateUser.Text = "Actualizar"
        Me.UpdateUser.UseVisualStyleBackColor = True
        '
        'CreateUser
        '
        Me.CreateUser.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold)
        Me.CreateUser.Location = New System.Drawing.Point(231, 476)
        Me.CreateUser.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.CreateUser.Name = "CreateUser"
        Me.CreateUser.Size = New System.Drawing.Size(181, 63)
        Me.CreateUser.TabIndex = 14
        Me.CreateUser.Text = "Nuevo Usuario"
        Me.CreateUser.UseVisualStyleBackColor = True
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(428, 554)
        Me.Controls.Add(Me.CreateUser)
        Me.Controls.Add(Me.UpdateUser)
        Me.Controls.Add(Me.Salir)
        Me.Controls.Add(Me.Entrar)
        Me.Controls.Add(Me.Contrasena)
        Me.Controls.Add(Me.Usuario)
        Me.Controls.Add(Me.lblContrasena)
        Me.Controls.Add(Me.lblUsuario)
        Me.Controls.Add(Me.PictureBox2)
        Me.Controls.Add(Me.PictureBox1)
        Me.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.Name = "Form1"
        Me.Text = "c"
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Salir As Button
    Friend WithEvents Entrar As Button
    Friend WithEvents Contrasena As TextBox
    Friend WithEvents Usuario As TextBox
    Friend WithEvents lblContrasena As Label
    Friend WithEvents lblUsuario As Label
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents UpdateUser As Button
    Friend WithEvents CreateUser As Button
End Class
