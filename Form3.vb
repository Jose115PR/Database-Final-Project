'Nombre_del_estdinte:Jose-G.-Hernandez-Roman
'Numero-estudiantil:Y00594285
'Nombre_de_clase:COMP4400.SYSTEMS DEVELOPMENT N IMPLEMEN
'Awilda Morales Gomez
'Utilima actualizacion:11/06/2024 

' Tambien he utilizado algunas funciones en tutorialspoint.com una pagina para APRENDER

' permite acceder a las clases y funcionalidades necesarias para interactuar con bases de datos de
' SQL Server en la aplicación de Visual Basic.NET.
Imports System.Data.SqlClient
Imports System.Data
Imports Mysqlx
Imports System.Windows.Forms.VisualStyles.VisualStyleElement
Imports System.Globalization

Public Class Form3

    ' Aqui hice Copy and Paste con Form2
    Private Const connectionString As String = "Data Source=(local);Initial Catalog=UserDatabase;Integrated Security=True"

    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadClientes()
    End Sub

    Private Sub LoadClientes()
        Dim dataTable As DataTable = LoadClientesData()
        BindDataToDataGridView(dataTable)
    End Sub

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

    Private Sub BindDataToDataGridView(dataTable As DataTable)
        DataGridView1.DataSource = dataTable
        DataGridView1.AutoGenerateColumns = True
        DataGridView1.Refresh()
    End Sub

    Private Sub btnActualizar_Click(sender As Object, e As EventArgs) Handles Actualizar.Click
        ' Solicitar al usuario que ingrese el número de identificación del cliente a actualizar
        Dim numeroIdentificacion As String = InputBox("Ingrese el número de identificación del cliente a actualizar:", "Actualizar Cliente")

        ' Verificar si se ingresó un número de identificación
        If String.IsNullOrWhiteSpace(numeroIdentificacion) Then
            MessageBox.Show("Debe ingresar un número de identificación válido.")
            Return
        End If

        Using connection As New SqlConnection(connectionString)
            connection.Open()

            Dim command As New SqlCommand("UPDATE dbo.Clientes SET " &
                             "ApellidoPaterno = @ApellidoPaterno, ApellidoMaterno = @ApellidoMaterno, NombreInicial = @NombreInicial, " &
                             "DireccionFisica = @DireccionFisica, DireccionPostal = @DireccionPostal, Pueblo = @Pueblo, ZipCode = @ZipCode " &
                             "WHERE NumeroIdentificacion = @NumeroIdentificacion", connection)

            ' Parámetros de la consulta SQL
            command.Parameters.AddWithValue("@NumeroIdentificacion", numeroIdentificacion)
            command.Parameters.AddWithValue("@ApellidoPaterno", apellidoPaterno.Text)
            command.Parameters.AddWithValue("@ApellidoMaterno", apellidoMaterno.Text)
            command.Parameters.AddWithValue("@NombreInicial", nombreInicial.Text)
            command.Parameters.AddWithValue("@DireccionFisica", direccionFisica.Text)
            command.Parameters.AddWithValue("@DireccionPostal", direccionPostal.Text)
            command.Parameters.AddWithValue("@Pueblo", pueblo.Text)
            command.Parameters.AddWithValue("@ZipCode", zipCode.Text)

            ' Ejecutar la consulta del SQL
            Dim rowsAffected As Integer = command.ExecuteNonQuery()

            ' Verificar si se actualizó algún  de los cliente
            If rowsAffected > 0 Then
                MessageBox.Show("Cliente actualizado con éxito.")
            Else
                MessageBox.Show("No se pudo actualizar el cliente.")
            End If

            ' Actualizar la tabla de los clientes
            LoadClientes()
        End Using
    End Sub


    'Aqui hice copy and Paste del los MenuStrip
    Private Sub AGREGARDATOSToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles AGREGARDATOSToolStripMenuItem.Click
        Form2.Show()
    End Sub

    'Aqui hice copy and Paste del los MenuStrip
    Private Sub INORMACIONPROGRAMAToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles INORMACIONPROGRAMAToolStripMenuItem.Click
        AboutBox1.Show()
    End Sub

    'Cierra el programa
    Private Sub Salir_Click(sender As Object, e As EventArgs) Handles Salir.Click
        Me.Close()
    End Sub

    'Aqui hice copy and Paste del los MenuStrip
    Private Sub ELIMINARDATOSToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ELIMINARDATOSToolStripMenuItem.Click
        Form4.Show()
    End Sub

    ' aqui hice Copy and Paste con el anterion Form2
    Private Sub Buscar_Click(sender As Object, e As EventArgs) Handles Buscar.Click
        ' Solicitar el número de ID a para buscar
        Dim numeroIdentificacionIngresado As String = InputBox("Por favor, ingrese un ID para buscar.", "Buscar Cliente")

        ' Verificar si el usuario ingresó  del número de ID
        If String.IsNullOrEmpty(numeroIdentificacionIngresado) Then
            MessageBox.Show("Por favor, ingrese un ID para buscar.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Buscar el cliente por el número de ID ingresado
        Using connection As New SqlConnection(connectionString)
            connection.Open()

            Dim command As New SqlCommand("SELECT * FROM dbo.Clientes WHERE NumeroIdentificacion = @NumeroIdentificacion", connection)
            command.Parameters.AddWithValue("@NumeroIdentificacion", numeroIdentificacionIngresado)

            Dim dataTable As New DataTable()
            Using reader As SqlDataReader = command.ExecuteReader()
                dataTable.Load(reader)
            End Using

            If dataTable.Rows.Count > 0 Then
                'Si existe el cliente
                MessageBox.Show("El cliente existe.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information)
                BindDataToDataGridView(dataTable)
            Else
                ' Pero si no existe el cliente
                MessageBox.Show("El cliente no existe.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        End Using
    End Sub

    Private Sub MENUToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles MENUToolStripMenuItem.Click

    End Sub
End Class