'Nombre_del_estdinte:Jose-G.-Hernandez-Roman
'Numero-estudiantil:Y00594285
'Nombre_de_clase:COMP4400.SYSTEMS DEVELOPMENT N IMPLEMEN
'Awilda Morales Gomez
'Utilima actualizacion:11/06/2024 

' Tambien he utilizado algunas funciones en tutorialspoint.com una pagina para APRENDER

' permite acceder a las clases y funcionalidades necesarias para interactuar con bases de datos de
' SQL Server en la aplicación de Visual Basic.NET.
Imports System.Data.SqlClient

Public Class Form1

    'Se conecta con la base de dato SQL Microsoft
    Private Const connectionString As String = "Data Source=(local);Initial Catalog=UserDatabase;Integrated Security=True"

    ' Aqui compreba el usuario y el password para abrir Form2
    Private Sub Entrar_Click(sender As Object, e As EventArgs) Handles Entrar.Click
        Dim username As String = Me.Usuario.Text.Trim()
        Dim password As String = Contrasena.Text.Trim()

        ' Valida sin la contrasena y la contrasena es valido y abre Form2.
        If ValidateUser(username, password) Then
            MsgBox("Ha podido acceder con éxito")
            Form2.Show()
        Else
            'Pero si no es corectos los datos sale este mensaje
            MessageBox.Show("El Usuario o la contraseña son incorrectos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub

    ' Valida deste la base de dato en SQL para validar el usuario y la contrasena.
    Private Function ValidateUser(username As String, password As String) As Boolean
        Dim isValid As Boolean = False

        Using connection As New SqlConnection(connectionString)
            connection.Open()

            Dim command As New SqlCommand("SELECT COUNT(*) FROM Users WHERE Username = @Username AND Password = @Password", connection)
            command.Parameters.AddWithValue("@Username", username)
            command.Parameters.AddWithValue("@Password", password)

            Dim count As Integer = Convert.ToInt32(command.ExecuteScalar())

            isValid = count > 0
        End Using

        Return isValid
    End Function

    ' Boton de salida. Cierra el programa
    Private Sub btnSalir_Click(sender As Object, e As EventArgs) Handles Salir.Click
        Me.Close()
    End Sub

    ' Cadavez que el Usuario presione con el boton Nuevo Cuenta crea un usuario y la contrasena 
    Private Sub CreateUser_Click(sender As Object, e As EventArgs) Handles CreateUser.Click
        Dim username As String = Usuario.Text.Trim()
        Dim password As String = Contrasena.Text.Trim()

        ' Sale un mensaje para dejar saber al Usuario que se creo el Usuario con exito
        If Not String.IsNullOrEmpty(username) AndAlso Not String.IsNullOrEmpty(password) Then
            CreateUserInDatabase(username, password)
            MessageBox.Show("El usuario ha sido creado con éxito")
        Else
            ' Pero si sale algo mal sale un mensaje para dejar saber al Usuario
            MessageBox.Show("Por favor, ingrese un usuario y contraseña válidos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub

    ' Aqui guarda el Nuevo usuario y contrasena en la tabla de la base de dato
    Private Sub CreateUserInDatabase(username As String, password As String)
        Using connection As New SqlConnection(connectionString)
            connection.Open()

            Dim command As New SqlCommand("INSERT INTO Users (Username, Password) VALUES (@Username, @Password)", connection)
            command.Parameters.AddWithValue("@Username", username)
            command.Parameters.AddWithValue("@Password", password)

            command.ExecuteNonQuery()
        End Using
    End Sub

    ' Aqui actualiza el usuario y la contrasena
    Private Sub UpdateUser_Click(sender As Object, e As EventArgs) Handles UpdateUser.Click
        Dim username As String = Usuario.Text.Trim()
        Dim password As String = Contrasena.Text.Trim()

        ' Sale un mensaje para dejar saber al Usuario que se actualizo con exito
        If Not String.IsNullOrEmpty(username) AndAlso Not String.IsNullOrEmpty(password) Then
            UpdateUserInDatabase(username, password)
            MessageBox.Show("El usuario ha sido actualizado con éxito")
        Else
            ' Pero si sale algo mal sale un mensaje para dejar saber al Usuario
            MessageBox.Show("Por favor, ingrese un usuario y contraseña válidos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub

    ' Aqui compreba si existe el usuario para actualizar
    Private Sub UpdateUserInDatabase(username As String, password As String)
        Using connection As New SqlConnection(connectionString)
            connection.Open()

            ' Para comprobar con detalle para actualizar los datos
            Using transaction As SqlTransaction = connection.BeginTransaction()
                Try
                    ' Valida si el usuario si existe
                    Dim userExistsCommand As New SqlCommand("SELECT COUNT(*) FROM Users WHERE Username = @Username", connection, transaction)
                    userExistsCommand.Parameters.AddWithValue("@Username", username)
                    Dim userExists As Integer = Convert.ToInt32(userExistsCommand.ExecuteScalar())

                    ' Si no existe sale el mensaje
                    If userExists = 0 Then
                        Throw New Exception("Usuario no existe")
                    End If

                    ' Actualiza el Usuario y la Contrasena con exito
                    Dim updateCommand As New SqlCommand("UPDATE Users SET Password = @Password WHERE Username = @Username", connection, transaction)
                    updateCommand.Parameters.AddWithValue("@Username", username)
                    updateCommand.Parameters.AddWithValue("@Password", password)

                    updateCommand.ExecuteNonQuery()

                    transaction.Commit()
                Catch ex As Exception
                    transaction.Rollback()
                    Throw
                End Try
            End Using
        End Using
    End Sub

    Private Sub Usuario_TextChanged(sender As Object, e As EventArgs) Handles Usuario.TextChanged

    End Sub
End Class