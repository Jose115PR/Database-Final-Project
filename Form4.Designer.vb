<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form4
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form4))
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.TextBox1 = New System.Windows.Forms.TextBox()
        Me.Eliminar = New System.Windows.Forms.Button()
        Me.Salir = New System.Windows.Forms.Button()
        Me.DataGridView1 = New System.Windows.Forms.DataGridView()
        Me.MenuStrip1 = New System.Windows.Forms.MenuStrip()
        Me.MENUToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.AGREGARDATOSToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ACTUALIZARDATOSToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.INFORMACIONPROGRAMAToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.Buscar = New System.Windows.Forms.Button()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.MenuStrip1.SuspendLayout()
        Me.SuspendLayout()
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), System.Drawing.Image)
        Me.PictureBox1.Location = New System.Drawing.Point(-258, -281)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(1529, 1180)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.PictureBox1.TabIndex = 0
        Me.PictureBox1.TabStop = False
        '
        'TextBox1
        '
        Me.TextBox1.BackColor = System.Drawing.Color.Firebrick
        Me.TextBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TextBox1.Font = New System.Drawing.Font("Microsoft Sans Serif", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox1.Location = New System.Drawing.Point(379, 54)
        Me.TextBox1.Name = "TextBox1"
        Me.TextBox1.Size = New System.Drawing.Size(325, 38)
        Me.TextBox1.TabIndex = 8
        Me.TextBox1.Text = "ELIMINAR LOS DATOS"
        '
        'Eliminar
        '
        Me.Eliminar.BackColor = System.Drawing.Color.Firebrick
        Me.Eliminar.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Eliminar.Location = New System.Drawing.Point(482, 611)
        Me.Eliminar.Name = "Eliminar"
        Me.Eliminar.Size = New System.Drawing.Size(92, 48)
        Me.Eliminar.TabIndex = 9
        Me.Eliminar.Text = "Eliminar"
        Me.Eliminar.UseVisualStyleBackColor = False
        '
        'Salir
        '
        Me.Salir.BackColor = System.Drawing.Color.Firebrick
        Me.Salir.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold)
        Me.Salir.Location = New System.Drawing.Point(663, 611)
        Me.Salir.Name = "Salir"
        Me.Salir.Size = New System.Drawing.Size(91, 48)
        Me.Salir.TabIndex = 13
        Me.Salir.Text = "Salir"
        Me.Salir.UseVisualStyleBackColor = False
        '
        'DataGridView1
        '
        Me.DataGridView1.AllowUserToOrderColumns = True
        Me.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridView1.Location = New System.Drawing.Point(12, 110)
        Me.DataGridView1.Name = "DataGridView1"
        Me.DataGridView1.Size = New System.Drawing.Size(1145, 474)
        Me.DataGridView1.TabIndex = 14
        '
        'MenuStrip1
        '
        Me.MenuStrip1.BackgroundImage = CType(resources.GetObject("MenuStrip1.BackgroundImage"), System.Drawing.Image)
        Me.MenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.MENUToolStripMenuItem})
        Me.MenuStrip1.Location = New System.Drawing.Point(0, 0)
        Me.MenuStrip1.Name = "MenuStrip1"
        Me.MenuStrip1.Size = New System.Drawing.Size(1211, 28)
        Me.MenuStrip1.TabIndex = 15
        Me.MenuStrip1.Text = "MenuStrip1"
        '
        'MENUToolStripMenuItem
        '
        Me.MENUToolStripMenuItem.BackColor = System.Drawing.Color.Firebrick
        Me.MENUToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.AGREGARDATOSToolStripMenuItem, Me.ACTUALIZARDATOSToolStripMenuItem, Me.INFORMACIONPROGRAMAToolStripMenuItem})
        Me.MENUToolStripMenuItem.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold)
        Me.MENUToolStripMenuItem.Name = "MENUToolStripMenuItem"
        Me.MENUToolStripMenuItem.Size = New System.Drawing.Size(72, 24)
        Me.MENUToolStripMenuItem.Text = "MENU"
        '
        'AGREGARDATOSToolStripMenuItem
        '
        Me.AGREGARDATOSToolStripMenuItem.BackColor = System.Drawing.Color.CadetBlue
        Me.AGREGARDATOSToolStripMenuItem.Name = "AGREGARDATOSToolStripMenuItem"
        Me.AGREGARDATOSToolStripMenuItem.Size = New System.Drawing.Size(309, 24)
        Me.AGREGARDATOSToolStripMenuItem.Text = "AGREGAR DATOS"
        '
        'ACTUALIZARDATOSToolStripMenuItem
        '
        Me.ACTUALIZARDATOSToolStripMenuItem.BackColor = System.Drawing.Color.LightSkyBlue
        Me.ACTUALIZARDATOSToolStripMenuItem.Name = "ACTUALIZARDATOSToolStripMenuItem"
        Me.ACTUALIZARDATOSToolStripMenuItem.Size = New System.Drawing.Size(309, 24)
        Me.ACTUALIZARDATOSToolStripMenuItem.Text = "ACTUALIZAR DATOS"
        '
        'INFORMACIONPROGRAMAToolStripMenuItem
        '
        Me.INFORMACIONPROGRAMAToolStripMenuItem.BackColor = System.Drawing.SystemColors.Highlight
        Me.INFORMACIONPROGRAMAToolStripMenuItem.Name = "INFORMACIONPROGRAMAToolStripMenuItem"
        Me.INFORMACIONPROGRAMAToolStripMenuItem.Size = New System.Drawing.Size(309, 24)
        Me.INFORMACIONPROGRAMAToolStripMenuItem.Text = "INFORMACION PROGRAMA"
        '
        'Buscar
        '
        Me.Buscar.BackColor = System.Drawing.Color.Firebrick
        Me.Buscar.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Buscar.Location = New System.Drawing.Point(305, 611)
        Me.Buscar.Name = "Buscar"
        Me.Buscar.Size = New System.Drawing.Size(92, 48)
        Me.Buscar.TabIndex = 16
        Me.Buscar.Text = "Buscar"
        Me.Buscar.UseVisualStyleBackColor = False
        '
        'Form4
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1211, 679)
        Me.Controls.Add(Me.Buscar)
        Me.Controls.Add(Me.DataGridView1)
        Me.Controls.Add(Me.Salir)
        Me.Controls.Add(Me.Eliminar)
        Me.Controls.Add(Me.TextBox1)
        Me.Controls.Add(Me.MenuStrip1)
        Me.Controls.Add(Me.PictureBox1)
        Me.MainMenuStrip = Me.MenuStrip1
        Me.Name = "Form4"
        Me.Text = "Form4"
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.MenuStrip1.ResumeLayout(False)
        Me.MenuStrip1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents Eliminar As Button
    Friend WithEvents Salir As Button
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents MENUToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents AGREGARDATOSToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ACTUALIZARDATOSToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents INFORMACIONPROGRAMAToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents Buscar As Button
End Class
