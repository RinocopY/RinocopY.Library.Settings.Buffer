<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class TestApp
    Inherits System.Windows.Forms.Form

    'Das Formular überschreibt den Löschvorgang, um die Komponentenliste zu bereinigen.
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

    'Wird vom Windows Form-Designer benötigt.
    Private components As System.ComponentModel.IContainer

    'Hinweis: Die folgende Prozedur ist für den Windows Form-Designer erforderlich.
    'Das Bearbeiten ist mit dem Windows Form-Designer möglich.
    'Das Bearbeiten mit dem Code-Editor ist nicht möglich.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.grpOutput = New System.Windows.Forms.GroupBox()
        Me.txtOutput = New System.Windows.Forms.TextBox()
        Me.btnClearOutput = New System.Windows.Forms.Button()
        Me.btnRun = New System.Windows.Forms.Button()
        Me.grpValue = New System.Windows.Forms.GroupBox()
        Me.lblValueName = New System.Windows.Forms.Label()
        Me.txtValueName = New System.Windows.Forms.TextBox()
        Me.lblValueData = New System.Windows.Forms.Label()
        Me.txtValueData = New System.Windows.Forms.TextBox()
        Me.lblValueKind = New System.Windows.Forms.Label()
        Me.cboValueKind = New System.Windows.Forms.ComboBox()
        Me.grpTarget = New System.Windows.Forms.GroupBox()
        Me.lblKeyPath = New System.Windows.Forms.Label()
        Me.txtKeyPath = New System.Windows.Forms.TextBox()
        Me.lblBufferState = New System.Windows.Forms.Label()
        Me.lblBufferStateValue = New System.Windows.Forms.Label()
        Me.grpNavigation = New System.Windows.Forms.GroupBox()
        Me.lblCategory = New System.Windows.Forms.Label()
        Me.lstCategory = New System.Windows.Forms.ListBox()
        Me.lblFunction = New System.Windows.Forms.Label()
        Me.lstFunction = New System.Windows.Forms.ListBox()
        Me.pnlHeader = New System.Windows.Forms.Panel()
        Me.lblTitle = New System.Windows.Forms.Label()
        Me.lblSubtitle = New System.Windows.Forms.Label()
        Me.lblStatus = New System.Windows.Forms.Label()
        Me.grpOutput.SuspendLayout()
        Me.grpValue.SuspendLayout()
        Me.grpTarget.SuspendLayout()
        Me.grpNavigation.SuspendLayout()
        Me.pnlHeader.SuspendLayout()
        Me.SuspendLayout()
        '
        'grpOutput
        '
        Me.grpOutput.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.grpOutput.Controls.Add(Me.txtOutput)
        Me.grpOutput.Location = New System.Drawing.Point(232, 264)
        Me.grpOutput.Name = "grpOutput"
        Me.grpOutput.Size = New System.Drawing.Size(540, 285)
        Me.grpOutput.TabIndex = 13
        Me.grpOutput.TabStop = False
        Me.grpOutput.Text = "Rückmeldung"
        '
        'txtOutput
        '
        Me.txtOutput.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtOutput.Font = New System.Drawing.Font("Consolas", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtOutput.Location = New System.Drawing.Point(15, 24)
        Me.txtOutput.Multiline = True
        Me.txtOutput.Name = "txtOutput"
        Me.txtOutput.ReadOnly = True
        Me.txtOutput.ScrollBars = System.Windows.Forms.ScrollBars.Both
        Me.txtOutput.Size = New System.Drawing.Size(510, 245)
        Me.txtOutput.TabIndex = 0
        Me.txtOutput.WordWrap = False
        '
        'btnClearOutput
        '
        Me.btnClearOutput.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnClearOutput.Location = New System.Drawing.Point(120, 460)
        Me.btnClearOutput.Name = "btnClearOutput"
        Me.btnClearOutput.Size = New System.Drawing.Size(86, 34)
        Me.btnClearOutput.TabIndex = 12
        Me.btnClearOutput.Text = "Ausgabe löschen"
        Me.btnClearOutput.UseVisualStyleBackColor = True
        '
        'btnRun
        '
        Me.btnRun.BackColor = System.Drawing.Color.Gainsboro
        Me.btnRun.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnRun.Location = New System.Drawing.Point(27, 460)
        Me.btnRun.Name = "btnRun"
        Me.btnRun.Size = New System.Drawing.Size(86, 34)
        Me.btnRun.TabIndex = 11
        Me.btnRun.Text = "Test starten"
        Me.btnRun.UseVisualStyleBackColor = False
        '
        'grpValue
        '
        Me.grpValue.Controls.Add(Me.lblValueName)
        Me.grpValue.Controls.Add(Me.txtValueName)
        Me.grpValue.Controls.Add(Me.lblValueData)
        Me.grpValue.Controls.Add(Me.txtValueData)
        Me.grpValue.Controls.Add(Me.lblValueKind)
        Me.grpValue.Controls.Add(Me.cboValueKind)
        Me.grpValue.Location = New System.Drawing.Point(232, 178)
        Me.grpValue.Name = "grpValue"
        Me.grpValue.Size = New System.Drawing.Size(540, 76)
        Me.grpValue.TabIndex = 10
        Me.grpValue.TabStop = False
        Me.grpValue.Text = "Wertdaten"
        '
        'lblValueName
        '
        Me.lblValueName.AutoSize = True
        Me.lblValueName.Location = New System.Drawing.Point(14, 23)
        Me.lblValueName.Name = "lblValueName"
        Me.lblValueName.Size = New System.Drawing.Size(61, 13)
        Me.lblValueName.TabIndex = 0
        Me.lblValueName.Text = "ValueName"
        '
        'txtValueName
        '
        Me.txtValueName.Location = New System.Drawing.Point(100, 20)
        Me.txtValueName.Name = "txtValueName"
        Me.txtValueName.Size = New System.Drawing.Size(150, 20)
        Me.txtValueName.TabIndex = 1
        '
        'lblValueData
        '
        Me.lblValueData.AutoSize = True
        Me.lblValueData.Location = New System.Drawing.Point(280, 23)
        Me.lblValueData.Name = "lblValueData"
        Me.lblValueData.Size = New System.Drawing.Size(61, 13)
        Me.lblValueData.TabIndex = 2
        Me.lblValueData.Text = "ValueData"
        '
        'txtValueData
        '
        Me.txtValueData.Location = New System.Drawing.Point(360, 20)
        Me.txtValueData.Name = "txtValueData"
        Me.txtValueData.Size = New System.Drawing.Size(160, 20)
        Me.txtValueData.TabIndex = 3
        '
        'lblValueKind
        '
        Me.lblValueKind.AutoSize = True
        Me.lblValueKind.Location = New System.Drawing.Point(14, 49)
        Me.lblValueKind.Name = "lblValueKind"
        Me.lblValueKind.Size = New System.Drawing.Size(61, 13)
        Me.lblValueKind.TabIndex = 4
        Me.lblValueKind.Text = "ValueKind"
        '
        'cboValueKind
        '
        Me.cboValueKind.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboValueKind.FormattingEnabled = True
        Me.cboValueKind.Items.AddRange(New Object() {"String", "ExpandString", "Binary", "DWord", "MultiString", "QWord"})
        Me.cboValueKind.Location = New System.Drawing.Point(100, 46)
        Me.cboValueKind.Name = "cboValueKind"
        Me.cboValueKind.Size = New System.Drawing.Size(150, 21)
        Me.cboValueKind.TabIndex = 5
        '
        'grpTarget
        '
        Me.grpTarget.Controls.Add(Me.lblKeyPath)
        Me.grpTarget.Controls.Add(Me.txtKeyPath)
        Me.grpTarget.Controls.Add(Me.lblBufferState)
        Me.grpTarget.Controls.Add(Me.lblBufferStateValue)
        Me.grpTarget.Location = New System.Drawing.Point(232, 92)
        Me.grpTarget.Name = "grpTarget"
        Me.grpTarget.Size = New System.Drawing.Size(540, 76)
        Me.grpTarget.TabIndex = 9
        Me.grpTarget.TabStop = False
        Me.grpTarget.Text = "Puffer und Schlüssel"
        '
        'lblKeyPath
        '
        Me.lblKeyPath.AutoSize = True
        Me.lblKeyPath.Location = New System.Drawing.Point(14, 23)
        Me.lblKeyPath.Name = "lblKeyPath"
        Me.lblKeyPath.Size = New System.Drawing.Size(49, 13)
        Me.lblKeyPath.TabIndex = 0
        Me.lblKeyPath.Text = "KeyPath"
        '
        'txtKeyPath
        '
        Me.txtKeyPath.Location = New System.Drawing.Point(100, 20)
        Me.txtKeyPath.Name = "txtKeyPath"
        Me.txtKeyPath.Size = New System.Drawing.Size(420, 20)
        Me.txtKeyPath.TabIndex = 1
        '
        'lblBufferState
        '
        Me.lblBufferState.AutoSize = True
        Me.lblBufferState.Location = New System.Drawing.Point(14, 50)
        Me.lblBufferState.Name = "lblBufferState"
        Me.lblBufferState.Size = New System.Drawing.Size(73, 13)
        Me.lblBufferState.TabIndex = 2
        Me.lblBufferState.Text = "Pufferstand"
        '
        'lblBufferStateValue
        '
        Me.lblBufferStateValue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lblBufferStateValue.Location = New System.Drawing.Point(100, 47)
        Me.lblBufferStateValue.Name = "lblBufferStateValue"
        Me.lblBufferStateValue.Size = New System.Drawing.Size(420, 21)
        Me.lblBufferStateValue.TabIndex = 3
        Me.lblBufferStateValue.Text = "Nicht erstellt"
        Me.lblBufferStateValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'grpNavigation
        '
        Me.grpNavigation.Controls.Add(Me.lblCategory)
        Me.grpNavigation.Controls.Add(Me.lstCategory)
        Me.grpNavigation.Controls.Add(Me.lblFunction)
        Me.grpNavigation.Controls.Add(Me.lstFunction)
        Me.grpNavigation.Location = New System.Drawing.Point(12, 92)
        Me.grpNavigation.Name = "grpNavigation"
        Me.grpNavigation.Size = New System.Drawing.Size(210, 220)
        Me.grpNavigation.TabIndex = 8
        Me.grpNavigation.TabStop = False
        Me.grpNavigation.Text = "Funktion auswählen"
        '
        'lblCategory
        '
        Me.lblCategory.AutoSize = True
        Me.lblCategory.Location = New System.Drawing.Point(10, 24)
        Me.lblCategory.Name = "lblCategory"
        Me.lblCategory.Size = New System.Drawing.Size(49, 13)
        Me.lblCategory.TabIndex = 0
        Me.lblCategory.Text = "Bereich"
        '
        'lstCategory
        '
        Me.lstCategory.FormattingEnabled = True
        Me.lstCategory.IntegralHeight = False
        Me.lstCategory.Items.AddRange(New Object() {"Buffer", "Key", "Value"})
        Me.lstCategory.Location = New System.Drawing.Point(15, 42)
        Me.lstCategory.Name = "lstCategory"
        Me.lstCategory.Size = New System.Drawing.Size(178, 62)
        Me.lstCategory.TabIndex = 1
        '
        'lblFunction
        '
        Me.lblFunction.AutoSize = True
        Me.lblFunction.Location = New System.Drawing.Point(10, 116)
        Me.lblFunction.Name = "lblFunction"
        Me.lblFunction.Size = New System.Drawing.Size(55, 13)
        Me.lblFunction.TabIndex = 2
        Me.lblFunction.Text = "Funktion"
        '
        'lstFunction
        '
        Me.lstFunction.FormattingEnabled = True
        Me.lstFunction.IntegralHeight = False
        Me.lstFunction.Location = New System.Drawing.Point(15, 134)
        Me.lstFunction.Name = "lstFunction"
        Me.lstFunction.Size = New System.Drawing.Size(178, 68)
        Me.lstFunction.TabIndex = 3
        '
        'pnlHeader
        '
        Me.pnlHeader.BackColor = System.Drawing.Color.White
        Me.pnlHeader.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlHeader.Controls.Add(Me.lblTitle)
        Me.pnlHeader.Controls.Add(Me.lblSubtitle)
        Me.pnlHeader.Controls.Add(Me.lblStatus)
        Me.pnlHeader.Location = New System.Drawing.Point(12, 12)
        Me.pnlHeader.Name = "pnlHeader"
        Me.pnlHeader.Size = New System.Drawing.Size(760, 70)
        Me.pnlHeader.TabIndex = 7
        '
        'lblTitle
        '
        Me.lblTitle.AutoSize = True
        Me.lblTitle.Font = New System.Drawing.Font("Segoe UI", 13.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTitle.Location = New System.Drawing.Point(12, 8)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(226, 25)
        Me.lblTitle.TabIndex = 0
        Me.lblTitle.Text = "RinocopY Buffer TestApp"
        '
        'lblSubtitle
        '
        Me.lblSubtitle.AutoSize = True
        Me.lblSubtitle.ForeColor = System.Drawing.Color.DimGray
        Me.lblSubtitle.Location = New System.Drawing.Point(14, 40)
        Me.lblSubtitle.Name = "lblSubtitle"
        Me.lblSubtitle.Size = New System.Drawing.Size(403, 13)
        Me.lblSubtitle.TabIndex = 1
        Me.lblSubtitle.Text = "Gezielte Einzeltests für den Settings-Puffer, Schlüssel und Werte."
        '
        'lblStatus
        '
        Me.lblStatus.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblStatus.BackColor = System.Drawing.Color.Gainsboro
        Me.lblStatus.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lblStatus.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblStatus.Location = New System.Drawing.Point(632, 16)
        Me.lblStatus.Name = "lblStatus"
        Me.lblStatus.Size = New System.Drawing.Size(110, 34)
        Me.lblStatus.TabIndex = 2
        Me.lblStatus.Text = "Bereit"
        Me.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'TestApp
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(784, 561)
        Me.Controls.Add(Me.grpOutput)
        Me.Controls.Add(Me.btnClearOutput)
        Me.Controls.Add(Me.btnRun)
        Me.Controls.Add(Me.grpValue)
        Me.Controls.Add(Me.grpTarget)
        Me.Controls.Add(Me.grpNavigation)
        Me.Controls.Add(Me.pnlHeader)
        Me.Font = New System.Drawing.Font("Consolas", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.Name = "TestApp"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "TestApp"
        Me.grpOutput.ResumeLayout(False)
        Me.grpOutput.PerformLayout()
        Me.grpValue.ResumeLayout(False)
        Me.grpValue.PerformLayout()
        Me.grpTarget.ResumeLayout(False)
        Me.grpTarget.PerformLayout()
        Me.grpNavigation.ResumeLayout(False)
        Me.grpNavigation.PerformLayout()
        Me.pnlHeader.ResumeLayout(False)
        Me.pnlHeader.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents grpOutput As GroupBox
    Friend WithEvents txtOutput As TextBox
    Friend WithEvents btnClearOutput As Button
    Friend WithEvents btnRun As Button
    Friend WithEvents grpValue As GroupBox
    Friend WithEvents lblValueName As Label
    Friend WithEvents txtValueName As TextBox
    Friend WithEvents lblValueData As Label
    Friend WithEvents txtValueData As TextBox
    Friend WithEvents lblValueKind As Label
    Friend WithEvents cboValueKind As ComboBox
    Friend WithEvents grpTarget As GroupBox
    Friend WithEvents lblKeyPath As Label
    Friend WithEvents txtKeyPath As TextBox
    Friend WithEvents lblBufferState As Label
    Friend WithEvents lblBufferStateValue As Label
    Friend WithEvents grpNavigation As GroupBox
    Friend WithEvents lblCategory As Label
    Friend WithEvents lstCategory As ListBox
    Friend WithEvents lblFunction As Label
    Friend WithEvents lstFunction As ListBox
    Friend WithEvents pnlHeader As Panel
    Friend WithEvents lblTitle As Label
    Friend WithEvents lblSubtitle As Label
    Friend WithEvents lblStatus As Label
End Class