Imports System.Data.SqlClient
Imports System.Globalization
Imports System.IO
Imports System.Security.Cryptography
Imports Microsoft.Reporting.WinForms

Public Class CLASE_EJECUTAR_RETENCION
    Private CMD As SqlCommand
    Public Function PROCEDIMIENTO_BUSCAR_MODIFICACION_SISTEMA(CONN As SqlConnection, DOCUMENTO As String, CORRELATIVO As String) As Integer
        Dim MODIFICADO As Integer = 0
        CMD = New SqlCommand
        CMD.Connection = CONN
        CMD.CommandText = "SELECT MODIFICADO FROM [JESUS].[dbo].[HISTORICO_RETENCIONES] WHERE NUMERO_FACTURA = @P1 AND COMPROBANTE_RETENCION LIKE '%' + @P2 + '%'"
        CMD.Parameters.AddWithValue("@P1", DOCUMENTO)
        CMD.Parameters.AddWithValue("@P2", CORRELATIVO)
        Using READER As SqlDataReader = CMD.ExecuteReader
            If READER.HasRows Then
                While READER.Read
                    MODIFICADO = READER("MODIFICADO")
                End While
            Else
                MODIFICADO = 1
            End If
        End Using
        Return MODIFICADO
    End Function

    Public Function PROCEDIMIENTO_BUSCAR_CODIGO_PROVEEDOR_SISTEMA(CONN As SqlConnection, PROVEEDOR As String) As String
        Dim CODIGO_PROVEEDOR As String = ""
        CMD = New SqlCommand With {
            .Connection = CONN,
            .CommandText = "SELECT c_codproveed FROM [VAD10].[dbo].[MA_PROVEEDORES] WHERE c_descripcio = @P1"
        }
        CMD.Parameters.AddWithValue("@P1", PROVEEDOR)
        CODIGO_PROVEEDOR = Convert.ToString(CMD.ExecuteScalar)
        CMD.Dispose()
        Return CODIGO_PROVEEDOR
    End Function
    Public Sub PROCEDIMIENTO_CARGAR_DATOS_RETENCION(CONN As SqlConnection, N_CAMPO As String, CODIGO_PROVEEDOR As String, TIPO_IMPUESTO As String, MODIFICACION As Integer)
        CMD = New SqlCommand
        CMD.Connection = CONN
        CMD.CommandText = "SELECT MA_CXP.c_Documento, MA_CXP.c_Relacion, MA_CXP.c_Codigo, MA_CXP.c_Localidad, MA_CXP.c_Usuario, MA_CXP.c_Concepto, MA_CXP.c_Detalle, MA_CXP.c_Observacion, MA_CXP.f_FechaE, MA_CXP.f_FechaV, (MA_CXP.n_Impuesto * MA_CXP.n_Factor) as n_Impuesto, (MA_CXP.n_bimpuesto * MA_CXP.n_Factor) as n_bimpuesto, (MA_CXP.n_Total * MA_CXP.n_Factor) 
