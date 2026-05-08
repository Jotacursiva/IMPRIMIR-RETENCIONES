Imports System.Data.SqlClient
Imports System.Runtime.InteropServices.ComTypes

Public Class CLASE_CONEXIONES
    Public Shared Function CONEXION_BASE_DATOS(CONEXIONES As String) As Tuple(Of String, String, String)
        'EN ESTA PARTE SE CARGARA LA CONEXION DE LA BASE DE DATOS DEPENDIENDO DEL NUMERO ESCOGIDO.
        Dim SETUP As String = Application.StartupPath & CONEXIONES
        Dim HOST As String = ""
        Dim DATA As String = ""
        Dim USER As String = ""
        Dim LK(22) As String
        Dim NUMERO_EMPRESA As Integer = 0
        Using APERTURA As New System.IO.StreamReader(SETUP, False)
            For CONTADOR = 1 To 1
                LK(CONTADOR) = APERTURA.ReadLine
                Select Case CONTADOR
                    Case Is = 1
                        NUMERO_EMPRESA = Mid(LK(CONTADOR), 17)
                End Select
            Next
        End Using
        Select Case NUMERO_EMPRESA
            Case Is = 1
                Using DATOS As New System.IO.StreamReader(SETUP, False)
                    For CONTADOR = 1 To 22
                        LK(CONTADOR) = DATOS.ReadLine
                        Select Case CONTADOR
                            Case Is = 3
                                HOST = Mid(LK(CONTADOR), 10)
                            Case Is = 4
                                DATA = Mid(LK(CONTADOR), 23)
                            Case Is = 5
                                USER = Mid(LK(CONTADOR), 18)
                        End Select
                    Next
                End Using
            Case Is = 2
                Using DATOS As New System.IO.StreamReader(SETUP, False)
                    For CONTADOR = 1 To 22
                        LK(CONTADOR) = DATOS.ReadLine
                        Select Case CONTADOR
                            Case Is = 10
                                HOST = Mid(LK(CONTADOR), 10)
                            Case Is = 11
                                DATA = Mid(LK(CONTADOR), 23)
                            Case Is = 12
                                USER = Mid(LK(CONTADOR), 18)
                        End Select
                    Next
                End Using
            Case Is = 3
                Using DATOS As New System.IO.StreamReader(SETUP, False)
                    For CONTADOR = 1 To 22
                        LK(CONTADOR) = DATOS.ReadLine
                        Select Case CONTADOR
                            Case Is = 17
                                HOST = Mid(LK(CONTADOR), 10)
                            Case Is = 18
                                DATA = Mid(LK(CONTADOR), 23)
                            Case Is = 19
                                USER = Mid(LK(CONTADOR), 18)
                        End Select
                    Next
                End Using
        End Select
        Return Tuple.Create(HOST, DATA, USER)
    End Function
    Public Shared Function CONEXION_STELLAR(CONEXIONES As String) As Tuple(Of String, String, String)
        Dim SETUP As String = Application.StartupPath & CONEXIONES
        Dim SERVIDOR As String = ""
        Dim INICIAL_CATALOGO As String = ""
        Dim USERNAME As String = ""
        Dim LK(3) As String
        Using APERTURA As New System.IO.StreamReader(SETUP, False)
            For CONTADOR = 1 To 3
                LK(CONTADOR) = APERTURA.ReadLine
                Select Case CONTADOR
                    Case 1
                        SERVIDOR = Mid(LK(CONTADOR), 24)
                    Case 2
                        INICIAL_CATALOGO = Mid(LK(CONTADOR), 15)
                    Case 3
                        USERNAME = Mid(LK(CONTADOR), 6)
                End Select
            Next
        End Using
        Return Tuple.Create(SERVIDOR, INICIAL_CATALOGO, USERNAME)
    End Function

End Class
