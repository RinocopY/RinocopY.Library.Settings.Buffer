' ================================================================================
' RinocopY.Library.Settings.Buffer
' Copyright (c) 2026 Severino Remus / RinocopY
' Alle Rechte vorbehalten. / All rights reserved.
'
' Diese Datei ist Bestandteil von RinocopY.Library.Settings.Buffer.
' Weitere Informationen befinden sich in der Datei LICENSE.md.
'
' This file is part of RinocopY.Library.Settings.Buffer.
' For more information, see the LICENSE.md file.
' ================================================================================

' Öffnet die technische Partial-Hülle Buffer, damit die zugehörigen Library-Bereiche auf mehrere Dateien verteilt bleiben können.
Partial Public Class Buffer

    ''' <summary>
    ''' Bündelt Funktionen zum Verwalten von Werten im jeweiligen Settings-Speicher.
    ''' </summary>
    Partial Public Class Value

        ''' <summary>
        ''' Schreibt oder aktualisiert einen Wert mit Nutzdaten und Wertart im angegebenen Schlüsselpfad.
        ''' </summary>
        ''' <param name="_Settings_">Die Settings-Struktur, die gelesen, geändert, gespeichert oder geprüft werden soll.</param>
        ''' <param name="_BufferKeyPath_">Der Schlüsselpfad innerhalb der Buffer-Settings-Struktur.</param>
        ''' <param name="_BufferValueName_">Der Name des Buffer-Werts, der verarbeitet werden soll.</param>
        ''' <param name="_BufferValueData_">Die Nutzdaten, die im Buffer-Wert gespeichert werden sollen.</param>
        ''' <param name="_BufferValueKind_">Die Wertart, mit der der Buffer-Wert gespeichert werden soll.</param>
        ''' <returns>Ein Ergebniswert aus Buffer.Value.Result.Set für erfolgreiches Speichern, ungültige Eingaben, fehlende Schlüssel oder Fehler.</returns>
        Public Shared Function [Set](_Settings_ As Dictionary(Of String, Dictionary(Of String, Dictionary(Of String, Object))), _BufferKeyPath_ As String, _BufferValueName_ As String, _BufferValueData_ As Object, _BufferValueKind_ As Buffer.ValueKind) As Buffer.Value.Result.Set

            ' Sichert das Schreiben eines Buffer-Werts ab, damit Speicher- und Typfehler als Set.Error zurückgegeben werden.
            Try

                ' Bricht ab, wenn keine Settings-Struktur übergeben wurde, weil ohne Datenbasis kein Schlüssel oder Wert verarbeitet werden kann.
                If _Settings_ Is Nothing = True Then

                    ' Meldet eine fehlende Settings-Struktur, damit der Aufrufer die Wertoperation mit gültiger Datenbasis wiederholen kann.
                    Return Buffer.Value.Result.Set.InvalidSettings

                End If

                ' Bricht ab, wenn kein Schlüsselpfad übergeben wurde, weil der gewünschte Settings-Bereich sonst nicht eindeutig bestimmt werden kann.
                If _BufferKeyPath_ Is Nothing = True Then

                    ' Kennzeichnet einen ungültigen Schlüsselpfad, damit der Aufrufer keinen mehrdeutigen oder leeren Settings-Bereich verwendet.
                    Return Buffer.Value.Result.Set.InvalidKeyPath

                End If

                ' Bricht ab, wenn kein Wertname übergeben wurde, weil der Settings-Wert sonst nicht eindeutig adressiert werden kann.
                If _BufferValueName_ Is Nothing = True Then

                    ' Kennzeichnet einen ungültigen Wertnamen, damit der Aufrufer fehlerhafte Wertbezeichner gezielt korrigieren kann.
                    Return Buffer.Value.Result.Set.InvalidValueName

                End If

                ' Vereinheitlicht den Schlüsselpfad auf Backslashes, damit unterschiedliche Eingabeschreibweisen denselben Settings-Bereich ansprechen.
                Dim _CleanKeyPath_ As String = _BufferKeyPath_.Trim().Replace("/", "\")

                ' Erkennt einen leeren Schlüsselpfad, damit die interne Struktur ihn ausdrücklich als Root-Schlüssel behandeln kann.
                If _CleanKeyPath_ = String.Empty Then

                    ' Setzt den Schlüsselpfad auf den Root-Schlüssel, damit leere Settings einen eindeutigen Einstiegspunkt besitzen.
                    _CleanKeyPath_ = "\"

                End If

                ' Erkennt einen relativen Schlüsselpfad, damit der führende Backslash als internes Root-Kennzeichen ergänzt werden kann.
                If _CleanKeyPath_.StartsWith("\") = False Then

                    ' Ergänzt den führenden Backslash oder entfernt äußere Backslashes, damit der Schlüsselpfad intern eindeutig gespeichert wird.
                    _CleanKeyPath_ = "\" & _CleanKeyPath_.Trim("\"c)

                End If

                ' Erkennt einen überflüssigen abschließenden Backslash, damit derselbe Schlüsselpfad nicht in mehreren Schreibweisen gespeichert wird.
                If _CleanKeyPath_ <> "\" AndAlso _CleanKeyPath_.EndsWith("\") = True AndAlso _CleanKeyPath_.Trim("\"c) <> String.Empty Then

                    ' Ergänzt den führenden Backslash oder entfernt äußere Backslashes, damit der Schlüsselpfad intern eindeutig gespeichert wird.
                    _CleanKeyPath_ = "\" & _CleanKeyPath_.Trim("\"c)

                End If

                ' Prüft, ob der angeforderte Schlüsselpfad in der Buffer-Struktur vorhanden ist.
                If _Settings_.ContainsKey(_CleanKeyPath_) = False Then

                    ' Meldet einen fehlenden Schlüsselpfad, damit der Wert nicht in einen unbekannten Bereich geschrieben wird.
                    Return Buffer.Value.Result.Set.KeyNotFound

                End If

                ' Erstellt den Wertdatensatz mit Inhalt und Typangabe, damit der Buffer-Wert vollständig gespeichert wird.
                Dim _ValueDictionary_ As New Dictionary(Of String, Object)(StringComparer.OrdinalIgnoreCase)

                ' Ordnet die angegebene Wertart der gespeicherten Typbezeichnung zu, damit Inhalt und Typangabe zusammenpassen.
                Select Case _BufferValueKind_

                    ' Ordnet den gespeicherten Werttyp dem passenden Settings-Typ zu, damit Daten beim Laden und Speichern korrekt typisiert bleiben.
                    Case Buffer.ValueKind.String, Buffer.ValueKind.ExpandString

                        ' Bricht ab, wenn keine Wertdaten übergeben wurden, weil Data sonst nicht sinnvoll gespeichert werden kann.
                        If _BufferValueData_ Is Nothing = True Then

                            ' Meldet unpassende Wertdaten, damit der Aufrufer Inhalt und Wertart vor dem Speichern korrigieren kann.
                            Return Buffer.Value.Result.Set.InvalidValueData

                        End If

                        ' Speichert die Nutzdaten im Wertdatensatz, damit der eigentliche Settings-Wert getrennt von seiner Wertart erhalten bleibt.
                        _ValueDictionary_("Data") = CStr(_BufferValueData_)

                    ' Ordnet den gespeicherten Werttyp dem passenden Settings-Typ zu, damit Daten beim Laden und Speichern korrekt typisiert bleiben.
                    Case Buffer.ValueKind.DWord

                        ' Speichert die Nutzdaten im Wertdatensatz, damit der eigentliche Settings-Wert getrennt von seiner Wertart erhalten bleibt.
                        _ValueDictionary_("Data") = CInt(_BufferValueData_)

                    ' Ordnet den gespeicherten Werttyp dem passenden Settings-Typ zu, damit Daten beim Laden und Speichern korrekt typisiert bleiben.
                    Case Buffer.ValueKind.QWord

                        ' Speichert die Nutzdaten im Wertdatensatz, damit der eigentliche Settings-Wert getrennt von seiner Wertart erhalten bleibt.
                        _ValueDictionary_("Data") = CLng(_BufferValueData_)

                    ' Ordnet den gespeicherten Werttyp dem passenden Settings-Typ zu, damit Daten beim Laden und Speichern korrekt typisiert bleiben.
                    Case Buffer.ValueKind.Binary

                        ' Wandelt den Wertinhalt in ein Bytearray um, damit Binärdaten bytegenau gespeichert werden können.
                        Dim _Bytes_ As Byte() = TryCast(_BufferValueData_, Byte())

                        ' Bricht ab, wenn der Binärwert nicht in ein Bytearray umgewandelt werden konnte.
                        If _Bytes_ Is Nothing = True Then

                            ' Meldet unpassende Wertdaten, damit der Aufrufer Inhalt und Wertart vor dem Speichern korrigieren kann.
                            Return Buffer.Value.Result.Set.InvalidValueData

                        End If

                        ' Erstellt eine unabhängige Kopie, damit der Aufrufer die interne Struktur nicht unbeabsichtigt verändert.
                        _ValueDictionary_("Data") = DirectCast(_Bytes_.Clone(), Byte())

                    ' Ordnet den gespeicherten Werttyp dem passenden Settings-Typ zu, damit Daten beim Laden und Speichern korrekt typisiert bleiben.
                    Case Buffer.ValueKind.MultiString

                        ' Wandelt den Wertinhalt in eine Zeichenkettenliste um, damit mehrteilige Textwerte zeilengetreu gespeichert werden.
                        Dim _Strings_ As String() = TryCast(_BufferValueData_, String())

                        ' Bricht ab, wenn der Mehrfachtextwert nicht in ein Zeichenkettenarray umgewandelt werden konnte.
                        If _Strings_ Is Nothing = True Then

                            ' Meldet unpassende Wertdaten, damit der Aufrufer Inhalt und Wertart vor dem Speichern korrigieren kann.
                            Return Buffer.Value.Result.Set.InvalidValueData

                        End If

                        ' Erstellt eine unabhängige Kopie, damit der Aufrufer die interne Struktur nicht unbeabsichtigt verändert.
                        _ValueDictionary_("Data") = DirectCast(_Strings_.Clone(), String())

                    ' Lehnt nicht unterstützte Wertarten ab, damit nur bekannte Buffer.ValueKind-Daten gespeichert werden.
                    Case Else

                        ' Meldet eine ungültige Wertart, weil die Nutzdaten sonst nicht typgerecht gespeichert oder gelesen werden können.
                        Return Buffer.Value.Result.Set.InvalidValueKind

                End Select

                ' Speichert die Wertart als Text, damit der Wert später typgerecht rekonstruiert werden kann.
                _ValueDictionary_("Type") = _BufferValueKind_.ToString()

                ' Speichert den vorbereiteten Wertdatensatz unter dem angegebenen Wertnamen.
                _Settings_(_CleanKeyPath_)(_BufferValueName_) = _ValueDictionary_

                ' Bestätigt das erfolgreiche Speichern des Wertdatensatzes im angegebenen Schlüsselpfad.
                Return Buffer.Value.Result.Set.Success

            ' Behandelt Fehler während des Wertschreibens und meldet den Fehler über Set.Error an den Aufrufer.
            Catch _Exception_ As System.Exception

                ' Meldet einen Fehler beim Speichern des Wertdatensatzes.
                Return Buffer.Value.Result.Set.Error

            End Try

        End Function

        ''' <summary>
        ''' Liest die Nutzdaten eines Werts aus dem angegebenen Schlüsselpfad.
        ''' </summary>
        ''' <param name="_Settings_">Die Settings-Struktur, die gelesen, geändert, gespeichert oder geprüft werden soll.</param>
        ''' <param name="_BufferKeyPath_">Der Schlüsselpfad innerhalb der Buffer-Settings-Struktur.</param>
        ''' <param name="_BufferValueName_">Der Name des Buffer-Werts, der verarbeitet werden soll.</param>
        ''' <returns>Der gespeicherte Wertinhalt oder Nothing, wenn Schlüsselpfad, Wertname oder Wertdaten nicht vorhanden sind.</returns>
        Public Shared Function [Get](_Settings_ As Dictionary(Of String, Dictionary(Of String, Dictionary(Of String, Object))), _BufferKeyPath_ As String, _BufferValueName_ As String) As Object

            ' Sichert das Lesen eines Buffer-Werts ab, damit fehlende oder beschädigte Wertdaten als Nothing gemeldet werden.
            Try

                ' Bricht ab, wenn kein Schlüsselpfad übergeben wurde, weil der gewünschte Settings-Bereich sonst nicht eindeutig bestimmt werden kann.
                If _Settings_ Is Nothing = True OrElse _BufferKeyPath_ Is Nothing = True OrElse _BufferValueName_ Is Nothing = True Then

                    ' Meldet einen nicht ermittelbaren Wertinhalt.
                    Return Nothing

                End If

                ' Vereinheitlicht den Schlüsselpfad auf Backslashes, damit unterschiedliche Eingabeschreibweisen denselben Settings-Bereich ansprechen.
                Dim _CleanKeyPath_ As String = _BufferKeyPath_.Trim().Replace("/", "\")

                ' Erkennt einen leeren Schlüsselpfad, damit die interne Struktur ihn ausdrücklich als Root-Schlüssel behandeln kann.
                If _CleanKeyPath_ = String.Empty Then

                    ' Setzt den Schlüsselpfad auf den Root-Schlüssel, damit leere Settings einen eindeutigen Einstiegspunkt besitzen.
                    _CleanKeyPath_ = "\"

                End If

                ' Erkennt einen relativen Schlüsselpfad, damit der führende Backslash als internes Root-Kennzeichen ergänzt werden kann.
                If _CleanKeyPath_.StartsWith("\") = False Then

                    ' Ergänzt den führenden Backslash oder entfernt äußere Backslashes, damit der Schlüsselpfad intern eindeutig gespeichert wird.
                    _CleanKeyPath_ = "\" & _CleanKeyPath_.Trim("\"c)

                End If

                ' Erkennt einen überflüssigen abschließenden Backslash, damit derselbe Schlüsselpfad nicht in mehreren Schreibweisen gespeichert wird.
                If _CleanKeyPath_ <> "\" AndAlso _CleanKeyPath_.EndsWith("\") = True AndAlso _CleanKeyPath_.Trim("\"c) <> String.Empty Then

                    ' Ergänzt den führenden Backslash oder entfernt äußere Backslashes, damit der Schlüsselpfad intern eindeutig gespeichert wird.
                    _CleanKeyPath_ = "\" & _CleanKeyPath_.Trim("\"c)

                End If

                ' Prüft, ob der angeforderte Schlüsselpfad in der Buffer-Struktur vorhanden ist.
                If _Settings_.ContainsKey(_CleanKeyPath_) = False Then

                    ' Meldet einen nicht ermittelbaren Wertinhalt.
                    Return Nothing

                End If

                ' Prüft, ob der angeforderte Schlüsselpfad in der Buffer-Struktur vorhanden ist.
                If _Settings_(_CleanKeyPath_).ContainsKey(_BufferValueName_) = False Then

                    ' Meldet einen nicht ermittelbaren Wertinhalt.
                    Return Nothing

                End If

                ' Prüft, ob der angeforderte Schlüsselpfad in der Buffer-Struktur vorhanden ist.
                If _Settings_(_CleanKeyPath_)(_BufferValueName_).ContainsKey("Data") = False Then

                    ' Meldet einen nicht ermittelbaren Wertinhalt.
                    Return Nothing

                End If

                ' Gibt den gespeicherten Wertinhalt aus der Settings-Struktur an den Aufrufer zurück.
                Return _Settings_(_CleanKeyPath_)(_BufferValueName_)("Data")

            ' Behandelt Auswertungsfehler im Wertdatensatz und meldet den Wertinhalt als nicht ermittelbar.
            Catch _Exception_ As System.Exception

                ' Meldet einen nicht ermittelbaren Wertinhalt.
                Return Nothing

            End Try

        End Function

        ''' <summary>
        ''' Liest die gespeicherte Wertart eines Werts im angegebenen Schlüsselpfad aus.
        ''' </summary>
        ''' <param name="_Settings_">Die Settings-Struktur, die gelesen, geändert, gespeichert oder geprüft werden soll.</param>
        ''' <param name="_BufferKeyPath_">Der Schlüsselpfad innerhalb der Buffer-Settings-Struktur.</param>
        ''' <param name="_BufferValueName_">Der Name des Buffer-Werts, der verarbeitet werden soll.</param>
        ''' <returns>Der gespeicherte Wertinhalt oder Nothing, wenn Schlüsselpfad, Wertname oder Wertdaten nicht vorhanden sind.</returns>
        Public Shared Function [GetValueKind](_Settings_ As Dictionary(Of String, Dictionary(Of String, Dictionary(Of String, Object))), _BufferKeyPath_ As String, _BufferValueName_ As String) As Buffer.ValueKind?

            ' Sichert das Lesen der gespeicherten Wertart ab, damit fehlende oder beschädigte Typangaben als Nothing gemeldet werden.
            Try

                ' Bricht ab, wenn kein Schlüsselpfad übergeben wurde, weil der gewünschte Settings-Bereich sonst nicht eindeutig bestimmt werden kann.
                If _Settings_ Is Nothing = True OrElse _BufferKeyPath_ Is Nothing = True OrElse _BufferValueName_ Is Nothing = True Then

                    ' Meldet eine nicht ermittelbare Wertart.
                    Return Nothing

                End If

                ' Vereinheitlicht den Schlüsselpfad auf Backslashes, damit unterschiedliche Eingabeschreibweisen denselben Settings-Bereich ansprechen.
                Dim _CleanKeyPath_ As String = _BufferKeyPath_.Trim().Replace("/", "\")

                ' Erkennt einen leeren Schlüsselpfad, damit die interne Struktur ihn ausdrücklich als Root-Schlüssel behandeln kann.
                If _CleanKeyPath_ = String.Empty Then

                    ' Setzt den Schlüsselpfad auf den Root-Schlüssel, damit leere Settings einen eindeutigen Einstiegspunkt besitzen.
                    _CleanKeyPath_ = "\"

                End If

                ' Erkennt einen relativen Schlüsselpfad, damit der führende Backslash als internes Root-Kennzeichen ergänzt werden kann.
                If _CleanKeyPath_.StartsWith("\") = False Then

                    ' Ergänzt den führenden Backslash oder entfernt äußere Backslashes, damit der Schlüsselpfad intern eindeutig gespeichert wird.
                    _CleanKeyPath_ = "\" & _CleanKeyPath_.Trim("\"c)

                End If

                ' Erkennt einen überflüssigen abschließenden Backslash, damit derselbe Schlüsselpfad nicht in mehreren Schreibweisen gespeichert wird.
                If _CleanKeyPath_ <> "\" AndAlso _CleanKeyPath_.EndsWith("\") = True AndAlso _CleanKeyPath_.Trim("\"c) <> String.Empty Then

                    ' Ergänzt den führenden Backslash oder entfernt äußere Backslashes, damit der Schlüsselpfad intern eindeutig gespeichert wird.
                    _CleanKeyPath_ = "\" & _CleanKeyPath_.Trim("\"c)

                End If

                ' Prüft, ob der angeforderte Schlüsselpfad in der Buffer-Struktur vorhanden ist.
                If _Settings_.ContainsKey(_CleanKeyPath_) = False Then

                    ' Meldet eine nicht ermittelbare Wertart.
                    Return Nothing

                End If

                ' Prüft, ob der angeforderte Schlüsselpfad in der Buffer-Struktur vorhanden ist.
                If _Settings_(_CleanKeyPath_).ContainsKey(_BufferValueName_) = False Then

                    ' Meldet eine nicht ermittelbare Wertart.
                    Return Nothing

                End If

                ' Prüft, ob der angeforderte Schlüsselpfad in der Buffer-Struktur vorhanden ist.
                If _Settings_(_CleanKeyPath_)(_BufferValueName_).ContainsKey("Type") = False Then

                    ' Meldet eine nicht ermittelbare Wertart.
                    Return Nothing

                End If

                ' Liest den gespeicherten Typtext aus der Settings-Struktur, damit die Wertdaten mit der passenden Datenart verarbeitet werden.
                Dim _TypeText_ As String = CStr(_Settings_(_CleanKeyPath_)(_BufferValueName_)("Type"))

                ' Gibt die Wertart an den Aufrufer zurück.
                Return CType([Enum].Parse(GetType(Buffer.ValueKind), _TypeText_), Buffer.ValueKind)

            ' Behandelt Auswertungsfehler der gespeicherten Typangabe und meldet die Wertart als nicht ermittelbar.
            Catch _Exception_ As System.Exception

                ' Meldet eine nicht ermittelbare Wertart.
                Return Nothing

            End Try

        End Function

        ''' <summary>
        ''' Entfernt einen Wert aus dem angegebenen Schlüsselpfad.
        ''' </summary>
        ''' <param name="_Settings_">Die Settings-Struktur, die gelesen, geändert, gespeichert oder geprüft werden soll.</param>
        ''' <param name="_BufferKeyPath_">Der Schlüsselpfad innerhalb der Buffer-Settings-Struktur.</param>
        ''' <param name="_BufferValueName_">Der Name des Buffer-Werts, der verarbeitet werden soll.</param>
        ''' <returns>Ein Ergebniswert aus Buffer.Value.Result.Delete für erfolgreiches Löschen, ungültige Eingaben, fehlende Werte oder Fehler.</returns>
        Public Shared Function [Delete](_Settings_ As Dictionary(Of String, Dictionary(Of String, Dictionary(Of String, Object))), _BufferKeyPath_ As String, _BufferValueName_ As String) As Buffer.Value.Result.Delete

            ' Sichert das Entfernen eines Buffer-Werts ab, damit Löschfehler als Delete.Error zurückgegeben werden.
            Try

                ' Bricht ab, wenn keine Settings-Struktur übergeben wurde, weil ohne Datenbasis kein Schlüssel oder Wert verarbeitet werden kann.
                If _Settings_ Is Nothing = True Then

                    ' Meldet eine fehlende Settings-Struktur, damit der Aufrufer die Wertoperation mit gültiger Datenbasis wiederholen kann.
                    Return Buffer.Value.Result.Delete.InvalidSettings

                End If

                ' Bricht ab, wenn kein Schlüsselpfad übergeben wurde, weil der gewünschte Settings-Bereich sonst nicht eindeutig bestimmt werden kann.
                If _BufferKeyPath_ Is Nothing = True Then

                    ' Kennzeichnet einen ungültigen Schlüsselpfad, damit der Aufrufer keinen mehrdeutigen oder leeren Settings-Bereich verwendet.
                    Return Buffer.Value.Result.Delete.InvalidKeyPath

                End If

                ' Bricht ab, wenn kein Wertname übergeben wurde, weil der Settings-Wert sonst nicht eindeutig adressiert werden kann.
                If _BufferValueName_ Is Nothing = True Then

                    ' Kennzeichnet einen ungültigen Wertnamen, damit der Aufrufer fehlerhafte Wertbezeichner gezielt korrigieren kann.
                    Return Buffer.Value.Result.Delete.InvalidValueName

                End If

                ' Vereinheitlicht den Schlüsselpfad auf Backslashes, damit unterschiedliche Eingabeschreibweisen denselben Settings-Bereich ansprechen.
                Dim _CleanKeyPath_ As String = _BufferKeyPath_.Trim().Replace("/", "\")

                ' Erkennt einen leeren Schlüsselpfad, damit die interne Struktur ihn ausdrücklich als Root-Schlüssel behandeln kann.
                If _CleanKeyPath_ = String.Empty Then

                    ' Setzt den Schlüsselpfad auf den Root-Schlüssel, damit leere Settings einen eindeutigen Einstiegspunkt besitzen.
                    _CleanKeyPath_ = "\"

                End If

                ' Erkennt einen relativen Schlüsselpfad, damit der führende Backslash als internes Root-Kennzeichen ergänzt werden kann.
                If _CleanKeyPath_.StartsWith("\") = False Then

                    ' Ergänzt den führenden Backslash oder entfernt äußere Backslashes, damit der Schlüsselpfad intern eindeutig gespeichert wird.
                    _CleanKeyPath_ = "\" & _CleanKeyPath_.Trim("\"c)

                End If

                ' Erkennt einen überflüssigen abschließenden Backslash, damit derselbe Schlüsselpfad nicht in mehreren Schreibweisen gespeichert wird.
                If _CleanKeyPath_ <> "\" AndAlso _CleanKeyPath_.EndsWith("\") = True AndAlso _CleanKeyPath_.Trim("\"c) <> String.Empty Then

                    ' Ergänzt den führenden Backslash oder entfernt äußere Backslashes, damit der Schlüsselpfad intern eindeutig gespeichert wird.
                    _CleanKeyPath_ = "\" & _CleanKeyPath_.Trim("\"c)

                End If

                ' Prüft, ob der angeforderte Schlüsselpfad in der Buffer-Struktur vorhanden ist.
                If _Settings_.ContainsKey(_CleanKeyPath_) = False Then

                    ' Meldet einen fehlenden Schlüsselpfad, damit der Wert nicht in einen unbekannten Bereich geschrieben wird.
                    Return Buffer.Value.Result.Delete.KeyNotFound

                End If

                ' Prüft, ob der angeforderte Schlüsselpfad in der Buffer-Struktur vorhanden ist.
                If _Settings_(_CleanKeyPath_).ContainsKey(_BufferValueName_) = False Then

                    ' Meldet einen fehlenden Wertnamen, damit der Aufrufer nicht vorhandene Werte getrennt von Löschfehlern behandelt.
                    Return Buffer.Value.Result.Delete.ValueNotFound

                End If

                ' Entfernt den Wertnamen aus dem angegebenen Schlüsselpfad.
                _Settings_(_CleanKeyPath_).Remove(_BufferValueName_)

                ' Bestätigt das erfolgreiche Entfernen des Wertnamens aus dem Buffer.
                Return Buffer.Value.Result.Delete.Success

            ' Behandelt Fehler während des Wertlöschens und meldet den Fehler über Delete.Error an den Aufrufer.
            Catch _Exception_ As System.Exception

                ' Meldet einen Fehler beim Entfernen des Wertnamens.
                Return Buffer.Value.Result.Delete.Error

            End Try

        End Function

        ''' <summary>
        ''' Prüft, ob ein Wert im angegebenen Schlüsselpfad vorhanden ist.
        ''' </summary>
        ''' <param name="_Settings_">Die Settings-Struktur, die gelesen, geändert, gespeichert oder geprüft werden soll.</param>
        ''' <param name="_BufferKeyPath_">Der Schlüsselpfad innerhalb der Buffer-Settings-Struktur.</param>
        ''' <param name="_BufferValueName_">Der Name des Buffer-Werts, der verarbeitet werden soll.</param>
        ''' <returns>Ein Ergebniswert aus Buffer.Value.Result.Exists für vorhandene, fehlende, ungültige oder fehlerhaft geprüfte Werte.</returns>
        Public Shared Function [Exists](_Settings_ As Dictionary(Of String, Dictionary(Of String, Dictionary(Of String, Object))), _BufferKeyPath_ As String, _BufferValueName_ As String) As Buffer.Value.Result.Exists

            ' Sichert die Wert-Existenzprüfung ab, damit Prüfprobleme als Exists.Error zurückgegeben werden.
            Try

                ' Bricht ab, wenn keine Settings-Struktur übergeben wurde, weil ohne Datenbasis kein Schlüssel oder Wert verarbeitet werden kann.
                If _Settings_ Is Nothing = True Then

                    ' Meldet eine fehlende Settings-Struktur, damit der Aufrufer die Wertoperation mit gültiger Datenbasis wiederholen kann.
                    Return Buffer.Value.Result.Exists.InvalidSettings

                End If

                ' Bricht ab, wenn kein Schlüsselpfad übergeben wurde, weil der gewünschte Settings-Bereich sonst nicht eindeutig bestimmt werden kann.
                If _BufferKeyPath_ Is Nothing = True Then

                    ' Kennzeichnet einen ungültigen Schlüsselpfad, damit der Aufrufer keinen mehrdeutigen oder leeren Settings-Bereich verwendet.
                    Return Buffer.Value.Result.Exists.InvalidKeyPath

                End If

                ' Bricht ab, wenn kein Wertname übergeben wurde, weil der Settings-Wert sonst nicht eindeutig adressiert werden kann.
                If _BufferValueName_ Is Nothing = True Then

                    ' Kennzeichnet einen ungültigen Wertnamen, damit der Aufrufer fehlerhafte Wertbezeichner gezielt korrigieren kann.
                    Return Buffer.Value.Result.Exists.InvalidValueName

                End If

                ' Vereinheitlicht den Schlüsselpfad auf Backslashes, damit unterschiedliche Eingabeschreibweisen denselben Settings-Bereich ansprechen.
                Dim _CleanKeyPath_ As String = _BufferKeyPath_.Trim().Replace("/", "\")

                ' Erkennt einen leeren Schlüsselpfad, damit die interne Struktur ihn ausdrücklich als Root-Schlüssel behandeln kann.
                If _CleanKeyPath_ = String.Empty Then

                    ' Setzt den Schlüsselpfad auf den Root-Schlüssel, damit leere Settings einen eindeutigen Einstiegspunkt besitzen.
                    _CleanKeyPath_ = "\"

                End If

                ' Erkennt einen relativen Schlüsselpfad, damit der führende Backslash als internes Root-Kennzeichen ergänzt werden kann.
                If _CleanKeyPath_.StartsWith("\") = False Then

                    ' Ergänzt den führenden Backslash oder entfernt äußere Backslashes, damit der Schlüsselpfad intern eindeutig gespeichert wird.
                    _CleanKeyPath_ = "\" & _CleanKeyPath_.Trim("\"c)

                End If

                ' Erkennt einen überflüssigen abschließenden Backslash, damit derselbe Schlüsselpfad nicht in mehreren Schreibweisen gespeichert wird.
                If _CleanKeyPath_ <> "\" AndAlso _CleanKeyPath_.EndsWith("\") = True AndAlso _CleanKeyPath_.Trim("\"c) <> String.Empty Then

                    ' Ergänzt den führenden Backslash oder entfernt äußere Backslashes, damit der Schlüsselpfad intern eindeutig gespeichert wird.
                    _CleanKeyPath_ = "\" & _CleanKeyPath_.Trim("\"c)

                End If

                ' Prüft, ob der angeforderte Schlüsselpfad in der Buffer-Struktur vorhanden ist.
                If _Settings_.ContainsKey(_CleanKeyPath_) = False Then

                    ' Meldet einen fehlenden Schlüsselpfad, damit der Wert nicht in einen unbekannten Bereich geschrieben wird.
                    Return Buffer.Value.Result.Exists.KeyNotFound

                End If

                ' Erkennt einen bereits vorhandenen Wert, damit der Aufrufer zwischen Neuanlage, Aktualisierung und vorhandenem Zustand unterscheiden kann.
                If _Settings_(_CleanKeyPath_).ContainsKey(_BufferValueName_) = True Then

                    ' Meldet einen vorhandenen Schlüssel oder Wert, damit der Aufrufer den Treffer ohne weitere Abfrage auswerten kann.
                    Return Buffer.Value.Result.Exists.Exists

                End If

                ' Meldet einen nicht vorhandenen Schlüssel oder Wert, damit der Aufrufer den fehlenden Zustand gezielt behandeln kann.
                Return Buffer.Value.Result.Exists.NotExists

            ' Behandelt Fehler während der Wertprüfung und meldet den Fehler über Exists.Error an den Aufrufer.
            Catch _Exception_ As System.Exception

                ' Meldet einen Fehler bei der Wert-Existenzprüfung.
                Return Buffer.Value.Result.Exists.Error

            End Try

        End Function

        ''' <summary>
        ''' Gibt die Namen der Werte im angegebenen Schlüsselpfad zurück.
        ''' </summary>
        ''' <param name="_Settings_">Die Settings-Struktur, die gelesen, geändert, gespeichert oder geprüft werden soll.</param>
        ''' <param name="_BufferKeyPath_">Der Schlüsselpfad innerhalb der Buffer-Settings-Struktur.</param>
        ''' <returns>Die Wertnamen des angegebenen Schlüsselpfads oder Nothing, wenn der Schlüssel nicht auswertbar ist.</returns>
        Public Shared Function [GetValueNames](_Settings_ As Dictionary(Of String, Dictionary(Of String, Dictionary(Of String, Object))), _BufferKeyPath_ As String) As List(Of String)

            ' Sichert das Ermitteln der Wertnamen ab, damit eine nicht auswertbare Wertliste als Nothing gemeldet wird.
            Try

                ' Bricht ab, wenn kein Schlüsselpfad übergeben wurde, weil der gewünschte Settings-Bereich sonst nicht eindeutig bestimmt werden kann.
                If _Settings_ Is Nothing = True OrElse _BufferKeyPath_ Is Nothing = True Then

                    ' Meldet eine nicht ermittelbare Wertnamensliste.
                    Return Nothing

                End If

                ' Vereinheitlicht den Schlüsselpfad auf Backslashes, damit unterschiedliche Eingabeschreibweisen denselben Settings-Bereich ansprechen.
                Dim _CleanKeyPath_ As String = _BufferKeyPath_.Trim().Replace("/", "\")

                ' Erkennt einen leeren Schlüsselpfad, damit die interne Struktur ihn ausdrücklich als Root-Schlüssel behandeln kann.
                If _CleanKeyPath_ = String.Empty Then

                    ' Setzt den Schlüsselpfad auf den Root-Schlüssel, damit leere Settings einen eindeutigen Einstiegspunkt besitzen.
                    _CleanKeyPath_ = "\"

                End If

                ' Erkennt einen relativen Schlüsselpfad, damit der führende Backslash als internes Root-Kennzeichen ergänzt werden kann.
                If _CleanKeyPath_.StartsWith("\") = False Then

                    ' Ergänzt den führenden Backslash oder entfernt äußere Backslashes, damit der Schlüsselpfad intern eindeutig gespeichert wird.
                    _CleanKeyPath_ = "\" & _CleanKeyPath_.Trim("\"c)

                End If

                ' Erkennt einen überflüssigen abschließenden Backslash, damit derselbe Schlüsselpfad nicht in mehreren Schreibweisen gespeichert wird.
                If _CleanKeyPath_ <> "\" AndAlso _CleanKeyPath_.EndsWith("\") = True AndAlso _CleanKeyPath_.Trim("\"c) <> String.Empty Then

                    ' Ergänzt den führenden Backslash oder entfernt äußere Backslashes, damit der Schlüsselpfad intern eindeutig gespeichert wird.
                    _CleanKeyPath_ = "\" & _CleanKeyPath_.Trim("\"c)

                End If

                ' Prüft, ob der angeforderte Schlüsselpfad in der Buffer-Struktur vorhanden ist.
                If _Settings_.ContainsKey(_CleanKeyPath_) = False Then

                    ' Meldet eine nicht ermittelbare Wertnamensliste.
                    Return Nothing

                End If

                ' Legt die Ergebnisliste für die Wertnamen im angegebenen Schlüsselpfad an.
                Dim _ValueNames_ As New List(Of String)

                ' Durchläuft alle Wertnamen des Schlüssels, damit die Ergebnisliste vollständig gefüllt wird.
                For Each _ValueName_ As String In _Settings_(_CleanKeyPath_).Keys

                    ' Fügt den gefundenen Wertnamen zur Ergebnisliste hinzu.
                    _ValueNames_.Add(_ValueName_)

                Next

                ' Sortiert die zurückgegebenen Namen ohne Beachtung der Groß- und Kleinschreibung, damit die Ausgabe stabil und lesbar bleibt.
                _ValueNames_.Sort(StringComparer.OrdinalIgnoreCase)

                ' Gibt die gefundenen Wertnamen an den Aufrufer zurück.
                Return _ValueNames_

            ' Behandelt Auswertungsfehler der Wertnamensliste und meldet die Liste als nicht ermittelbar.
            Catch _Exception_ As System.Exception

                ' Meldet eine nicht ermittelbare Wertnamensliste.
                Return Nothing

            End Try

        End Function

        ''' <summary>
        ''' Gibt die Anzahl der Werte im angegebenen Schlüsselpfad zurück.
        ''' </summary>
        ''' <param name="_Settings_">Die Settings-Struktur, die gelesen, geändert, gespeichert oder geprüft werden soll.</param>
        ''' <param name="_BufferKeyPath_">Der Schlüsselpfad innerhalb der Buffer-Settings-Struktur.</param>
        ''' <returns>Die Anzahl der Werte im Schlüssel oder Nothing, wenn die Wertnamen nicht ermittelt werden konnten.</returns>
        Public Shared Function [GetValueCount](_Settings_ As Dictionary(Of String, Dictionary(Of String, Dictionary(Of String, Object))), _BufferKeyPath_ As String) As Integer?

            ' Liest die vorhandenen Wertnamen des Schlüssels, damit die Wertanzahl ohne erneute Strukturabfrage ermittelt werden kann.
            Dim _ValueNames_ As List(Of String) = Buffer.Value.GetValueNames(_Settings_, _BufferKeyPath_)

            ' Bricht ab, wenn die Wertnamensliste nicht ermittelt wurde, weil daraus keine zuverlässige Anzahl berechnet werden kann.
            If _ValueNames_ Is Nothing = True Then

                ' Meldet eine nicht ermittelbare Wertanzahl.
                Return Nothing

            End If

            ' Gibt die Anzahl der im Schlüssel gespeicherten Wertnamen zurück.
            Return _ValueNames_.Count

        End Function

    End Class

End Class