as n_Total, (MA_CXP.n_PagadoImp * MA_CXP.n_Factor) as n_PagadoImp, (MA_CXP.n_Pagado * MA_CXP.n_Factor) as n_Pagado, (MA_CXP.n_retencion * MA_CXP.n_Factor) as n_retencion, (MA_CXP.n_Subtotal * MA_CXP.n_Factor) as n_Subtotal, (MA_CXP.N_pimpuesto * MA_CXP.n_Factor) as n_pimpuesto, MA_CXP.c_CodMoneda, MA_CXP.n_Factor, MA_CXP.F_CANCELACION, MA_CXP.codconcepto, 
(MA_CXP.n_PagadoRETENCION * MA_CXP.n_Factor) AS n_PagadoRETENCION, MA_CXP.cs_comprobanteContable, (MA_CXP.n_Totalcxp * MA_CXP.n_Factor) AS n_Totalcxp, MA_CXP.cu_documentoRecepcion, MA_CXP.cs_CodLocalidad, MA_CXP.cs_Documento_ret, MA_CXP.cs_comprobante_ret, MA_CXP.ds_Fecha_ret, MA_CXP.cs_CodUnidad, MA_CXP.cs_Documento_ndc, MA_CXP.cs_nControl_ndc, MA_CXP.ds_FechaEmision_nota, 
MA_CXP.cs_RelacionAnticipo, MA_CXP.cs_relacion_ndc, MA_CXP_1.cs_descripcion_prov, MA_CXP_1.cs_direccion_prov, MA_CXP_1.cs_rif_prov, MA_CXP_1.cs_telefono_prov, MA_CXP.cs_descripcion_prov as ProvTercero, MA_CXP.cs_direccion_prov as DirTercero, MA_CXP.cs_rif_prov as RifTercero, MA_CXP.cs_telefono_prov as TelTercero,MA_PROVEEDORES.*  
FROM MA_CXP INNER JOIN  MA_CXP MA_CXP_1 ON MA_CXP.c_Relacion = MA_CXP_1.c_Documento INNER JOIN  MA_PROVEEDORES ON MA_CXP.c_Codigo = MA_PROVEEDORES.c_CodProveed AND MA_CXP_1.c_Codigo = MA_PROVEEDORES.c_CodProveed  
WHERE MA_CXP.c_Documento = @P1 AND MA_CXP.c_Concepto = 'CMP' AND MA_PROVEEDORES.c_CodProveed = @P2"
        With CMD.Parameters
            .AddWithValue("@P1", N_CAMPO)
            .AddWithValue("@P2", CODIGO_PROVEEDOR)
        End With
        Dim RIF As String = ""
        Dim DIRECCION As String = ""
        Dim TELEFONO As String = ""
        Dim CANTIDAD_RETENER As Double
        Dim CANTIDAD_LETRA As String = String.Empty
        Dim CANTIDAD_RETENER_DECIMALES As Single
        Dim RAZON_SOCIAL As String = String.Empty
        Dim TOTAL_IMPUESTO_RETENIDO As Double
        'EN ESTA PARTE EXTRAEMOS LOS DATOS 
        Using READER As SqlDataReader = CMD.ExecuteReader
            While READER.Read
                RIF = READER("c_rif")
                DIRECCION = READER("c_direccion")
                TELEFONO = READER("c_telefono")
                CANTIDAD_RETENER = FormatNumber(READER("n_Total"), 2)
                CANTIDAD_LETRA = CONVERTIR_NUMERO_LETRAS(CANTIDAD_RETENER)
                CANTIDAD_RETENER_DECIMALES = FormatNumber(CANTIDAD_RETENER - Math.Truncate(CANTIDAD_RETENER), 2) * 100
                If CANTIDAD_RETENER_DECIMALES > 0 Then
                    CANTIDAD_LETRA = CANTIDAD_LETRA & " CON " & CONVERTIR_NUMERO_LETRAS(CANTIDAD_RETENER_DECIMALES) & " CENTIMOS "
                End If
                RAZON_SOCIAL = READER("c_razon")
                TOTAL_IMPUESTO_RETENIDO = READER("n_Total")
            End While
        End Using
        CMD.Parameters.Clear()
        'EN ESTA PARTE SE CONECTA A LA SIGUIENTE PARTE PARA EXTRAER LA INFORMACION FALTANTE.
        CMD.CommandText = "SELECT 'COM' AS CONCEPTO, '' as DocRel, RET.cs_Correlativo AS Correlativo,ret.cs_Documento,'' AS DOCND, com.FacProveedor as c_Documento, ((com.n_Subtotal - com.n_Descuento) * com.n_FactorCambio)
