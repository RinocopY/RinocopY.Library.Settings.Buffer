' ================================================================================
' RinocopY.Library.Settings.Buffer.TestApp
' Copyright (c) 2026 Severino Remus / RinocopY
' Alle Rechte vorbehalten. / All rights reserved.
'
' Diese Datei ist Bestandteil von RinocopY.Library.Settings.Buffer.TestApp.
' Weitere Informationen befinden sich in der Datei LICENSE.md.
'
' This file is part of RinocopY.Library.Settings.Buffer.TestApp.
' For more information, see the LICENSE.md file.
' ================================================================================

Public Class TestApp

    Private _BufferSettings_ As System.Collections.Generic.Dictionary(Of String, System.Collections.Generic.Dictionary(Of String, System.Collections.Generic.Dictionary(Of String, Object))) = Nothing

    Private Sub TestApp_Load(sender As Object, e As System.EventArgs) Handles MyBase.Load

        cboValueKind.SelectedIndex = 0

        txtKeyPath.Text = "\Test1\Test2"

        txtValueName.Text = "DemoValue"

        txtValueData.Text = "DemoData"

        lstCategory.SelectedIndex = 0

        lblStatus.Text = "Bereit"

        lblBufferStateValue.Text = "Nicht erstellt"

    End Sub

    Private Sub lstCategory_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles lstCategory.SelectedIndexChanged

        lstFunction.Items.Clear()

        Select Case lstCategory.Text

            Case "Buffer"

                lstFunction.Items.Add("Buffer.Create")

                lstFunction.Items.Add("Buffer.Clear")

                lstFunction.Items.Add("Buffer.Clone")

            Case "Key"

                lstFunction.Items.Add("Key.Create")

                lstFunction.Items.Add("Key.Exists")

                lstFunction.Items.Add("Key.GetSubKeyNames")

                lstFunction.Items.Add("Key.GetSubKeyCount")

                lstFunction.Items.Add("Key.Delete")

                lstFunction.Items.Add("Key.DeleteTree")

            Case "Value"

                lstFunction.Items.Add("Value.Set")

                lstFunction.Items.Add("Value.Get")

                lstFunction.Items.Add("Value.GetValueKind")

                lstFunction.Items.Add("Value.Exists")

                lstFunction.Items.Add("Value.GetValueNames")

                lstFunction.Items.Add("Value.GetValueCount")

                lstFunction.Items.Add("Value.Delete")

        End Select

        If lstFunction.Items.Count > 0 = True Then

            lstFunction.SelectedIndex = 0

        End If

    End Sub

    Private Sub btnRun_Click(sender As Object, e As System.EventArgs) Handles btnRun.Click

        Dim _LineBreak_ As String = System.Environment.NewLine

        Dim _DisplayValue_ As Object = Nothing

        Dim _KeyPath_ As String = txtKeyPath.Text

        Dim _ValueName_ As String = txtValueName.Text

        Dim _ValueData_ As Object = txtValueData.Text

        Dim _ValueKind_ As Global.RinocopY.Library.Settings.Buffer.ValueKind = Global.RinocopY.Library.Settings.Buffer.ValueKind.String

        txtOutput.Clear()

        lblStatus.Text = "Läuft"

        txtOutput.AppendText("RinocopY.Library.Settings.Buffer" & _LineBreak_)

        txtOutput.AppendText("============================================================" & _LineBreak_)

        txtOutput.AppendText("Funktion: " & lstFunction.Text & _LineBreak_)

        txtOutput.AppendText(_LineBreak_)

        txtOutput.AppendText("Operation:" & _LineBreak_)

        Try

            If cboValueKind.Text = "ExpandString" = True Then

                _ValueKind_ = Global.RinocopY.Library.Settings.Buffer.ValueKind.ExpandString

            End If

            If cboValueKind.Text = "Binary" = True Then

                _ValueKind_ = Global.RinocopY.Library.Settings.Buffer.ValueKind.Binary

                _ValueData_ = System.Text.Encoding.UTF8.GetBytes(txtValueData.Text)

            End If

            If cboValueKind.Text = "DWord" = True Then

                _ValueKind_ = Global.RinocopY.Library.Settings.Buffer.ValueKind.DWord

                _ValueData_ = System.Int32.Parse(txtValueData.Text)

            End If

            If cboValueKind.Text = "MultiString" = True Then

                _ValueKind_ = Global.RinocopY.Library.Settings.Buffer.ValueKind.MultiString

                _ValueData_ = txtValueData.Text.Split("|"c)

            End If

            If cboValueKind.Text = "QWord" = True Then

                _ValueKind_ = Global.RinocopY.Library.Settings.Buffer.ValueKind.QWord

                _ValueData_ = System.Int64.Parse(txtValueData.Text)

            End If

            Select Case lstFunction.Text

                Case "Buffer.Create"

                    _BufferSettings_ = Global.RinocopY.Library.Settings.Buffer.Create()

                    txtOutput.AppendText("Buffer.Create(): " & If(_BufferSettings_ Is Nothing = True, "Nothing", _BufferSettings_.Count.ToString() & " Schlüssel") & _LineBreak_)

                    If _BufferSettings_ Is Nothing = False Then

                        txtOutput.AppendText("Buffer Inhalt:" & _LineBreak_)

                        Dim _DictionaryKeyPaths_ As New System.Collections.Generic.List(Of String)(_BufferSettings_.Keys)

                        _DictionaryKeyPaths_.Sort(System.StringComparer.OrdinalIgnoreCase)

                        For Each _DictionaryKeyPath_ As String In _DictionaryKeyPaths_

                            txtOutput.AppendText("[" & _DictionaryKeyPath_ & "]" & _LineBreak_)

                            If _BufferSettings_(_DictionaryKeyPath_).Count = 0 = True Then

                                txtOutput.AppendText("  <Keine Werte>" & _LineBreak_)

                            End If

                            Dim _DictionaryValueNames_ As New System.Collections.Generic.List(Of String)(_BufferSettings_(_DictionaryKeyPath_).Keys)

                            _DictionaryValueNames_.Sort(System.StringComparer.OrdinalIgnoreCase)

                            For Each _DictionaryValueName_ As String In _DictionaryValueNames_

                                Dim _ValueRecord_ As System.Collections.Generic.Dictionary(Of String, Object) = _BufferSettings_(_DictionaryKeyPath_)(_DictionaryValueName_)

                                Dim _DisplayType_ As String = "Nothing"

                                Dim _DisplayData_ As String = "Nothing"

                                If _ValueRecord_ Is Nothing = False Then

                                    If _ValueRecord_.ContainsKey("Type") = True Then

                                        _DisplayValue_ = _ValueRecord_("Type")

                                        _DisplayType_ = If(_DisplayValue_ Is Nothing = True, "Nothing", If(TypeOf _DisplayValue_ Is String = True AndAlso CType(_DisplayValue_, String) = "" = True, Chr(34) & Chr(34), System.Convert.ToString(_DisplayValue_)))

                                    End If

                                    If _ValueRecord_.ContainsKey("Data") = True Then

                                        _DisplayValue_ = _ValueRecord_("Data")

                                        Dim _ValueDataHandled_ As Boolean = False

                                        If _DisplayValue_ Is Nothing = True Then

                                            _DisplayData_ = "Nothing"

                                            _ValueDataHandled_ = True

                                        End If

                                        If _ValueDataHandled_ = False AndAlso TypeOf _DisplayValue_ Is Byte() = True Then

                                            _DisplayData_ = System.BitConverter.ToString(CType(_DisplayValue_, Byte()))

                                            _ValueDataHandled_ = True

                                        End If

                                        If _ValueDataHandled_ = False AndAlso TypeOf _DisplayValue_ Is String() = True Then

                                            _DisplayData_ = String.Join("|", CType(_DisplayValue_, String()))

                                            _ValueDataHandled_ = True

                                        End If

                                        If _ValueDataHandled_ = False AndAlso TypeOf _DisplayValue_ Is String = True Then

                                            If CType(_DisplayValue_, String) = String.Empty = True Then

                                                _DisplayData_ = Chr(34) & Chr(34)

                                            Else

                                                _DisplayData_ = CType(_DisplayValue_, String)

                                            End If

                                            _ValueDataHandled_ = True

                                        End If

                                        If _ValueDataHandled_ = False Then

                                            _DisplayData_ = System.Convert.ToString(_DisplayValue_)

                                        End If

                                    End If

                                End If

                                txtOutput.AppendText("  " & _DictionaryValueName_ & _LineBreak_)

                                txtOutput.AppendText("    Type: " & _DisplayType_ & _LineBreak_)

                                txtOutput.AppendText("    Data: " & _DisplayData_ & _LineBreak_)

                            Next

                        Next

                    End If

                Case "Buffer.Clear"

                    txtOutput.AppendText("Buffer.Clear(): " & Global.RinocopY.Library.Settings.Buffer.Clear(_BufferSettings_).ToString() & _LineBreak_)

                Case "Buffer.Clone"

                    Dim _CloneSettings_ As System.Collections.Generic.Dictionary(Of String, System.Collections.Generic.Dictionary(Of String, System.Collections.Generic.Dictionary(Of String, Object))) = Global.RinocopY.Library.Settings.Buffer.Clone(_BufferSettings_)

                    txtOutput.AppendText("Buffer.Clone(): " & If(_CloneSettings_ Is Nothing = True, "Nothing", _CloneSettings_.Count.ToString() & " Schlüssel") & _LineBreak_)

                    If _CloneSettings_ Is Nothing = False Then

                        txtOutput.AppendText("Clone Inhalt:" & _LineBreak_)

                        Dim _DictionaryKeyPaths_ As New System.Collections.Generic.List(Of String)(_CloneSettings_.Keys)

                        _DictionaryKeyPaths_.Sort(System.StringComparer.OrdinalIgnoreCase)

                        For Each _DictionaryKeyPath_ As String In _DictionaryKeyPaths_

                            txtOutput.AppendText("[" & _DictionaryKeyPath_ & "]" & _LineBreak_)

                            If _CloneSettings_(_DictionaryKeyPath_).Count = 0 = True Then

                                txtOutput.AppendText("  <Keine Werte>" & _LineBreak_)

                            End If

                            Dim _DictionaryValueNames_ As New System.Collections.Generic.List(Of String)(_CloneSettings_(_DictionaryKeyPath_).Keys)

                            _DictionaryValueNames_.Sort(System.StringComparer.OrdinalIgnoreCase)

                            For Each _DictionaryValueName_ As String In _DictionaryValueNames_

                                Dim _ValueRecord_ As System.Collections.Generic.Dictionary(Of String, Object) = _CloneSettings_(_DictionaryKeyPath_)(_DictionaryValueName_)

                                Dim _DisplayType_ As String = "Nothing"

                                Dim _DisplayData_ As String = "Nothing"

                                If _ValueRecord_ Is Nothing = False Then

                                    If _ValueRecord_.ContainsKey("Type") = True Then

                                        _DisplayValue_ = _ValueRecord_("Type")

                                        _DisplayType_ = If(_DisplayValue_ Is Nothing = True, "Nothing", If(TypeOf _DisplayValue_ Is String = True AndAlso CType(_DisplayValue_, String) = "" = True, Chr(34) & Chr(34), System.Convert.ToString(_DisplayValue_)))

                                    End If

                                    If _ValueRecord_.ContainsKey("Data") = True Then

                                        _DisplayValue_ = _ValueRecord_("Data")

                                        Dim _ValueDataHandled_ As Boolean = False

                                        If _DisplayValue_ Is Nothing = True Then

                                            _DisplayData_ = "Nothing"

                                            _ValueDataHandled_ = True

                                        End If

                                        If _ValueDataHandled_ = False AndAlso TypeOf _DisplayValue_ Is Byte() = True Then

                                            _DisplayData_ = System.BitConverter.ToString(CType(_DisplayValue_, Byte()))

                                            _ValueDataHandled_ = True

                                        End If

                                        If _ValueDataHandled_ = False AndAlso TypeOf _DisplayValue_ Is String() = True Then

                                            _DisplayData_ = String.Join("|", CType(_DisplayValue_, String()))

                                            _ValueDataHandled_ = True

                                        End If

                                        If _ValueDataHandled_ = False AndAlso TypeOf _DisplayValue_ Is String = True Then

                                            If CType(_DisplayValue_, String) = String.Empty = True Then

                                                _DisplayData_ = Chr(34) & Chr(34)

                                            Else

                                                _DisplayData_ = CType(_DisplayValue_, String)

                                            End If

                                            _ValueDataHandled_ = True

                                        End If

                                        If _ValueDataHandled_ = False Then

                                            _DisplayData_ = System.Convert.ToString(_DisplayValue_)

                                        End If

                                    End If

                                End If

                                txtOutput.AppendText("  " & _DictionaryValueName_ & _LineBreak_)

                                txtOutput.AppendText("    Type: " & _DisplayType_ & _LineBreak_)

                                txtOutput.AppendText("    Data: " & _DisplayData_ & _LineBreak_)

                            Next

                        Next

                    End If

                Case "Key.Create"

                    txtOutput.AppendText("Key.Create(): " & Global.RinocopY.Library.Settings.Buffer.Key.Create(_BufferSettings_, _KeyPath_).ToString() & _LineBreak_)

                Case "Key.Exists"

                    txtOutput.AppendText("Key.Exists(): " & Global.RinocopY.Library.Settings.Buffer.Key.Exists(_BufferSettings_, _KeyPath_).ToString() & _LineBreak_)

                Case "Key.GetSubKeyNames"

                    Dim _SubKeyNames_ As System.Collections.Generic.List(Of String) = Global.RinocopY.Library.Settings.Buffer.Key.GetSubKeyNames(_BufferSettings_, "\")

                    If _SubKeyNames_ Is Nothing = True Then

                        txtOutput.AppendText("Key.GetSubKeyNames(\): Nothing" & _LineBreak_)

                    Else

                        txtOutput.AppendText("Key.GetSubKeyNames(\):" & _LineBreak_)

                        For Each _Name_ As String In _SubKeyNames_

                            _DisplayValue_ = _Name_

                            txtOutput.AppendText("- " & If(_DisplayValue_ Is Nothing = True, "Nothing", If(TypeOf _DisplayValue_ Is String = True AndAlso CType(_DisplayValue_, String) = "" = True, Chr(34) & Chr(34), System.Convert.ToString(_DisplayValue_))) & _LineBreak_)

                        Next

                    End If

                Case "Key.GetSubKeyCount"

                    _DisplayValue_ = Global.RinocopY.Library.Settings.Buffer.Key.GetSubKeyCount(_BufferSettings_, "\")

                    txtOutput.AppendText("Key.GetSubKeyCount(\): " & If(_DisplayValue_ Is Nothing = True, "Nothing", If(TypeOf _DisplayValue_ Is String = True AndAlso CType(_DisplayValue_, String) = "" = True, Chr(34) & Chr(34), System.Convert.ToString(_DisplayValue_))) & _LineBreak_)

                Case "Key.Delete"

                    txtOutput.AppendText("Key.Delete(): " & Global.RinocopY.Library.Settings.Buffer.Key.Delete(_BufferSettings_, _KeyPath_).ToString() & _LineBreak_)

                Case "Key.DeleteTree"

                    txtOutput.AppendText("Key.DeleteTree(): " & Global.RinocopY.Library.Settings.Buffer.Key.DeleteTree(_BufferSettings_, _KeyPath_).ToString() & _LineBreak_)

                Case "Value.Set"

                    txtOutput.AppendText("Value.Set(): " & Global.RinocopY.Library.Settings.Buffer.Value.Set(_BufferSettings_, _KeyPath_, _ValueName_, _ValueData_, _ValueKind_).ToString() & _LineBreak_)

                Case "Value.Get"

                    _DisplayValue_ = Global.RinocopY.Library.Settings.Buffer.Value.Get(_BufferSettings_, _KeyPath_, _ValueName_)

                    txtOutput.AppendText("Value.Get(): " & If(_DisplayValue_ Is Nothing = True, "Nothing", If(TypeOf _DisplayValue_ Is String = True AndAlso CType(_DisplayValue_, String) = "" = True, Chr(34) & Chr(34), System.Convert.ToString(_DisplayValue_))) & _LineBreak_)

                Case "Value.GetValueKind"

                    _DisplayValue_ = Global.RinocopY.Library.Settings.Buffer.Value.GetValueKind(_BufferSettings_, _KeyPath_, _ValueName_)

                    txtOutput.AppendText("Value.GetValueKind(): " & If(_DisplayValue_ Is Nothing = True, "Nothing", If(TypeOf _DisplayValue_ Is String = True AndAlso CType(_DisplayValue_, String) = "" = True, Chr(34) & Chr(34), System.Convert.ToString(_DisplayValue_))) & _LineBreak_)

                Case "Value.Exists"

                    txtOutput.AppendText("Value.Exists(): " & Global.RinocopY.Library.Settings.Buffer.Value.Exists(_BufferSettings_, _KeyPath_, _ValueName_).ToString() & _LineBreak_)

                Case "Value.GetValueNames"

                    Dim _ValueNames_ As System.Collections.Generic.List(Of String) = Global.RinocopY.Library.Settings.Buffer.Value.GetValueNames(_BufferSettings_, _KeyPath_)

                    If _ValueNames_ Is Nothing = True Then

                        txtOutput.AppendText("Value.GetValueNames(): Nothing" & _LineBreak_)

                    Else

                        txtOutput.AppendText("Value.GetValueNames():" & _LineBreak_)

                        For Each _Name_ As String In _ValueNames_

                            _DisplayValue_ = _Name_

                            txtOutput.AppendText("- " & If(_DisplayValue_ Is Nothing = True, "Nothing", If(TypeOf _DisplayValue_ Is String = True AndAlso CType(_DisplayValue_, String) = "" = True, Chr(34) & Chr(34), System.Convert.ToString(_DisplayValue_))) & _LineBreak_)

                        Next

                    End If

                Case "Value.GetValueCount"

                    _DisplayValue_ = Global.RinocopY.Library.Settings.Buffer.Value.GetValueCount(_BufferSettings_, _KeyPath_)

                    txtOutput.AppendText("Value.GetValueCount(): " & If(_DisplayValue_ Is Nothing = True, "Nothing", If(TypeOf _DisplayValue_ Is String = True AndAlso CType(_DisplayValue_, String) = "" = True, Chr(34) & Chr(34), System.Convert.ToString(_DisplayValue_))) & _LineBreak_)

                Case "Value.Delete"

                    txtOutput.AppendText("Value.Delete(): " & Global.RinocopY.Library.Settings.Buffer.Value.Delete(_BufferSettings_, _KeyPath_, _ValueName_).ToString() & _LineBreak_)

            End Select

            If _BufferSettings_ Is Nothing = True Then

                lblBufferStateValue.Text = "Nicht erstellt"

            Else

                lblBufferStateValue.Text = _BufferSettings_.Count.ToString() & " Schlüssel"

            End If

            lblStatus.Text = "Fertig"

        Catch _Exception_ As System.Exception

            lblStatus.Text = "Fehler"

            txtOutput.AppendText("Fehler: " & _Exception_.GetType().FullName & _LineBreak_)

            txtOutput.AppendText(_Exception_.Message & _LineBreak_)

        End Try

    End Sub

    Private Sub btnClearOutput_Click(sender As Object, e As System.EventArgs) Handles btnClearOutput.Click

        txtOutput.Clear()

        lblStatus.Text = "Bereit"

    End Sub

End Class