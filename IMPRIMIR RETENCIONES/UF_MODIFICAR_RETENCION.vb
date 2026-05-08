Imports System.IO
Imports Microsoft.Reporting.WinForms

Public Class UF_MODIFICAR_RETENCION
    Private Sub UF_MODIFICAR_RETENCION_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'EN ESTA PARTE ASIGNAMOS LOS VALOES Y LIMPIAMOS LA TABLA.
        'BORRAMOS LAS FILAS Y GENERAMOS UNA NUEVA
        DATA_PRINCIPAL.Rows.Clear()
        DATA_PRINCIPAL.Rows.Add()
        'EN ESTA PARTE ASIGNAMOS LOS VALORES.
        Dim N_FACTURA As String, N_CONTROL As String
        Dim MONTO_TOTAL As Double, EXENTO As Double, BASE_IMPONIBLE As Double, IMPUESTO As Double, RETENIDO As Double
        MONTO_TOTAL = UF_RETENCION.ReportViewer1.LocalReport.GetParameters()("MONTO_FACTURA").Values(0)
        EXENTO = UF_RETENCION.ReportViewer1.LocalReport.GetParameters()("EXENTO").Values(0)
        BASE_IMPONIBLE = UF_RETENCION.ReportViewer1.LocalReport.GetParameters()("BASE_IMPONIBLE").Values(0)
        IMPUESTO = UF_RETENCION.ReportViewer1.LocalReport.GetParameters()("IMPUESTO_CAUSADO").Values(0)
        RETENIDO = UF_RETENCION.ReportViewer1.LocalReport.GetParameters()("IMP_RETE").Values(0)
        N_FACTURA = UF_RETENCION.ReportViewer1.LocalReport.GetParameters()("N_FACTURA").Values(0)
        N_CONTROL = UF_RETENCION.ReportViewer1.LocalReport.GetParameters()("N_CONTROL_FAC").Values(0)
        'ASIGNAMOS LOS VALORES A LAS CELDAS DEL DATAPRINCIPAL.
        DATA_PRINCIPAL.Rows(0).Cells("MONTO_TOTAL").Value = FormatNumber(MONTO_TOTAL, 2)
        DATA_PRINCIPAL.Rows(0).Cells("EXENTO").Value = FormatNumber(EXENTO, 2)
        DATA_PRINCIPAL.Rows(0).Cells("BASE_IMPONIBLE").Value = FormatNumber(BASE_IMPONIBLE, 2)
        DATA_PRINCIPAL.Rows(0).Cells("IMPUESTO").Value = FormatNumber(IMPUESTO, 2)
        DATA_PRINCIPAL.Rows(0).Cells("RETENIDO").Value = FormatNumber(RETENIDO, 2)
        TB_FACTURA.Text = N_FACTURA
        TB_CONTROL.Text = N_CONTROL
    End Sub

    Private Sub DATA_PRINCIPAL_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DATA_PRINCIPAL.CellContentClick

    End Sub

    Private Sub DATA_PRINCIPAL_EditingControlShowing(sender As Object, e As DataGridViewEditingControlShowingEventArgs) Handles DATA_PRINCIPAL.EditingControlShowing
        ToolStripButton1.Enabled = False
        If TypeOf e.Control Is TextBox Then
            Dim textBox As TextBox = CType(e.Control, TextBox)
            ' Verificar si es la celda específica donde deseas aplicar la restricción (por ejemplo: columna 2)
            AddHandler textBox.KeyPress, AddressOf NumericOnly_KeyPress
        End If
    End Sub

    Private Sub NumericOnly_KeyPress(sender As Object, e As KeyPressEventArgs)
        Dim allowedChars() As Char = {".", "0", "1", "2", "3", "4", "5", "6", "7", "8", "9"}
        ' Permitir solo números enteros o decimales positivos/negativos y los caracteres permitidos.
        If Not Char.IsDigit(e.KeyChar) AndAlso Not allowedChars.Contains(e.KeyChar) AndAlso e.KeyChar <> ControlChars.Back Then
            e.Handled = True ' Cancelar el evento KeyPress para evitar que se ingrese el carácter no válido.
        End If
    End Sub

    Private Sub DATA_PRINCIPAL_CellEndEdit(sender As Object, e As DataGridViewCellEventArgs) Handles DATA_PRINCIPAL.CellEndEdit
        ToolStripButton1.Enabled = True
        If DATA_PRINCIPAL.CurrentCell.Value = "" Then
            DATA_PRINCIPAL.CurrentCell.Value = FormatNumber(0, 2)
        Else
            DATA_PRINCIPAL.CurrentCell.Value = FormatNumber(DATA_PRINCIPAL.CurrentCell.Value, 2)
        End If
    End Sub

    Private Sub ToolStripButton2_Click(sender As Object, e As EventArgs) Handles ToolStripButton2.Click
        Close()
    End Sub

    Private Sub ToolStripButton1_Click(sender As Object, e As EventArgs) Handles ToolStripButton1.Click
        'EN ESTA PARTE SE CAMBIARA LOS PARAMETROS DEL INFORME Y SE VOLVERA A GUARDAR EL PDF.
        'ESTABLECEMOS LAS VARIABLES
        Dim N_FACTURA As String = TB_FACTURA.Text
        Dim N_CONTROL As String = TB_CONTROL.Text
        Dim MONTO_TOTAL As Double, EXENTO As Double, BASE_IMPONIBLE As Double, IMPUESTO As Double, RETENIDO As Double
        MONTO_TOTAL = DATA_PRINCIPAL.Rows(0).Cells("MONTO_TOTAL").Value
        EXENTO = DATA_PRINCIPAL.Rows(0).Cells("EXENTO").Value
        BASE_IMPONIBLE = DATA_PRINCIPAL.Rows(0).Cells("BASE_IMPONIBLE").Value
        IMPUESTO = DATA_PRINCIPAL.Rows(0).Cells("IMPUESTO").Value
        RETENIDO = DATA_PRINCIPAL.Rows(0).Cells("RETENIDO").Value
        'ESTABLECEMOS LOS PARAMETROS.
        ' Obtén la colección de parámetros del informe
        Dim parametros As ReportParameterInfoCollection = UF_RETENCION.ReportViewer1.LocalReport.GetParameters()

        ' Crea una nueva colección de parámetros
        Dim nuevosParametros As New ReportParameterCollection()

        ' Recorre los parámetros y actualiza los valores en la nueva colección
        For Each parametro As ReportParameterInfo In parametros
            Dim nuevoParametro As New ReportParameter(parametro.Name)

            ' Verifica el nombre del parámetro y asigna un nuevo valor
            Select Case parametro.Name
                Case "MONTO_FACTURA"
                    nuevoParametro.Values.Add(FormatNumber(MONTO_TOTAL, 2))
                Case "EXENTO"
                    nuevoParametro.Values.Add(FormatNumber(EXENTO, 2))
                Case "BASE_IMPONIBLE"
                    nuevoParametro.Values.Add(FormatNumber(BASE_IMPONIBLE, 2))
                Case "IMPUESTO_CAUSADO"
                    nuevoParametro.Values.Add(FormatNumber(IMPUESTO, 2))
                Case "BASE_RETENCION"
                    nuevoParametro.Values.Add(FormatNumber(IMPUESTO, 2))
                Case "IMP_RETE"
                    nuevoParametro.Values.Add(FormatNumber(RETENIDO, 2))
                Case "N_FACTURA"
                    nuevoParametro.Values.Add(N_FACTURA.ToString)
                Case "N_CONTROL_FAC"
                    nuevoParametro.Values.Add(N_CONTROL.ToString)
                Case "TOTAL_BASE_IMPO"
                    nuevoParametro.Values.Add(FormatNumber(BASE_IMPONIBLE, 2))
                Case "TOTAL_BASE_RETENCION"
                    nuevoParametro.Values.Add(FormatNumber(IMPUESTO, 2))
                Case "TOTAL_IMP_CAUSADO"
                    nuevoParametro.Values.Add(FormatNumber(IMPUESTO, 2))
                Case "TOTAL_RETEN"
                    nuevoParametro.Values.Add(FormatNumber(RETENIDO, 2))
            End Select
            nuevosParametros.Add(nuevoParametro)
        Next
        ' Establece los nuevos parámetros en el informe
        UF_RETENCION.ReportViewer1.LocalReport.SetParameters(nuevosParametros)
        ' Actualiza y muestra el informe
        UF_RETENCION.ReportViewer1.RefreshReport()
        ' Cierra el formulario actual
        Close()
        'VUELVE A GENERAR EL PDF

        Dim CLASE_EJECUTAR_RETENCION As New CLASE_EJECUTAR_RETENCION
        Dim RESULTADO_BUSQUEDA As Tuple(Of String, String, String, Integer, String) = CLASE_EJECUTAR_RETENCION.EXTRAER_DATOS_EMPRESAS(CONEXIONES.CONEXIONES)
        Dim EMPRESA_RETENEDORA As String = RESULTADO_BUSQUEDA.Item1
        Dim RIF_EMPRESA_RETENEDORA As String = RESULTADO_BUSQUEDA.Item2
        Dim DIRECCION_EMPRESA_RETENEDORA As String = RESULTADO_BUSQUEDA.Item3
        Dim NUMERO_EMPRESA As Integer = RESULTADO_BUSQUEDA.Item4
        Dim GUARDADO As String = RESULTADO_BUSQUEDA.Item5
        Dim MENSAJE_RETENCION As String = "RETENCION DE IVA "
        Dim RAZON_SOCIAL As String = UF_RETENCION.ReportViewer1.LocalReport.GetParameters()("EMPRESA").Values(0)
        Dim N_COMPROBANTE As String = UF_RETENCION.ReportViewer1.LocalReport.GetParameters()("N_COMPROBANTE").Values(0)

        Dim warnings As Warning() = Nothing
        ' Establece la ruta del archivo PDF resultante
        Dim pdfFilePath As String = GUARDADO & "\" & MENSAJE_RETENCION & RAZON_SOCIAL & " " & N_COMPROBANTE & ".PDF"
        ' Establece las opciones de renderizado para formato PDF
        Dim deviceInfo As String = "<DeviceInfo>" & vbCrLf &
                                    " <OutputFormat>PDF</OutputFormat>" & vbCrLf &
                                    "</DeviceInfo>"
        ' Renderiza el informe en formato PDF y obtiene los bytes del documento generado
        Dim pdfBytes As Byte() = UF_RETENCION.ReportViewer1.LocalReport.Render("PDF", deviceInfo, Nothing, Nothing, Nothing, Nothing, Nothing)
        ' Escribe los bytes del archivo PDF en el archivo de destino
        File.WriteAllBytes(pdfFilePath, pdfBytes)

        'GUARDAMOS LA INFORMACION EN LA BASE DE DATOS.
        Dim CLASE_BASE_DATOS As New CLASE_BASE_DATOS
        Dim MODIFICACION As Integer = 1
        CLASE_BASE_DATOS.PROCEDIMIENTO_CARGAR_BASE_DATOS(MODIFICACION)




    End Sub
End Class