AS Fac_Subtotal, (com.n_Impuesto * com.n_FactorCambio) AS Fac_Impuesto, cmp.c_Localidad AS Sucursal, case when year(com.ds_Fecha_Emision) > 2000 then com.ds_Fecha_Emision else com.d_Fecha end as FechaFac, convert(nvarchar, cmp.f_FechaE, 103)
as FechaPeriodo, (com.n_BaseImp * com.n_FactorCambio) AS Base, round((com.n_Subtotal - com.n_BaseImp) * com.n_FactorCambio, 2) AS Excento2, ret.ns_concepto, (com.n_Total * com.n_FactorCambio) AS Fac_Total, com.cs_nControl, (ret.NS_MONTOBASE * com.n_FactorCambio)
AS NS_MONTOBASE, ret.ns_porcentaje, (ret.NS_MONTO * com.n_FactorCambio) AS n_Total, ret.CS_DESCRIPCION as c_Detalle, ' ' as alicuota, CASE WHEN ROUND(com.n_Subtotal - com.n_Descuento - com.n_BaseImp, 3) < 0.01 THEN 0 ELSE abs(ROUND((com.n_Subtotal - com.n_Descuento - com.n_BaseImp) * com.n_FactorCambio, 2)) END
AS Excento3, CASE WHEN ROUND(com.n_Total - com.n_BaseImp - com.n_Impuesto, 3) < 0.01 THEN 0 ELSE ROUND((com.n_Total - com.n_BaseImp - com.n_Impuesto) * com.n_FactorCambio, 2) END AS Excento , (RET.ns_Sustraendo  * com.n_FactorCambio) AS Sustraendo FROM MA_CXP cmp
INNER JOIN MA_COMPRAS com ON com.FacProveedor = cmp.c_Relacion AND com.c_CodProveedOR = cmp.c_Codigo AND com.c_Concepto = 'COM'
INNER JOIN MA_COMPRAS_RETENCIONES ret ON com.c_Documento = ret.cs_Documento AND ret.cs_Concepto = 'COM'  and ret.cs_descripcion like '%' + @P1 + '%' WHERE(cmp.c_Concepto = 'cmp') and ret.cs_Concepto = 'COM' and cmp.c_Documento = @P2 AND Cmp.c_Codigo = @P3"
        With CMD.Parameters
            .AddWithValue("@P1", TIPO_IMPUESTO)
            .AddWithValue("@P2", N_CAMPO)
            .AddWithValue("@P3", CODIGO_PROVEEDOR)
        End With
        Dim N_FACTURA As String = ""
        Dim N_CONTROL As String = ""
        Dim DETALLE As String = ""
        Dim MONTO_FACTURA_TOTAL As Double
        Dim EXENTO As Double
        Dim SUSTRAENDO As Double
        Dim PORCENTAJE_RETENCION As Single
        Dim IMPUESTO_CAUSADO As Double
        Dim BASE_IMPONIBLE As Double
        Dim N_ND As String = ""
        Dim FAC_AFEC As String = ""
        Dim FECHA As Date
        Dim N_COMPROBANTE As String = ""
        Dim TITULO_COMPROBANTE As String = ""
        Dim SUB_COMPROBANTE As String = ""
        Dim MENSAJE_FINAL As String = ""
        Dim MENSAJE_RETENCION As String = ""
        Dim FECHA_FACT As Date
        Using READER As SqlDataReader = CMD.ExecuteReader
            While READER.Read
                FECHA_FACT = FormatDateTime(READER("FechaFac"), DateFormat.ShortDate)
                N_FACTURA = READER("c_Documento")
                N_CONTROL = READER("cs_nControl")
                DETALLE = READER("c_Detalle")
                MONTO_FACTURA_TOTAL = READER("Fac_Total")
                EXENTO = READER("Excento")
                SUSTRAENDO = READER("Sustraendo")
                PORCENTAJE_RETENCION = READER("ns_porcentaje")
                IMPUESTO_CAUSADO = Math.Round(READER("NS_MONTOBASE"), 2)
                BASE_IMPONIBLE = READER("Base")
                N_ND = READER("DOCND")
                FAC_AFEC = READER("DocRel")
                FECHA = READER("FechaPeriodo")
                N_COMPROBANTE = String.Format("{0}{1:D2}{2:D8}", FECHA.Year, FECHA.Month, Convert.ToInt64(READER("Correlativo")))
            End While
        End Using
        'EN ESTA PARTE EXTRAEMOS LOS DATOS DEL LA EMPRESA RETENEDORA
        Dim RESULTADO_BUSQUEDA As Tuple(Of String, String, String, Integer, String) = EXTRAER_DATOS_EMPRESAS(CONEXIONES.CONEXIONES)
        Dim EMPRESA_RETENEDORA As String = RESULTADO_BUSQUEDA.Item1
        Dim RIF_EMPRESA_RETENEDORA As String = RESULTADO_BUSQUEDA.Item2
        Dim DIRECCION_EMPRESA_RETENEDORA As String = RESULTADO_BUSQUEDA.Item3
        Dim NUMERO_EMPRESA As Integer = RESULTADO_BUSQUEDA.Item4
        Dim GUARDADO As String = RESULTADO_BUSQUEDA.Item5
        Dim SELLO As String = ""
        Dim COMPROBANTE_RETENCION As String = ""
        If DETALLE.Contains("IVA") Then
            COMPROBANTE_RETENCION = "COMPROBANTE DE RETENCION DE IVA"
            TITULO_COMPROBANTE = "Comprobante de Retención del Impuesto al Valor Agregado."
            SUB_COMPROBANTE = "Ley del IVA Art. 11 'Seran Responsables del Pago del impuesto en Calidad de Agentes de Retención, los Compradores o Adquirientes de Determinados Bienes, Muebles y los Receptores de Ciertos Servicios, a Quienes la Administración Tributaria Designe como tal'"
            MENSAJE_FINAL = "Este Comprobante se emite en función a lo establecido en el artículo 16 de la Providencia Administrativa No SNAT/2025/000054 de fecha 16/07/2025"
            MENSAJE_RETENCION = "RETENCION DE IVA "
        Else
            COMPROBANTE_RETENCION = "COMPROBANTE DE RETENCION"
            TITULO_COMPROBANTE = ""
            SUB_COMPROBANTE = ""
            MENSAJE_FINAL = ""
            MENSAJE_RETENCION = "RETENCION "
        End If
        Select Case NUMERO_EMPRESA
            Case Is = 1
                SELLO = "IMPORGARVI"
            Case Is = 2
                SELLO = "CANASTO"
            Case Is = 3
                SELLO = "LAESTACION"
        End Select
        'EN ESTA PARTE EXPORTAMOS LOS DATOS AL COMPROBANTE DE RETENCION
        Dim PARAMETROS As New List(Of ReportParameter) From {
            New ReportParameter("EMPRESA_RETENEDORA", EMPRESA_RETENEDORA),
            New ReportParameter("RIF_EMPRESA", RIF_EMPRESA_RETENEDORA),
            New ReportParameter("DIRECCION_EMPRESA", DIRECCION_EMPRESA_RETENEDORA),
            New ReportParameter("N_COMPROBANTE", N_COMPROBANTE),
            New ReportParameter("FECHA_EMISION", FormatDateTime(FECHA, DateFormat.ShortDate)),
            New ReportParameter("EMPRESA", RAZON_SOCIAL),
            New ReportParameter("RIF_NIT", RIF),
            New ReportParameter("DIRECCION_PROVEEDOR", DIRECCION),
            New ReportParameter("TELEFONO", TELEFONO),
            New ReportParameter("CANTIDAD_RETENIDA", CANTIDAD_LETRA),
            New ReportParameter("FECHA_FACTURA", FormatDateTime(FECHA_FACT, DateFormat.ShortDate)),
            New ReportParameter("N_FACTURA", N_FACTURA),
            New ReportParameter("N_CONTROL_FAC", N_CONTROL),
            New ReportParameter("N_ND_NC", N_ND),
            New ReportParameter("FAC_AFECTADA", FAC_AFEC),
            New ReportParameter("DETALLE", DETALLE),
            New ReportParameter("MONTO_FACTURA", FormatNumber(MONTO_FACTURA_TOTAL, 2)),
            New ReportParameter("EXENTO", FormatNumber(EXENTO, 2)),
            New ReportParameter("BASE_IMPONIBLE", FormatNumber(BASE_IMPONIBLE, 2)),
            New ReportParameter("IMPUESTO_CAUSADO", FormatNumber(IMPUESTO_CAUSADO, 2)),
            New ReportParameter("BASE_RETENCION", FormatNumber(IMPUESTO_CAUSADO, 2)),
            New ReportParameter("POR_RETENCION", FormatNumber(PORCENTAJE_RETENCION, 2)),
            New ReportParameter("SUSTR", FormatNumber(SUSTRAENDO, 2)),
            New ReportParameter("IMP_RETE", FormatNumber(TOTAL_IMPUESTO_RETENIDO, 2)),
            New ReportParameter("TOTAL_BASE_IMPO", FormatNumber(BASE_IMPONIBLE, 2)),
            New ReportParameter("TOTAL_IMP_CAUSADO", FormatNumber(IMPUESTO_CAUSADO, 2)),
            New ReportParameter("TOTAL_BASE_RETENCION", FormatNumber(IMPUESTO_CAUSADO, 2)),
            New ReportParameter("TOTAL_RETEN", FormatNumber(TOTAL_IMPUESTO_RETENIDO, 2)),
            New ReportParameter("NUMERO_EMPRESA", NUMERO_EMPRESA),
            New ReportParameter("SELLO", SELLO),
            New ReportParameter("COMPROBANTE_RETENCION", COMPROBANTE_RETENCION),
            New ReportParameter("TITULO_COMPROBANTE", TITULO_COMPROBANTE),
            New ReportParameter("SUB_COMPROBANTE", SUB_COMPROBANTE),
            New ReportParameter("PERIODO_FISCAL", "AÑO: " & FECHA.Year & " / MES: " & MonthName(FECHA.Month)),
            New ReportParameter("MENSAJE_FINAL", MENSAJE_FINAL)
        }
        UF_RETENCION.ReportViewer1.LocalReport.SetParameters(PARAMETROS)
        UF_RETENCION.ReportViewer1.RefreshReport()


        'DESMARCAR PARA IMPRIMIR

        'Dim warnings As Warning() = Nothing
        '' Establece la ruta del archivo PDF resultante
        'Dim pdfFilePath As String = GUARDADO & "\" & MENSAJE_RETENCION & RAZON_SOCIAL & " " & N_COMPROBANTE & ".PDF"
        '' Establece las opciones de renderizado para formato PDF
        'Dim deviceInfo As String = "<DeviceInfo>" & vbCrLf &
        '                            " <OutputFormat>PDF</OutputFormat>" & vbCrLf &
        '                            "</DeviceInfo>"
        '' Renderiza el informe en formato PDF y obtiene los bytes del documento generado
        'Dim pdfBytes As Byte() = UF_RETENCION.ReportViewer1.LocalReport.Render("PDF", deviceInfo, Nothing, Nothing, Nothing, Nothing, Nothing)
        '' Escribe los bytes del archivo PDF en el archivo de destino
        'File.WriteAllBytes(pdfFilePath, pdfBytes)

        'GUARDAMOS LA INFORMACION EN LA BASE DE DATOS.
        Dim CLASE_BASE_DATOS As New CLASE_BASE_DATOS
        CLASE_BASE_DATOS.PROCEDIMIENTO_CARGAR_BASE_DATOS(MODIFICACION)




    End Sub
    Private Function CONVERTIR_NUMERO_LETRAS(CANTIDAD_RETENER As Double) As String
        CANTIDAD_RETENER = Math.Truncate(CANTIDAD_RETENER)
        Dim UNIDADES() As String = {"", "UNO", "DOS", "TRES", "CUATRO", "CINCO",
            "SEIS", "SIETE", "OCHO", "NUEVE"}
        Dim DECENAS() As String = {"", "DIEZ", "VEINTE", "TREINTA", "CUARENTA", "CINCUENTA",
        "SESENTA", "SETENTA", "OCHENTA", "NOVENTA"}
        Dim CENTENAS() As String = {"", "CIENTO", "DOSCIENTOS", "TRESCIENTOS",
            "CUATROCIENTOS", "QUINIENTOS", "SEISCIENTOS", "SETECIENTOS", "OCHOCIENTOS",
            "NOVECIENTOS"}
        If CANTIDAD_RETENER < 10 Then
            Return UNIDADES(CANTIDAD_RETENER)
        ElseIf CANTIDAD_RETENER < 20 Then
            Select Case CANTIDAD_RETENER
                Case 11
                    Return "ONCE"
                Case 12
                    Return "DOCE"
                Case 13
                    Return "TRECE"
                Case 14
                    Return "CATORCE"
                Case 15
                    Return "QUINCE"
                Case Else
                    Return "DIECI" & UNIDADES(CANTIDAD_RETENER Mod 10)
            End Select
        ElseIf CANTIDAD_RETENER > 19 And CANTIDAD_RETENER < 30 Then
            Return "VEINTI " & UNIDADES(CANTIDAD_RETENER Mod 10)
        ElseIf CANTIDAD_RETENER < 100 Then
            Return DECENAS(Math.Truncate(CANTIDAD_RETENER / 10)) & IIf(CANTIDAD_RETENER Mod 10 > 0, " Y ", "") & UNIDADES(Math.Truncate(CANTIDAD_RETENER Mod 10))
        ElseIf CANTIDAD_RETENER < 1000 Then
            Return CENTENAS(Math.Truncate(CANTIDAD_RETENER / 100)) & IIf(CANTIDAD_RETENER Mod 100 > 0, " ", "") & CONVERTIR_NUMERO_LETRAS(Math.Truncate(CANTIDAD_RETENER Mod 100))
        ElseIf CANTIDAD_RETENER < 1000000 Then
            Return CONVERTIR_NUMERO_LETRAS(Math.Truncate(CANTIDAD_RETENER / 1000)) & " MIL" & IIf(CANTIDAD_RETENER Mod 1000 > 0, " ", "") & CONVERTIR_NUMERO_LETRAS(Math.Truncate(CANTIDAD_RETENER Mod 1000))
        ElseIf CANTIDAD_RETENER < 1000000000 Then
            Return CONVERTIR_NUMERO_LETRAS(Math.Truncate(CANTIDAD_RETENER / 1000000)) & " MILLONES" & IIf(CANTIDAD_RETENER Mod 1000000 > 0, " ", "") & CONVERTIR_NUMERO_LETRAS(Math.Truncate(CANTIDAD_RETENER Mod 1000000))
        Else
            Return ""
        End If
    End Function
    Public Function EXTRAER_DATOS_EMPRESAS(CONEXIONES As String) As Tuple(Of String, String, String, Integer, String)
        'ESTE CODIGO SIRVE PARA EXTRAER LA INFORMACION DEL TXT PARA LOS NOMBRES DE LA EMPRESA
        Dim SETUP As String = Application.StartupPath & CONEXIONES
        Dim EMPRESA_RETENEDORA As String = ""
        Dim RIF_EMPRESA_RETENEDORA As String = ""
        Dim DIRECCION_EMPRESA_RETENEDORA As String = ""
        Dim NUMERO_EMPRESA As Integer = 0
        Dim GUARDADO As String = ""
        Dim LK(26) As String
        Using APERTURA As New System.IO.StreamReader(SETUP, False)
            For CONTADOR = 1 To 1
                LK(CONTADOR) = APERTURA.ReadLine
                Select Case CONTADOR
                    Case = 1
                        NUMERO_EMPRESA = Mid(LK(CONTADOR), 17)
                End Select
            Next
        End Using
        Select Case NUMERO_EMPRESA
            Case Is = 1
                Using DATOS As New System.IO.StreamReader(SETUP, False)
                    For CONTADOR = 1 To 26
                        LK(CONTADOR) = DATOS.ReadLine
                        Select Case CONTADOR
                            Case Is = 6
                                EMPRESA_RETENEDORA = Mid(LK(CONTADOR), 16)
                            Case Is = 7
                                RIF_EMPRESA_RETENEDORA = Mid(LK(CONTADOR), 5)
                            Case Is = 8
                                DIRECCION_EMPRESA_RETENEDORA = Mid(LK(CONTADOR), 18)
                            Case Is = 24
                                GUARDADO = Mid(LK(CONTADOR), 16)
                        End Select
                    Next
                End Using
            Case Is = 2
                Using DATOS As New System.IO.StreamReader(SETUP, False)
                    For CONTADOR = 1 To 26
                        LK(CONTADOR) = DATOS.ReadLine
                        Select Case CONTADOR
                            Case Is = 13
                                EMPRESA_RETENEDORA = Mid(LK(CONTADOR), 16)
                            Case Is = 14
                                RIF_EMPRESA_RETENEDORA = Mid(LK(CONTADOR), 5)
                            Case Is = 15
                                DIRECCION_EMPRESA_RETENEDORA = Mid(LK(CONTADOR), 18)
                            Case Is = 25
                                GUARDADO = Mid(LK(CONTADOR), 16)
                        End Select
                    Next
                End Using
            Case Is = 3
                Using DATOS As New System.IO.StreamReader(SETUP, False)
                    For CONTADOR = 1 To 26
                        LK(CONTADOR) = DATOS.ReadLine
                        Select Case CONTADOR
                            Case Is = 20
                                EMPRESA_RETENEDORA = Mid(LK(CONTADOR), 16)
                            Case Is = 21
                                RIF_EMPRESA_RETENEDORA = Mid(LK(CONTADOR), 5)
                            Case Is = 22
                                DIRECCION_EMPRESA_RETENEDORA = Mid(LK(CONTADOR), 18)
                            Case Is = 26
                                GUARDADO = Mid(LK(CONTADOR), 16)
                        End Select
                    Next
                End Using
        End Select
        Return Tuple.Create(EMPRESA_RETENEDORA, RIF_EMPRESA_RETENEDORA, DIRECCION_EMPRESA_RETENEDORA, NUMERO_EMPRESA, GUARDADO)
    End Function
End Class
