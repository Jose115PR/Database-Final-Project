'Nombre_del_estdinte:Jose-G.-Hernandez-Roman
'Numero-estudiantil:Y00594285
'Nombre_de_clase:COMP4400.SYSTEMS DEVELOPMENT N IMPLEMEN
'Awilda Morales Gomez
'Utilima actualizacion:11/06/2024 

' Tambien he utilizado algunas funciones en tutorialspoint.com tambien sqlservertutorial.net una pagina para APRENDER


' permite acceder a las clases y funcionalidades necesarias para interactuar con bases de datos de
' SQL Server en la aplicación de Visual Basic.NET.
Imports System.Data.SqlClient
Imports System.Data
Imports Mysqlx
Imports System.Windows.Forms.VisualStyles.VisualStyleElement
Imports System.Globalization

' Aqui hice Copy and Paste con Form2
Public Class Form4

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

    Private Sub btnEliminar_Click(sender As Object, e As EventArgs) Handles Eliminar.Click
        ' Sale el mensaje 
        Dim numeroIdentificacion As String = InputBox("Ingrese el número de identificación del cliente que desea eliminar:", "Eliminar Cliente")

        'Sale mensaje
        If String.IsNullOrWhiteSpace(numeroIdentificacion) Then
            MessageBox.Show("Debe ingresar un número de identificación válido.")
            Return
        End If

        ' La confirmación del usuario Mensaje
        Dim confirmacion As DialogResult = MessageBox.Show("¿Está seguro de que desea eliminar el cliente con número de identificación " & numeroIdentificacion & "?", "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        ' Verificar si el usuario confirmó la eliminación
        If confirmacion = DialogResult.Yes Then
            Using connection As New SqlConnection(connectionString)
                connection.Open()

                Dim command As New SqlCommand("DELETE FROM dbo.Clientes WHERE NumeroIdentificacion = @NumeroIdentificacion", connection)

                ' Los Parámetros de la consulta del SQL
                command.Parameters.AddWithValue("@NumeroIdentificacion", numeroIdentificacion)

                ' Ejecutar la consulta del SQL
                Dim rowsAffected As Integer = command.ExecuteNonQuery()

                ' Le notifica el usuario si elimino el cliente con exito o no
                If rowsAffected > 0 Then
                    MessageBox.Show("Cliente eliminado con éxito.")
                Else
                    MessageBox.Show("No se encontró ningún cliente con ese número de identificación.")
                End If

                ' Actualizar la tabla de los clientes
                LoadClientes()
            End Using
        End If
    End Sub


    ' Cierra el programa
    Private Sub Salir_Click(sender As Object, e As EventArgs) Handles Salir.Click
        Me.Close()
    End Sub

    ' Hice Copy and Paste con el Form2
    Private Sub Buscar_Click(sender As Object, e As EventArgs) Handles Buscar.Click
        ' Solicitar el número de ID para buscar
        Dim numeroIdentificacionIngresado As String = InputBox("Por favor, ingrese un ID para buscar.", "Buscar Cliente")

        ' Verificar si el usuario ingresó del número de ID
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
                ' Si existe el cliente
                MessageBox.Show("El cliente existe.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information)
                BindDataToDataGridView(dataTable)
            Else
                ' Pero si no existe el cliente
                MessageBox.Show("El cliente no existe.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        End Using
    End Sub


    ' Copy and Paste el MenuStrip
    Private Sub AGREGARDATOSToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles AGREGARDATOSToolStripMenuItem.Click
        Form2.Show()
    End Sub

    Private Sub ACTUALIZARDATOSToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ACTUALIZARDATOSToolStripMenuItem.Click
        Form3.Show()
    End Sub

    Private Sub INFORMACIONPROGRAMAToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles INFORMACIONPROGRAMAToolStripMenuItem.Click
        AboutBox1.Show()
    End Sub
End Class