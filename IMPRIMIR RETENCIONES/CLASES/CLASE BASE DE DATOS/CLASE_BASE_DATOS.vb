Imports System.Data.SqlClient

Public Class CLASE_BASE_DATOS
    Private RESULTADO_CONEXIONES As Tuple(Of String, String, String) = CLASE_CONEXIONES.CONEXION_STELLAR(CONEXION_DATOS)
    Private HOST As String = RESULTADO_CONEXIONES.Item1
    Private DATA As String = RESULTADO_CONEXIONES.Item2
    Private USER As String = RESULTADO_CONEXIONES.Item3
    Private BUILDERSQL As New SqlConnectionStringBuilder With {.DataSource = HOST, .InitialCatalog = DATA, .UserID = USER}
    'ESTA CLASE SE ENCARGARA DE GUARDAR LOS INFORMES GENERADOS EN LA BASE DE DATOS.
    Public Sub PROCEDIMIENTO_CARGAR_BASE_DATOS(MODIFICADO As Integer)
        'DECLARAMOS LOS DATOS QUE SON LOS QUE USAREMOS PARA GUARDAR EN LA BASE DE DATOS.
        Dim RIF_RETENCION As String, PERIODO_IMPOSITIVO As String, FECHA_FACTURA As Date,
            TIPO_OPERACION As String, TIPO_DOCUMENTO As String, RIF_PROVEEDOR As String,
            NUMERO_FACTURA As String, NUMERO_CONTROL As String, MONTO_TOTAL As Double,
            BASE_IMPONIBLE As Double, MONTO_RETENIDO As Double, DOCUMENTO_AFECTADO As String,
            COMPROBANTE_RETENCION As String, MONTO_EXENTO_IVA As Double, ALICUOTA As Integer,
            NUMERO_EXPEDIENTE As Integer, EMPRESA As String
        With UF_RETENCION.ReportViewer1.LocalReport
            Dim PERIODO As String = .GetParameters()("N_COMPROBANTE").Values(0)
            RIF_RETENCION = .GetParameters()("RIF_EMPRESA").Values(0)
            PERIODO_IMPOSITIVO = PERIODO.Substring(0, 6)
            FECHA_FACTURA = FormatDateTime(.GetParameters()("FECHA_FACTURA").Values(0), DateFormat.ShortDate)
            TIPO_OPERACION = "C"
            TIPO_DOCUMENTO = "01"
            RIF_PROVEEDOR = .GetParameters()("RIF_NIT").Values(0)
            NUMERO_FACTURA = .GetParameters()("N_FACTURA").Values(0)
            NUMERO_CONTROL = .GetParameters()("N_CONTROL_FAC").Values(0)
            MONTO_TOTAL = .GetParameters()("MONTO_FACTURA").Values(0)
            BASE_IMPONIBLE = .GetParameters()("BASE_IMPONIBLE").Values(0)
            MONTO_RETENIDO = .GetParameters()("IMP_RETE").Values(0)
            DOCUMENTO_AFECTADO = 0
            COMPROBANTE_RETENCION = .GetParameters()("N_COMPROBANTE").Values(0)
            MONTO_EXENTO_IVA = .GetParameters()("EXENTO").Values(0)
            ALICUOTA = 16
            NUMERO_EXPEDIENTE = 0
            EMPRESA = .GetParameters()("EMPRESA_RETENEDORA").Values(0)
        End With
        'TENIENDO LOS DATOS, NOS CONECTAMOS AL SERVIDOR DE LA BASE DE DATOS Y ACTUALIZAMOS O INSERTAMOS LA INFORMACION.
        Dim TRANSACCION As SqlTransaction
        Using CONN As New SqlConnection(BUILDERSQL.ConnectionString)
            CONN.Open()
            TRANSACCION = CONN.BeginTransaction
            'GUARDAMOS O ACTUALIZAMOS LA INFORMACION EN LA BASE DE DATOS
            PROCEDIMIENTO_REGISTRAR_BASE_DATOS(CONN, TRANSACCION, RIF_RETENCION, PERIODO_IMPOSITIVO, FECHA_FACTURA, TIPO_OPERACION, TIPO_DOCUMENTO, RIF_PROVEEDOR, NUMERO_FACTURA, NUMERO_CONTROL, MONTO_TOTAL, BASE_IMPONIBLE, MONTO_RETENIDO, DOCUMENTO_AFECTADO, COMPROBANTE_RETENCION, MONTO_EXENTO_IVA, ALICUOTA, NUMERO_EXPEDIENTE, EMPRESA, MODIFICADO)
            TRANSACCION.Commit()
            CONN.Close()
        End Using
    End Sub
    Private Sub PROCEDIMIENTO_REGISTRAR_BASE_DATOS(CONN As SqlConnection, TRANSACCION As SqlTransaction, RIF_RETENCION As String, PERIODO_IMPOSITIVO As String, FECHA_FACTURA As Date, TIPO_OPERACION As String,
                                                   TIPO_DOCUMENTO As String, RIF_PROVEEDOR As String, NUMERO_FACTURA As String, NUMERO_CONTROL As String,
                                                   MONTO_TOTAL As Double, BASE_IMPONIBLE As Double, MONTO_RETENIDO As Double, DOCUMENTO_AFECTADO As String,
                                                   COMPROBANTE_RETENCION As String, MONTO_EXENTO_IVA As Double, ALICUOTA As Integer, NUMERO_EXPEDIENTE As Integer, EMPRESA As String, MODIFICADO As Integer)
        Dim CMD As New SqlCommand
        CMD.Connection = CONN
        CMD.Transaction = TRANSACCION
        CMD.CommandText = "IF EXISTS (SELECT COMPROBANTE_RETENCION FROM [JESUS].[dbo].[HISTORICO_RETENCIONES] WHERE COMPROBANTE_RETENCION = @P1)
