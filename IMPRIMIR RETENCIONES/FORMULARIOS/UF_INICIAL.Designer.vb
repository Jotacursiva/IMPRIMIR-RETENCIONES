<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class UF_INICIAL
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.DATA_PRINCIPAL = New System.Windows.Forms.DataGridView()
        Me.Panel_OPCIONES_BUSQUEDA = New System.Windows.Forms.Panel()
        Me.TB_BUSQUEDA = New System.Windows.Forms.TextBox()
        Me.RB_PROVEEDOR = New System.Windows.Forms.RadioButton()
        Me.RB_DOCUMENTO = New System.Windows.Forms.RadioButton()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.LB_EMPRESA = New System.Windows.Forms.Label()
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.FECHA = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.CORRELATIVO = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DOCUMENTO = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.PROVEEDOR = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.RETENCION = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.TIPO = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.N_CAMPO = New System.Windows.Forms.DataGridViewTextBoxColumn()
        CType(Me.DATA_PRINCIPAL, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel_OPCIONES_BUSQUEDA.SuspendLayout()
        Me.SuspendLayout()
        '
        'DATA_PRINCIPAL
        '
        Me.DATA_PRINCIPAL.AllowUserToAddRows = False
        Me.DATA_PRINCIPAL.AllowUserToDeleteRows = False
        Me.DATA_PRINCIPAL.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DATA_PRINCIPAL.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.DATA_PRINCIPAL.BackgroundColor = System.Drawing.Color.White
        Me.DATA_PRINCIPAL.ClipboardCopyMode = System.Windows.Forms.DataGridViewClipboardCopyMode.Disable
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.ActiveCaptionText
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DATA_PRINCIPAL.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle2
        Me.DATA_PRINCIPAL.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.DATA_PRINCIPAL.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.FECHA, Me.CORRELATIVO, Me.DOCUMENTO, Me.PROVEEDOR, Me.RETENCION, Me.TIPO, Me.N_CAMPO})
        Me.DATA_PRINCIPAL.GridColor = System.Drawing.Color.Black
        Me.DATA_PRINCIPAL.Location = New System.Drawing.Point(1, 46)
        Me.DATA_PRINCIPAL.MultiSelect = False
        Me.DATA_PRINCIPAL.Name = "DATA_PRINCIPAL"
        Me.DATA_PRINCIPAL.ReadOnly = True
        Me.DATA_PRINCIPAL.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.DATA_PRINCIPAL.Size = New System.Drawing.Size(818, 242)
        Me.DATA_PRINCIPAL.TabIndex = 0
        '
        'Panel_OPCIONES_BUSQUEDA
        '
        Me.Panel_OPCIONES_BUSQUEDA.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.Panel_OPCIONES_BUSQUEDA.BackColor = System.Drawing.SystemColors.Window
        Me.Panel_OPCIONES_BUSQUEDA.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel_OPCIONES_BUSQUEDA.Controls.Add(Me.TB_BUSQUEDA)
        Me.Panel_OPCIONES_BUSQUEDA.Controls.Add(Me.RB_PROVEEDOR)
        Me.Panel_OPCIONES_BUSQUEDA.Controls.Add(Me.RB_DOCUMENTO)
        Me.Panel_OPCIONES_BUSQUEDA.Location = New System.Drawing.Point(44, 293)
        Me.Panel_OPCIONES_BUSQUEDA.Name = "Panel_OPCIONES_BUSQUEDA"
        Me.Panel_OPCIONES_BUSQUEDA.Size = New System.Drawing.Size(424, 75)
        Me.Panel_OPCIONES_BUSQUEDA.TabIndex = 1
        '
        'TB_BUSQUEDA
        '
        Me.TB_BUSQUEDA.Location = New System.Drawing.Point(145, 35)
        Me.TB_BUSQUEDA.Name = "TB_BUSQUEDA"
        Me.TB_BUSQUEDA.Size = New System.Drawing.Size(269, 20)
        Me.TB_BUSQUEDA.TabIndex = 3
        '
        'RB_PROVEEDOR
        '
        Me.RB_PROVEEDOR.AutoSize = True
        Me.RB_PROVEEDOR.Checked = True
        Me.RB_PROVEEDOR.Location = New System.Drawing.Point(15, 38)
        Me.RB_PROVEEDOR.Name = "RB_PROVEEDOR"
        Me.RB_PROVEEDOR.Size = New System.Drawing.Size(93, 17)
        Me.RB_PROVEEDOR.TabIndex = 1
        Me.RB_PROVEEDOR.TabStop = True
        Me.RB_PROVEEDOR.Text = "PROVEEDOR"
        Me.RB_PROVEEDOR.UseVisualStyleBackColor = True
        '
        'RB_DOCUMENTO
        '
        Me.RB_DOCUMENTO.AutoSize = True
        Me.RB_DOCUMENTO.Location = New System.Drawing.Point(15, 15)
        Me.RB_DOCUMENTO.Name = "RB_DOCUMENTO"
        Me.RB_DOCUMENTO.Size = New System.Drawing.Size(95, 17)
        Me.RB_DOCUMENTO.TabIndex = 0
        Me.RB_DOCUMENTO.TabStop = True
        Me.RB_DOCUMENTO.Text = "DOCUMENTO"
        Me.RB_DOCUMENTO.UseVisualStyleBackColor = True
        '
        'Panel1
        '
        Me.Panel1.Location = New System.Drawing.Point(-2, 45)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(46, 242)
        Me.Panel1.TabIndex = 2
        '
        'LB_EMPRESA
        '
        Me.LB_EMPRESA.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.LB_EMPRESA.AutoSize = True
        Me.LB_EMPRESA.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LB_EMPRESA.Location = New System.Drawing.Point(539, 352)
        Me.LB_EMPRESA.Name = "LB_EMPRESA"
        Me.LB_EMPRESA.Size = New System.Drawing.Size(85, 16)
        Me.LB_EMPRESA.TabIndex = 3
        Me.LB_EMPRESA.Text = "SERVIDOR"
        '
        'Timer1
        '
        Me.Timer1.Enabled = True
        Me.Timer1.Interval = 10
        '
        'FECHA
        '
        Me.FECHA.FillWeight = 60.0!
        Me.FECHA.HeaderText = "FECHA"
        Me.FECHA.Name = "FECHA"
        Me.FECHA.ReadOnly = True
        '
        'CORRELATIVO
        '
        Me.CORRELATIVO.FillWeight = 110.0!
        Me.CORRELATIVO.HeaderText = "CORRELATIVO"
        Me.CORRELATIVO.Name = "CORRELATIVO"
        Me.CORRELATIVO.ReadOnly = True
        '
        'DOCUMENTO
        '
        Me.DOCUMENTO.HeaderText = "DOCUMENTO"
        Me.DOCUMENTO.Name = "DOCUMENTO"
        Me.DOCUMENTO.ReadOnly = True
        '
        'PROVEEDOR
        '
        Me.PROVEEDOR.FillWeight = 150.0!
        Me.PROVEEDOR.HeaderText = "PROVEEDOR"
        Me.PROVEEDOR.Name = "PROVEEDOR"
        Me.PROVEEDOR.ReadOnly = True
        '
        'RETENCION
        '
        Me.RETENCION.FillWeight = 180.0!
        Me.RETENCION.HeaderText = "RETENCION"
        Me.RETENCION.Name = "RETENCION"
        Me.RETENCION.ReadOnly = True
        '
        'TIPO
        '
        Me.TIPO.FillWeight = 90.0!
        Me.TIPO.HeaderText = "TIPO"
        Me.TIPO.Name = "TIPO"
        Me.TIPO.ReadOnly = True
        '
        'N_CAMPO
        '
        Me.N_CAMPO.FillWeight = 85.0!
        Me.N_CAMPO.HeaderText = "N CAMPO"
        Me.N_CAMPO.Name = "N_CAMPO"
        Me.N_CAMPO.ReadOnly = True
        '
        'UF_INICIAL
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(822, 377)
        Me.Controls.Add(Me.LB_EMPRESA)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.Panel_OPCIONES_BUSQUEDA)
        Me.Controls.Add(Me.DATA_PRINCIPAL)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "UF_INICIAL"
        Me.ShowIcon = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "RETENCIONES IVA"
        CType(Me.DATA_PRINCIPAL, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel_OPCIONES_BUSQUEDA.ResumeLayout(False)
        Me.Panel_OPCIONES_BUSQUEDA.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents DATA_PRINCIPAL As DataGridView
    Friend WithEvents Panel_OPCIONES_BUSQUEDA As Panel
    Friend WithEvents RB_DOCUMENTO As RadioButton
    Friend WithEvents TB_BUSQUEDA As TextBox
    Friend WithEvents RB_PROVEEDOR As RadioButton
    Friend WithEvents Panel1 As Panel
    Friend WithEvents LB_EMPRESA As Label
    Friend WithEvents Timer1 As Timer
    Friend WithEvents FECHA As DataGridViewTextBoxColumn
    Friend WithEvents CORRELATIVO As DataGridViewTextBoxColumn
    Friend WithEvents DOCUMENTO As DataGridViewTextBoxColumn
    Friend WithEvents PROVEEDOR As DataGridViewTextBoxColumn
    Friend WithEvents RETENCION As DataGridViewTextBoxColumn
    Friend WithEvents TIPO As DataGridViewTextBoxColumn
    Friend WithEvents N_CAMPO As DataGridViewTextBoxColumn
End Class
