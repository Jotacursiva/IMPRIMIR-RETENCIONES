Imports System.Data.SqlClient

Public Class CLASE_INICIAL
    Private CMD As SqlCommand
    Public Sub PROCEDIMIENTO_BUSCAR_RETENCIONES_PROVEEDOR(CONN As SqlConnection, PROVEEDOR As String)
        Dim CONTEO As Long = 0
        CMD = New SqlCommand
        CMD.Connection = CONN
        CMD.CommandText = "SELECT * FROM (
SELECT DISTINCT RETENCIONES.fs_Fecha_Hora, COMPROBANTE.c_Documento AS Documento, COMPRAS.FacProveedor AS Fac_Documento, CASE WHEN LTRIM(COMPROBANTE.cs_Descripcion_Prov) <> '' THEN COMPROBANTE.cs_Descripcion_Prov ELSE MA_PROVEEDORES.c_Descripcio END AS Proveedor, RETENCIONES.cs_Descripcion, RETENCIONES.cs_Correlativo  AS Correlativo, RETENCIONES.cs_Concepto, MA_PROVEEDORES.c_CodProveed AS CodProveedor FROM MA_CXP DEBITOS INNER JOIN MA_CXP COMPROBANTE ON COMPROBANTE.c_Documento = DEBITOS.c_Relacion AND COMPROBANTE.n_Total > 0 INNER JOIN MA_CXP CUENTA ON CUENTA.c_Documento = COMPROBANTE.c_Relacion AND CUENTA.c_Concepto = 'COM' AND CASE WHEN COMPROBANTE.n_Total < 0 THEN CASE WHEN CUENTA.c_Concepto = 'N_D' THEN 1 ELSE 0 END ELSE CASE WHEN COMPROBANTE.cs_Documento_Ret LIKE '%N_Dx%' THEN CASE WHEN CUENTA.c_Concepto = SUBSTRING(COMPROBANTE.cs_Documento_Ret, 5, 9999) THEN 1 ELSE 0 END ELSE 1 END END = 1 INNER JOIN MA_COMPRAS COMPRAS ON COMPRAS.c_Documento = CUENTA.c_Relacion AND COMPRAS.c_Concepto = 'COM' AND DEBITOS.c_Codigo = COMPRAS.c_CodProveedor INNER JOIN MA_PROVEEDORES ON MA_PROVEEDORES.c_CodProveed = COMPRAS.c_CodProveedor INNER JOIN MA_COMPRAS_RETENCIONES RETENCIONES ON RETENCIONES.cs_Documento = COMPRAS.c_Documento AND RETENCIONES.ns_Concepto = Debitos.CodConcepto AND RETENCIONES.ns_Monto > 0 WHERE (DEBITOS.c_Concepto = 'N_D') AND (COMPROBANTE.c_Concepto ='CMP') 
UNION
SELECT DISTINCT RETENCIONES.fs_Fecha_Hora, COMPROBANTE.c_Documento AS Documento, COMPROBANTE.c_Relacion AS Fac_Documento, CASE WHEN LTRIM(COMPROBANTE.cs_Rif_Prov) <> '' THEN COMPROBANTE.cs_Rif_Prov ELSE MA_PROVEEDORES.c_Descripcio END AS Proveedor, RETENCIONES.cs_Descripcion, RETENCIONES.cs_Correlativo AS Correlativo, RETENCIONES.cs_Concepto, MA_PROVEEDORES.c_CodProveed AS CodProveedor FROM MA_CXP DEBITOS INNER JOIN MA_PROVEEDORES ON MA_PROVEEDORES.c_CodProveed = DEBITOS.c_Codigo INNER JOIN MA_CXP COMPROBANTE ON COMPROBANTE.c_Documento = DEBITOS.c_Relacion AND COMPROBANTE.n_Total <> 0 INNER JOIN MA_CXP CUENTA ON CUENTA.c_Documento = COMPROBANTE.c_Relacion AND CUENTA.c_Concepto IN ('N_C', 'N_D') AND CASE WHEN COMPROBANTE.n_Total < 0 THEN CASE WHEN CUENTA.c_Concepto = 'N_D' THEN 1 ELSE 0 END ELSE CASE WHEN COMPROBANTE.cs_Documento_Ret LIKE '%N_Dx%' THEN CASE WHEN CUENTA.c_Concepto = SUBSTRING(COMPROBANTE.cs_Documento_Ret, 5, 9999) THEN 1 ELSE 0 END ELSE 1 END END = 1 INNER JOIN MA_COMPRAS_RETENCIONES RETENCIONES ON RETENCIONES.cs_Documento = COMPROBANTE.c_Relacion AND RETENCIONES.ns_Concepto = Debitos.CodConcepto AND RETENCIONES.cs_Concepto IN ('N_C', 'N_D') AND RETENCIONES.cs_Concepto = CUENTA.c_Concepto AND RETENCIONES.ns_Monto <> 0 WHERE (DEBITOS.c_Concepto = 'N_D') AND (COMPROBANTE.c_Concepto = 'CMP') 
) TB WHERE Proveedor LIKE '%' + @P1 + '%'
ORDER BY Documento DESC"
        CMD.Parameters.AddWithValue("@P1", PROVEEDOR)
        'EJECUTAMOS LA BUSQUEDA
        Using READER As SqlDataReader = CMD.ExecuteReader
            If READER.HasRows Then
                While READER.Read
                    UF_INICIAL.DATA_PRINCIPAL.Rows.Add()
                    UF_INICIAL.DATA_PRINCIPAL.Rows(CONTEO).Cells("FECHA").Value = FormatDateTime(READER("fs_Fecha_Hora"), DateFormat.ShortDate)
                    UF_INICIAL.DATA_PRINCIPAL.Rows(CONTEO).Cells("CORRELATIVO").Value = READER("Correlativo")
                    UF_INICIAL.DATA_PRINCIPAL.Rows(CONTEO).Cells("DOCUMENTO").Value = READER("Fac_Documento")
                    UF_INICIAL.DATA_PRINCIPAL.Rows(CONTEO).Cells("PROVEEDOR").Value = READER("Proveedor")
                    UF_INICIAL.DATA_PRINCIPAL.Rows(CONTEO).Cells("RETENCION").Value = READER("cs_Descripcion")
                    UF_INICIAL.DATA_PRINCIPAL.Rows(CONTEO).Cells("TIPO").Value = READER("cs_Concepto")
                    UF_INICIAL.DATA_PRINCIPAL.Rows(CONTEO).Cells("N_CAMPO").Value = READER("Documento")
                    CONTEO = CONTEO + 1
                End While
            End If
            CMD.Dispose()
        End Using
    End Sub
    Public Sub PROCEDIMIENTO_BUSCAR_RETENCION_DOCUMENTO(CONN As SqlConnection, DOCUMENTO As String)
        Dim CONTEO As Integer = 0
        CMD = New SqlCommand
        CMD.Connection = CONN
        CMD.CommandText = "SELECT * FROM (