BEGIN
UPDATE [JESUS].[dbo].[HISTORICO_RETENCIONES] SET RIF_RETENCION = @P2, PERIODO_IMPOSITIVO = @P3, FECHA_FACTURA = @P4, TIPO_OPERACION = @P5, TIPO_DOCUMENTO = @P6, RIF_PROVEEDOR = @P7, 
NUMERO_FACTURA = @P8, NUMERO_CONTROL = @P9, MONTO_TOTAL = @P10, BASE_IMPONIBLE = @P11, MONTO_RETENIDO = @P12, DOCUMENTO_AFECTADO = @P13, COMPROBANTE_RETENCION = @P14, MONTO_EXENTO_IVA = @P15, ALICUOTA = @P16, NUMERO_EXPEDIENTE = @P17, MODIFICADO = @P19
WHERE COMPROBANTE_RETENCION = @P14 AND EMPRESA = @P18
END
ELSE
BEGIN
INSERT INTO [JESUS].[dbo].[HISTORICO_RETENCIONES] (RIF_RETENCION, PERIODO_IMPOSITIVO, FECHA_FACTURA, TIPO_OPERACION, TIPO_DOCUMENTO, RIF_PROVEEDOR, NUMERO_FACTURA,
NUMERO_CONTROL, MONTO_TOTAL, BASE_IMPONIBLE, MONTO_RETENIDO, DOCUMENTO_AFECTADO, COMPROBANTE_RETENCION, MONTO_EXENTO_IVA, ALICUOTA, NUMERO_EXPEDIENTE,EMPRESA)
VALUES
(@P2,@P3,@P4,@P5,@P6,@P7,@P8,@P9,@P10,@P11,@P12,@P13,@P14,@P15,@P16,@P17,@P18)
END
"
        With CMD.Parameters
            .AddWithValue("@P1", COMPROBANTE_RETENCION)
            .AddWithValue("@P2", RIF_RETENCION)
            .AddWithValue("@P3", PERIODO_IMPOSITIVO)
            .AddWithValue("@P4", FECHA_FACTURA)
            .AddWithValue("@P5", TIPO_OPERACION)
            .AddWithValue("@P6", TIPO_DOCUMENTO)
            .AddWithValue("@P7", RIF_PROVEEDOR)
            .AddWithValue("@P8", NUMERO_FACTURA)
            .AddWithValue("@P9", NUMERO_CONTROL)
            .AddWithValue("@P10", MONTO_TOTAL)
            .AddWithValue("@P11", BASE_IMPONIBLE)
            .AddWithValue("@P12", MONTO_RETENIDO)
            .AddWithValue("@P13", DOCUMENTO_AFECTADO)
            .AddWithValue("@P14", COMPROBANTE_RETENCION)
            .AddWithValue("@P15", MONTO_EXENTO_IVA)
            .AddWithValue("@P16", ALICUOTA)
            .AddWithValue("@P17", NUMERO_EXPEDIENTE)
            .AddWithValue("@P18", EMPRESA)
            .AddWithValue("@P19", MODIFICADO)
        End With
        'EJECUTAMOS LA CONSULTA
        CMD.ExecuteNonQuery()
        CMD.Dispose()
    End Sub
End Class
