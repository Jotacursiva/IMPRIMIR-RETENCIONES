Imports System.Data.SqlClient

Public Class UF_INICIAL
    Private RESULTADO_CONEXIONES As Tuple(Of String, String, String) = CLASE_CONEXIONES.CONEXION_BASE_DATOS(CONEXIONES.CONEXIONES)
    Private HOST As String = "SERVERCANASTO\SERVERCANASTO"
    Private DATA As String = "VAD10"
    Private USER As String = "zYabzfKI"
    Private Contraseña As String = "*2+8Zo364U"
    Private RESULTADO_CONECTAR As Tuple(Of String, String, String) = CLASE_CONEXIONES.CONEXION_STELLAR(CONEXION_DATOS)
    Private BUILDERSQL As New SqlConnectionStringBuilder With {
        .DataSource = HOST, .InitialCatalog = DATA, .UserID = USER, .Password = Contraseña}
    Private DATASOURCER As String = RESULTADO_CONECTAR.Item1
    Private INICIAL As String = RESULTADO_CONECTAR.Item2
    Private USUARIO As String = RESULTADO_CONECTAR.Item3
    Private SQLBUILDER As New SqlConnectionStringBuilder With {.DataSource = DATASOURCER, .InitialCatalog = INICIAL, .UserID = USUARIO}
    Private Sub UF_INICIAL_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'EN ESTA PARTE SE CARGARAN TODOS LOS PROCEDIMIENTOS PARA INICIAR.
        DATA_PRINCIPAL.Rows.Clear()
        DATA_PRINCIPAL.Rows.Add()
        RB_DOCUMENTO.Checked = False
        RB_PROVEEDOR.Checked = True
        TB_BUSQUEDA.Text = "%"
        TB_BUSQUEDA.Focus()
        'BUSCAMOS EL NUMERO DE EMPRESA
        Dim CLASE_EJECUTAR As New CLASE_EJECUTAR_RETENCION
        Dim RESULTADO As Tuple(Of String, String, String, Integer, String) = CLASE_EJECUTAR.EXTRAER_DATOS_EMPRESAS(CONEXIONES.CONEXIONES)
        Dim NUMERO_EMPRESA As Integer = RESULTADO.Item4
        Select Case NUMERO_EMPRESA
            Case Is = 1
                LB_EMPRESA.Text = "EMPRESA: IMPORGARVI, C.A"
            Case Is = 2
                LB_EMPRESA.Text = "EMPRESA: EL CANASTO, C.A"
            Case Is = 3
                LB_EMPRESA.Text = "EMPRESA: EL PATIECITO, C.A"
        End Select

    End Sub

    Private Sub TB_BUSQUEDA_TextChanged(sender As Object, e As EventArgs) Handles TB_BUSQUEDA.TextChanged

    End Sub

    Private Sub TB_BUSQUEDA_KeyDown(sender As Object, e As KeyEventArgs) Handles TB_BUSQUEDA.KeyDown
        If e.KeyCode = Keys.Enter Then
            'EJECUTAMOS EL CODIGO DE BUSQUEDA
            BUSQUEDA()
        End If


    End Sub

    Private Sub BUSQUEDA()
        'EN ESTA PARTE LLENAMOS LA TABLA CON LA INFORMACION DE LA BASE DE DATOS DEPENDIENDO DEL BUSCADOR ACTIVO
        If RB_PROVEEDOR.Checked = True Then
            BUSQUEDA_PROVEEDOR()
        ElseIf RB_DOCUMENTO.Checked = True Then
            BUSQUEDA_DOCUMENTO()
        End If
    End Sub

    Private Sub BUSQUEDA_PROVEEDOR()
        'LIMPIAMOS LA BASE DE DATOS
        DATA_PRINCIPAL.Rows.Clear()
        Dim PROVEEDOR As String = TB_BUSQUEDA.Text 'SIRVE PARA BUSCAR AL PROVEEDOR
        'NOS CONECTAMOS A LA BASE DE DATOS.
        Dim CLASE_INICIAL As New CLASE_INICIAL
        Using CONN As New SqlConnection(BUILDERSQL.ConnectionString)
            CONN.Open()
            'BUSCAMOS LOS DATOS EN LA BASE DE DATOS
            CLASE_INICIAL.PROCEDIMIENTO_BUSCAR_RETENCIONES_PROVEEDOR(CONN, PROVEEDOR)
            'CERRAMOS LA CONEXION
            CONN.Close()
        End Using
    End Sub
    Private Sub BUSQUEDA_DOCUMENTO()
        'LIMPIAMOS LA BASE DE DATOS
        DATA_PRINCIPAL.Rows.Clear()
        Dim DOCUMENTO As String = TB_BUSQUEDA.Text 'PARA BUSCAR POR DOCUMENTO
        Using CONN As New SqlConnection(BUILDERSQL.ConnectionString)
            CONN.Open()
            'BUSCAMOS LOS DATOS EN LA BASE DE DATOS.
            Dim CLASE_INICIAL As New CLASE_INICIAL
            CLASE_INICIAL.PROCEDIMIENTO_BUSCAR_RETENCION_DOCUMENTO(CONN, DOCUMENTO)
            'CERRAMOS LA CONEXION.
            CONN.Close()
        End Using
    End Sub





    Private Sub DATA_PRINCIPAL_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DATA_PRINCIPAL.CellContentClick

    End Sub



    Private Sub EJECUTAR_RETENCION()
        'ESTE CODIGO SIRVE PARA PODER IMPRIMIR LOS COMPROBANTES DE RETENCION DE IVA O RETENCIONES EN GENERAL.
        'GUARDAMOS LOS DATOS EN LAS VARIABLES.
        'NUEVA ACTUALIZACON, AHORA VA COMPROBAR EN EL SISTEMA SI EN ESE COMPROBANTE EXISTIO UNA MODIFICACION. DE SER ASI LANZARA UNA ALERTA ANTES DE CONTINUAR.
        Dim MODIFICACION As Integer = 0
        Dim FECHA As Date = DATA_PRINCIPAL.CurrentRow.Cells("FECHA").Value
        Dim CORRELATIVO As String = DATA_PRINCIPAL.CurrentRow.Cells("CORRELATIVO").Value
        Dim DOCUMENTO As String = DATA_PRINCIPAL.CurrentRow.Cells("DOCUMENTO").Value
        Dim PROVEEDOR As String = DATA_PRINCIPAL.CurrentRow.Cells("PROVEEDOR").Value
        Dim RETENCION As String = DATA_PRINCIPAL.CurrentRow.Cells("RETENCION").Value
        Dim TIPO As String = DATA_PRINCIPAL.CurrentRow.Cells("TIPO").Value
        Dim N_CAMPO As String = DATA_PRINCIPAL.CurrentRow.Cells("N_CAMPO").Value
        Dim CODIGO_PROVEEDOR As String = ""
        If PROVEEDOR = "" Then Exit Sub
        'ESTABLECEMOS CONEXION A LA BASE DE DATOS.
        Dim CLASE_EJECUTAR_RETENCION As New CLASE_EJECUTAR_RETENCION
        Using CONN As New SqlConnection(BUILDERSQL.ConnectionString)
            CONN.Open()
            'EN ESTA PARTE BUSCAMOS EL CODIGO DEL PROVEEDOR EN EL SISTEMA STELLAR.
            CODIGO_PROVEEDOR = CLASE_EJECUTAR_RETENCION.PROCEDIMIENTO_BUSCAR_CODIGO_PROVEEDOR_SISTEMA(CONN, PROVEEDOR)
            'EN ESTA PARTE VAMOS A COMPROBAR EN EL SISTEMA SI EXISTE LA MODIFICACION.
            Using CINN As New SqlConnection(SQLBUILDER.ConnectionString)
                CINN.Open()
                MODIFICACION = CLASE_EJECUTAR_RETENCION.PROCEDIMIENTO_BUSCAR_MODIFICACION_SISTEMA(CINN, DOCUMENTO, CORRELATIVO)
                'If MODIFICACION = 1 Then
                '    Select Case MsgBox("El documento ya fue modificado, ¿Deseas volverlo a generar?", vbYesNo, "Información")
                '        Case vbNo
                '            Return
                '    End Select
                'Else
                '    MODIFICACION = 0
                'End If
                'CINN.Close()
            End Using
            UF_RETENCION.PROCEDIMIENTO_CARGAR_REPORTE(CONN, N_CAMPO, CODIGO_PROVEEDOR, RETENCION, MODIFICACION)
            'UNA VEZ RECOLECTADO EL CODIGO DEL PROVEEDOR, BUSCAMOS LOS DEMAS DATOS QUE SERAN UTILIZADOS PARA PARAMETRIZAR EL COMPROBANTE DE RETENCION
            CONN.Close()
        End Using

    End Sub

    Private Sub DATA_PRINCIPAL_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles DATA_PRINCIPAL.CellDoubleClick
        EJECUTAR_RETENCION()
    End Sub

    Private Sub DATA_PRINCIPAL_KeyDown(sender As Object, e As KeyEventArgs) Handles DATA_PRINCIPAL.KeyDown
        If e.KeyCode = Keys.Enter Then
            EJECUTAR_RETENCION()
        End If
    End Sub

    Private Sub RB_DOCUMENTO_CheckedChanged(sender As Object, e As EventArgs) Handles RB_DOCUMENTO.CheckedChanged
        RESETEAR_TEXTBOX()
    End Sub

    Private Sub RESETEAR_TEXTBOX()
        TB_BUSQUEDA.Text = "%"
        TB_BUSQUEDA.Focus()
    End Sub

    Private Sub RB_PROVEEDOR_CheckedChanged(sender As Object, e As EventArgs) Handles RB_PROVEEDOR.CheckedChanged
        RESETEAR_TEXTBOX()
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        Timer1.Enabled = False
        TB_BUSQUEDA.Focus()
    End Sub
End Class