SELECT DISTINCT RETENCIONES.fs_Fecha_Hora, COMPROBANTE.c_Documento AS Documento, COMPRAS.FacProveedor AS Fac_Documento, CASE WHEN LTRIM(COMPROBANTE.cs_Descripcion_Prov) <> '' THEN COMPROBANTE.cs_Descripcion_Prov ELSE MA_PROVEEDORES.c_Descripcio END AS Proveedor, RETENCIONES.cs_Descripcion, RETENCIONES.cs_Correlativo  AS Correlativo, RETENCIONES.cs_Concepto, MA_PROVEEDORES.c_CodProveed AS CodProveedor FROM MA_CXP DEBITOS INNER JOIN MA_CXP COMPROBANTE ON COMPROBANTE.c_Documento = DEBITOS.c_Relacion AND COMPROBANTE.n_Total > 0 INNER JOIN MA_CXP CUENTA ON CUENTA.c_Documento = COMPROBANTE.c_Relacion AND CUENTA.c_Concepto = 'COM' AND CASE WHEN COMPROBANTE.n_Total < 0 THEN CASE WHEN CUENTA.c_Concepto = 'N_D' THEN 1 ELSE 0 END ELSE CASE WHEN COMPROBANTE.cs_Documento_Ret LIKE '%N_Dx%' THEN CASE WHEN CUENTA.c_Concepto = SUBSTRING(COMPROBANTE.cs_Documento_Ret, 5, 9999) THEN 1 ELSE 0 END ELSE 1 END END = 1 INNER JOIN MA_COMPRAS COMPRAS ON COMPRAS.c_Documento = CUENTA.c_Relacion AND COMPRAS.c_Concepto = 'COM' AND DEBITOS.c_Codigo = COMPRAS.c_CodProveedor INNER JOIN MA_PROVEEDORES ON MA_PROVEEDORES.c_CodProveed = COMPRAS.c_CodProveedor INNER JOIN MA_COMPRAS_RETENCIONES RETENCIONES ON RETENCIONES.cs_Documento = COMPRAS.c_Documento AND RETENCIONES.ns_Concepto = Debitos.CodConcepto AND RETENCIONES.ns_Monto > 0 WHERE (DEBITOS.c_Concepto = 'N_D') AND (COMPROBANTE.c_Concepto ='CMP') 
UNION
SELECT DISTINCT RETENCIONES.fs_Fecha_Hora, COMPROBANTE.c_Documento AS Documento, COMPROBANTE.c_Relacion AS Fac_Documento, CASE WHEN LTRIM(COMPROBANTE.cs_Rif_Prov) <> '' THEN COMPROBANTE.cs_Rif_Prov ELSE MA_PROVEEDORES.c_Descripcio END AS Proveedor, RETENCIONES.cs_Descripcion, RETENCIONES.cs_Correlativo AS Correlativo, RETENCIONES.cs_Concepto, MA_PROVEEDORES.c_CodProveed AS CodProveedor FROM MA_CXP DEBITOS INNER JOIN MA_PROVEEDORES ON MA_PROVEEDORES.c_CodProveed = DEBITOS.c_Codigo INNER JOIN MA_CXP COMPROBANTE ON COMPROBANTE.c_Documento = DEBITOS.c_Relacion AND COMPROBANTE.n_Total <> 0 INNER JOIN MA_CXP CUENTA ON CUENTA.c_Documento = COMPROBANTE.c_Relacion AND CUENTA.c_Concepto IN ('N_C', 'N_D') AND CASE WHEN COMPROBANTE.n_Total < 0 THEN CASE WHEN CUENTA.c_Concepto = 'N_D' THEN 1 ELSE 0 END ELSE CASE WHEN COMPROBANTE.cs_Documento_Ret LIKE '%N_Dx%' THEN CASE WHEN CUENTA.c_Concepto = SUBSTRING(COMPROBANTE.cs_Documento_Ret, 5, 9999) THEN 1 ELSE 0 END ELSE 1 END END = 1 INNER JOIN MA_COMPRAS_RETENCIONES RETENCIONES ON RETENCIONES.cs_Documento = COMPROBANTE.c_Relacion AND RETENCIONES.ns_Concepto = Debitos.CodConcepto AND RETENCIONES.cs_Concepto IN ('N_C', 'N_D') AND RETENCIONES.cs_Concepto = CUENTA.c_Concepto AND RETENCIONES.ns_Monto <> 0 WHERE (DEBITOS.c_Concepto = 'N_D') AND (COMPROBANTE.c_Concepto = 'CMP') 
) TB WHERE Documento LIKE '%' + @P1 + '%' OR Fac_Documento LIKE '%' + @P2 + '%'
ORDER BY Documento DESC "
        With CMD.Parameters
            .AddWithValue("@P1", DOCUMENTO)
            .AddWithValue("@P2", DOCUMENTO)
        End With
        'EJECUTAMOS LA BUSQUEDA Y RELLENAMOS LOS DATOS.
        Using READER As SqlDataReader = CMD.ExecuteReader
            If READER.HasRows Then
                While READER.Read
                    UF_INICIAL.DATA_PRINCIPAL.Rows.Add()
                    UF_INICIAL.DATA_PRINCIPAL.Rows(CONTEO).Cells("FECHA").Value = FormatDateTime(READER("fs_Fecha_Hora"), DateFormat.ShortDate)
                    UF_INICIAL.DATA_PRINCIPAL.Rows(CONTEO).Cells("CORRELATIVO").Value = READER("Correlativo")
                    UF_INICIAL.DATA_PRINCIPAL.Rows(CONTEO).Cells("DOCUMENTO").Value = READER("Fac_Documento")
                    UF_INICIAL.DATA_PRINCIPAL.Rows(CONTEO).Cells("PROVEEDOR").Value = READER("Proveedor")
                    UF_INICIAL.DATA_PRINCIPAL.Rows(CONTEO).Cells("RETENCION").Value = READER("cs_Descripcion")
                    UF_INICIAL.DATA_PRINCIPAL.Rows(CONTEO).Cells("TIPO").Value = READER("cs_Concepto")
                    UF_INICIAL.DATA_PRINCIPAL.Rows(CONTEO).Cells("N_CAMPO").Value = READER("Documento")
                    CONTEO = CONTEO + 1
                End While
            End If
        End Using
        CMD.Dispose()
    End Sub



End Class
