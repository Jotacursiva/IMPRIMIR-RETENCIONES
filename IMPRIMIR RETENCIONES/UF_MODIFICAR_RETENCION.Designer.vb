<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class UF_MODIFICAR_RETENCION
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(UF_MODIFICAR_RETENCION))
        Me.DATA_PRINCIPAL = New System.Windows.Forms.DataGridView()
        Me.MONTO_TOTAL = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.EXENTO = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.BASE_IMPONIBLE = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.IMPUESTO = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.RETENIDO = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ToolStrip1 = New System.Windows.Forms.ToolStrip()
        Me.ToolStripButton1 = New System.Windows.Forms.ToolStripButton()
        Me.ToolStripSeparator1 = New System.Windows.Forms.ToolStripSeparator()
        Me.ToolStripButton2 = New System.Windows.Forms.ToolStripButton()
        Me.LB_FACTURA = New System.Windows.Forms.Label()
        Me.TB_FACTURA = New System.Windows.Forms.TextBox()
        Me.LB_CONTROL = New System.Windows.Forms.Label()
        Me.TB_CONTROL = New System.Windows.Forms.TextBox()
        CType(Me.DATA_PRINCIPAL, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.ToolStrip1.SuspendLayout()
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
        Me.DATA_PRINCIPAL.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.MONTO_TOTAL, Me.EXENTO, Me.BASE_IMPONIBLE, Me.IMPUESTO, Me.RETENIDO})
        Me.DATA_PRINCIPAL.Location = New System.Drawing.Point(12, 104)
        Me.DATA_PRINCIPAL.Name = "DATA_PRINCIPAL"
        Me.DATA_PRINCIPAL.Size = New System.Drawing.Size(652, 116)
        Me.DATA_PRINCIPAL.TabIndex = 0
        '
        'MONTO_TOTAL
        '
        Me.MONTO_TOTAL.HeaderText = "MONTO TOTAL"
        Me.MONTO_TOTAL.Name = "MONTO_TOTAL"
        '
        'EXENTO
        '
        Me.EXENTO.HeaderText = "EXENTO"
        Me.EXENTO.Name = "EXENTO"
        '
        'BASE_IMPONIBLE
        '
        Me.BASE_IMPONIBLE.HeaderText = "BASE IMPONIBLE"
        Me.BASE_IMPONIBLE.Name = "BASE_IMPONIBLE"
        '
        'IMPUESTO
        '
        Me.IMPUESTO.HeaderText = "IMPUESTO"
        Me.IMPUESTO.Name = "IMPUESTO"
        '
        'RETENIDO
        '
        Me.RETENIDO.HeaderText = "RETENIDO"
        Me.RETENIDO.Name = "RETENIDO"
        '
        'ToolStrip1
        '
        Me.ToolStrip1.BackColor = System.Drawing.Color.Transparent
        Me.ToolStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ToolStripButton1, Me.ToolStripSeparator1, Me.ToolStripButton2})
        Me.ToolStrip1.Location = New System.Drawing.Point(0, 0)
        Me.ToolStrip1.Name = "ToolStrip1"
        Me.ToolStrip1.Size = New System.Drawing.Size(676, 54)
        Me.ToolStrip1.TabIndex = 1
        Me.ToolStrip1.Text = "ToolStrip1"
        '
        'ToolStripButton1
        '
        Me.ToolStripButton1.Image = CType(resources.GetObject("ToolStripButton1.Image"), System.Drawing.Image)
        Me.ToolStripButton1.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None
        Me.ToolStripButton1.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.ToolStripButton1.Name = "ToolStripButton1"
        Me.ToolStripButton1.Size = New System.Drawing.Size(62, 51)
        Me.ToolStripButton1.Text = "GENERAR"
        Me.ToolStripButton1.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'ToolStripSeparator1
        '
        Me.ToolStripSeparator1.Name = "ToolStripSeparator1"
        Me.ToolStripSeparator1.Size = New System.Drawing.Size(6, 54)
        '
        'ToolStripButton2
        '
        Me.ToolStripButton2.Image = CType(resources.GetObject("ToolStripButton2.Image"), System.Drawing.Image)
        Me.ToolStripButton2.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None
        Me.ToolStripButton2.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.ToolStripButton2.Name = "ToolStripButton2"
        Me.ToolStripButton2.Size = New System.Drawing.Size(66, 51)
        Me.ToolStripButton2.Text = "REGRESAR"
        Me.ToolStripButton2.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'LB_FACTURA
        '
        Me.LB_FACTURA.AutoSize = True
        Me.LB_FACTURA.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LB_FACTURA.Location = New System.Drawing.Point(12, 76)
        Me.LB_FACTURA.Name = "LB_FACTURA"
        Me.LB_FACTURA.Size = New System.Drawing.Size(82, 15)
        Me.LB_FACTURA.TabIndex = 2
        Me.LB_FACTURA.Text = "N FACTURA"
        '
        'TB_FACTURA
        '
        Me.TB_FACTURA.Location = New System.Drawing.Point(100, 71)
        Me.TB_FACTURA.Name = "TB_FACTURA"
        Me.TB_FACTURA.Size = New System.Drawing.Size(184, 20)
        Me.TB_FACTURA.TabIndex = 3
        '
        'LB_CONTROL
        '
        Me.LB_CONTROL.AutoSize = True
        Me.LB_CONTROL.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LB_CONTROL.Location = New System.Drawing.Point(377, 76)
        Me.LB_CONTROL.Name = "LB_CONTROL"
        Me.LB_CONTROL.Size = New System.Drawing.Size(86, 15)
        Me.LB_CONTROL.TabIndex = 4
        Me.LB_CONTROL.Text = "N CONTROL"
        '
        'TB_CONTROL
        '
        Me.TB_CONTROL.Location = New System.Drawing.Point(465, 71)
        Me.TB_CONTROL.Name = "TB_CONTROL"
        Me.TB_CONTROL.Size = New System.Drawing.Size(184, 20)
        Me.TB_CONTROL.TabIndex = 5
        '
        'UF_MODIFICAR_RETENCION
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(676, 232)
        Me.Controls.Add(Me.TB_CONTROL)
        Me.Controls.Add(Me.LB_CONTROL)
        Me.Controls.Add(Me.TB_FACTURA)
        Me.Controls.Add(Me.LB_FACTURA)
        Me.Controls.Add(Me.ToolStrip1)
        Me.Controls.Add(Me.DATA_PRINCIPAL)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "UF_MODIFICAR_RETENCION"
        Me.ShowIcon = False
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "MODIFICAR RETENCION"
        CType(Me.DATA_PRINCIPAL, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ToolStrip1.ResumeLayout(False)
        Me.ToolStrip1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents DATA_PRINCIPAL As DataGridView
    Friend WithEvents MONTO_TOTAL As DataGridViewTextBoxColumn
    Friend WithEvents EXENTO As DataGridViewTextBoxColumn
    Friend WithEvents BASE_IMPONIBLE As DataGridViewTextBoxColumn
    Friend WithEvents IMPUESTO As DataGridViewTextBoxColumn
    Friend WithEvents RETENIDO As DataGridViewTextBoxColumn
    Friend WithEvents ToolStrip1 As ToolStrip
    Friend WithEvents ToolStripButton1 As ToolStripButton
    Friend WithEvents ToolStripSeparator1 As ToolStripSeparator
    Friend WithEvents ToolStripButton2 As ToolStripButton
    Friend WithEvents LB_FACTURA As Label
    Friend WithEvents TB_FACTURA As TextBox
    Friend WithEvents LB_CONTROL As Label
    Friend WithEvents TB_CONTROL As TextBox
End Class
