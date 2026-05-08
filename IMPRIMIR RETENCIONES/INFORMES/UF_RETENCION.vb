Imports System.Data.SqlClient
Imports System.IO
Imports System.Text
Imports System.Windows
Imports System.Windows.Forms.DataFormats
Imports Microsoft.Reporting.Map.WebForms.BingMaps
Imports Microsoft.Reporting.WinForms

Public Class UF_RETENCION
    Private Sub UF_RETENCION_Load(sender As Object, e As EventArgs) Handles MyBase.Load







    End Sub

    Private Sub ReportViewer1_Load(sender As Object, e As EventArgs) Handles ReportViewer1.Load

    End Sub

    Public Sub PROCEDIMIENTO_CARGAR_REPORTE(CONN As SqlConnection, N_CAMPO As String, CODIGO_PROVEEDOR As String, TIPO_IMPUESTO As String, MODIFICACION As Integer)
        Dim CLASE_EJECUTAR As New CLASE_EJECUTAR_RETENCION
        'CARGAMOS LOS DATOS PARA IMPRIMIR EL COMPROBANTE DE RETENCION
        CLASE_EJECUTAR.PROCEDIMIENTO_CARGAR_DATOS_RETENCION(CONN, N_CAMPO, CODIGO_PROVEEDOR, TIPO_IMPUESTO, MODIFICACION)
        ShowDialog()
    End Sub

    Private Sub RenderizarReportePDF(reportViewer As ReportViewer, rutaArchivo As String)

    End Sub

    Private Sub TOOL_MODIFICAR_Click(sender As Object, e As EventArgs) Handles TOOL_MODIFICAR.Click
        UF_MODIFICAR_RETENCION.ShowDialog()
    End Sub
End Class