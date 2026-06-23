'Nombre_del_estdinte:Jose-G.-Hernandez-Roman
'Numero-estudiantil:Y00594285
'Nombre_de_clase:COMP4400.SYSTEMS DEVELOPMENT N IMPLEMEN
'Awilda Morales Gomez
'Utilima actualizacion:11/06/2024 

' Tambien he utilizado algunas funciones en tutorialspoint.com una pagina para APRENDER

' permite acceder a las clases y funcionalidades necesarias para interactuar con bases de datos de
' SQL Server en la aplicación de Visual Basic.NET
Imports System.Data.SqlClient
Imports System.Data
Imports Mysqlx
Imports System.Windows.Forms.VisualStyles.VisualStyleElement
Imports System.Globalization

Public Class Form2

    ' Aqui se conecta con la base de dato SQL Microsoft
    Private Const connectionString As String = "Data Source=(local);Initial Catalog=UserDatabase;Integrated Security=True"

    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadClientes()
    End Sub

    Private Sub LoadClientes()
        Dim dataTable As DataTable = LoadClientesData()
        BindDataToDataGridView(dataTable)
    End Sub

    ' Aqui se conecta a la segunda tabla que esta en la base de dato de SQL
    Private Function LoadClientesData() As DataTable
        Dim dataTable As New DataTable()

        Using connection As New SqlConnection(connectionString)
            connection.Open()

            Dim command As New SqlCommand("SELECT * FROM dbo.Clientes", connection)
            Using reader As SqlDataReader = command.ExecuteReader()
                dataTable.Load(reader)
            End Using
        End Using

        Return dataTable
    End Function

    ' Para ver la tabla en Visual Studi VB.NET
    Private Sub BindDataToDataGridView(dataTable As DataTable)
        DataGridView1.DataSource = dataTable
        DataGridView1.AutoGenerateColumns = True
        DataGridView1.Refresh()
    End Sub

    ' Agrega todo los detalles a la tabla de datos especifico y donde va
    Private Sub btnAgregar_Click(sender As Object, e As EventArgs) Handles Agregar.Click
        Using connection As New SqlConnection(connectionString)
            connection.Open()

            Dim command As New SqlCommand("INSERT INTO dbo.Clientes (NumeroIdentificacion, ApellidoPaterno, ApellidoMaterno, NombreInicial, DireccionFisica, DireccionPostal, Pueblo, ZipCode, FechaNacimiento, NumeroCelular, Email) " &
                                     "VALUES (@NumeroIdentificacion, @ApellidoPaterno, @ApellidoMaterno, @NombreInicial, @DireccionFisica, @DireccionPostal, @Pueblo, @ZipCode, @FechaNacimiento, @NumeroCelular, @Email)", connection)

            ' Parámetros de la consulta SQL
            command.Parameters.AddWithValue("@NumeroIdentificacion", numeroIdentificacion.Text)
            command.Parameters.AddWithValue("@ApellidoPaterno", apellidoPaterno.Text)
            command.Parameters.AddWithValue("@ApellidoMaterno", apellidoMaterno.Text)
            command.Parameters.AddWithValue("@NombreInicial", nombreInicial.Text)
            command.Parameters.AddWithValue("@DireccionFisica", direccionFisica.Text)
            command.Parameters.AddWithValue("@DireccionPostal", direccionPostal.Text)
            command.Parameters.AddWithValue("@Pueblo", pueblo.Text)
            command.Parameters.AddWithValue("@ZipCode", zipCode.Text)

            ' En la parte de la fecha lo tiene que ingre sar haci o no lo valida
            Dim fechaNacimiento As DateTime
            If DateTime.TryParseExact(textboxFechaNacimiento.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, fechaNacimiento) Then
                command.Parameters.AddWithValue("@FechaNacimiento", fechaNacimiento.ToString("yyyy-MM-dd"))
            Else
                MessageBox.Show("Fecha de nacimiento no válida.")
                Return
            End If

            ' Aqui se me olvido implementarlo y lo puse aqui XD
            command.Parameters.AddWithValue("@NumeroCelular", numeroCelular.Text)
            command.Parameters.AddWithValue("@Email", email.Text)

            command.ExecuteNonQuery()

            LoadClientes()
        End Using
    End Sub


    Private Sub Buscar_Click(sender As Object, e As EventArgs) Handles Buscar.Click
        ' Solicitar el número de ID para buscar
        Dim numeroIdentificacionIngresado As String = InputBox("Por favor, ingrese un ID para buscar.", "Buscar Cliente")

        ' Verificar si el usuario ingresó del número de ID
        If String.IsNullOrEmpty(numeroIdentificacionIngresado) Then
            MessageBox.Show("Por favor, ingrese un ID para buscar.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Buscar el usuario por el número de ID ingresado
        Using connection As New SqlConnection(connectionString)
            connection.Open()

            Dim command As New SqlCommand("SELECT * FROM dbo.Clientes WHERE NumeroIdentificacion = @NumeroIdentificacion", connection)
            command.Parameters.AddWithValue("@NumeroIdentificacion", numeroIdentificacionIngresado)

            Dim dataTable As New DataTable()
            Using reader As SqlDataReader = command.ExecuteReader()
                dataTable.Load(reader)
            End Using

            If dataTable.Rows.Count > 0 Then
                ' Si existe el Cliente
                MessageBox.Show("El cliente existe.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information)
                BindDataToDataGridView(dataTable)
            Else
                ' Pero si no existe el cliente
                MessageBox.Show("El cliente no existe.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        End Using
    End Sub

    ' MenuStrip que lo lleva a diferentes Form y About
    Private Sub ACTUALIZARDATOSToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ACTUALIZARDATOSToolStripMenuItem.Click
        Form3.Show()
    End Sub

    ' MenuStrip que lo lleva a diferentes Form y About
    Private Sub INFORMACIONPROGRAMAToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles INFORMACIONPROGRAMAToolStripMenuItem.Click
        AboutBox1.Show()
    End Sub

    ' Cierra el programa
    Private Sub Salir_Click(sender As Object, e As EventArgs) Handles Salir.Click
        Me.Close()
    End Sub

    ' MenuStrip que lo lleva a diferentes Form y About
    Private Sub BORRADATOSToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles BORRADATOSToolStripMenuItem.Click
        Form4.Show()
    End Sub

    Private Sub MENUToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles MENUToolStripMenuItem.Click

    End Sub
End Class
