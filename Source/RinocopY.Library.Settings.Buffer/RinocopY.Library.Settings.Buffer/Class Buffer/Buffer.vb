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

''' <summary>
''' Stellt Funktionen zum Verwalten einer Settings-Struktur im Arbeitsspeicher bereit.
''' </summary>
Partial Public Class Buffer

    ''' <summary>
    ''' Erstellt eine neue, leere Settings-Struktur mit gültigem Root-Schlüssel.
    ''' </summary>
    ''' <returns>Die neu angelegte Buffer-Settings-Struktur mit Root-Schlüssel oder Nothing, wenn die Struktur nicht erstellt werden konnte.</returns>
    Public Shared Function [Create]() As Dictionary(Of String, Dictionary(Of String, Dictionary(Of String, Object)))

        ' Sichert das Anlegen der leeren Buffer-Struktur ab, damit ein unerwarteter Initialisierungsfehler als Nothing gemeldet wird.
        Try

            ' Erstellt die Settings-Struktur mit Root-Schlüssel, damit nachfolgende Schlüssel- und Wertzugriffe eine gültige Datenbasis haben.
            Dim _Settings_ As New Dictionary(Of String, Dictionary(Of String, Dictionary(Of String, Object)))(StringComparer.OrdinalIgnoreCase)

            ' Legt den Root-Schlüssel der Settings-Struktur an, damit auch leere Konfigurationen einen gültigen Einstiegspunkt besitzen.
            _Settings_("\") = New Dictionary(Of String, Dictionary(Of String, Object))(StringComparer.OrdinalIgnoreCase)

            ' Gibt die neue Buffer-Struktur mit Root-Schlüssel an den Aufrufer zurück.
            Return _Settings_

        ' Behandelt Fehler während des Buffer-Aufbaus und meldet die neue Struktur als nicht erstellbar.
        Catch _Exception_ As System.Exception

            ' Meldet eine nicht erstellbare leere Buffer-Struktur.
            Return Nothing

        End Try

    End Function

    ''' <summary>
    ''' Leert eine vorhandene Settings-Struktur und stellt den Root-Schlüssel wieder her.
    ''' </summary>
    ''' <param name="_Settings_">Die Settings-Struktur, die gelesen, geändert, gespeichert oder geprüft werden soll.</param>
    ''' <returns>Ein Ergebniswert aus Buffer.Result.Clear für erfolgreiches Leeren, fehlende Settings-Struktur oder Fehler beim Zurücksetzen.</returns>
    Public Shared Function [Clear](_Settings_ As Dictionary(Of String, Dictionary(Of String, Dictionary(Of String, Object)))) As Buffer.Result.Clear

        ' Sichert das Leeren der Buffer-Struktur ab, damit der Aufrufer Fehler über Clear.Error auswerten kann.
        Try

            ' Bricht ab, wenn keine Settings-Struktur übergeben wurde, weil ohne Datenbasis kein Schlüssel oder Wert verarbeitet werden kann.
            If _Settings_ Is Nothing = True Then

                ' Meldet eine fehlende Buffer-Struktur, damit der Aufrufer die Eingabe vor dem Leeren korrigieren kann.
                Return Buffer.Result.Clear.InvalidSettings

            End If

            ' Leert den vorhandenen Datenbereich, damit der Zielzustand anschließend kontrolliert neu aufgebaut wird.
            _Settings_.Clear()

            ' Legt den Root-Schlüssel der Settings-Struktur an, damit auch leere Konfigurationen einen gültigen Einstiegspunkt besitzen.
            _Settings_("\") = New Dictionary(Of String, Dictionary(Of String, Object))(StringComparer.OrdinalIgnoreCase)

            ' Bestätigt das erfolgreiche Leeren, nachdem der Root-Schlüssel wieder angelegt wurde.
            Return Buffer.Result.Clear.Success

        ' Behandelt Fehler während des Zurücksetzens und meldet den Fehler über Clear.Error an den Aufrufer.
        Catch _Exception_ As System.Exception

            ' Meldet einen Fehler beim Leeren, damit der Aufrufer den fehlgeschlagenen Reset eindeutig erkennt.
            Return Buffer.Result.Clear.Error

        End Try

    End Function

    ''' <summary>
    ''' Erstellt eine unabhängige Kopie der übergebenen Buffer-Settings-Struktur.
    ''' </summary>
    ''' <param name="_Settings_">Die Settings-Struktur, die gelesen, geändert, gespeichert oder geprüft werden soll.</param>
    ''' <returns>Die neu angelegte Buffer-Settings-Struktur mit Root-Schlüssel oder Nothing, wenn die Struktur nicht erstellt werden konnte.</returns>
    Public Shared Function [Clone](_Settings_ As Dictionary(Of String, Dictionary(Of String, Dictionary(Of String, Object)))) As Dictionary(Of String, Dictionary(Of String, Dictionary(Of String, Object)))

        ' Sichert das Kopieren der Buffer-Struktur ab, damit eine nicht nutzbare Ausgangsstruktur als Nothing gemeldet wird.
        Try

            ' Bricht ab, wenn keine Settings-Struktur übergeben wurde, weil ohne Datenbasis kein Schlüssel oder Wert verarbeitet werden kann.
            If _Settings_ Is Nothing = True Then

                ' Meldet eine fehlende Ausgangsstruktur, weil ohne Quelldaten keine unabhängige Kopie erstellt werden kann.
                Return Nothing

            End If

            ' Erstellt die Settings-Struktur mit Root-Schlüssel, damit nachfolgende Schlüssel- und Wertzugriffe eine gültige Datenbasis haben.
            Dim _ClonedSettings_ As New Dictionary(Of String, Dictionary(Of String, Dictionary(Of String, Object)))(StringComparer.OrdinalIgnoreCase)

            ' Durchläuft alle Schlüsselpfade der Ausgangsstruktur, damit jeder Bereich in die Kopie übernommen wird.
            For Each _KeyPath_ As String In _Settings_.Keys

                ' Erstellt die Werteliste für den aktuellen Schlüsselpfad, damit jeder Wertdatensatz getrennt kopiert werden kann.
                Dim _ClonedValues_ As New Dictionary(Of String, Dictionary(Of String, Object))(StringComparer.OrdinalIgnoreCase)

                ' Durchläuft alle Wertnamen des Schlüsselpfads, damit jeder gespeicherte Wert in die Kopie gelangt.
                For Each _ValueName_ As String In _Settings_(_KeyPath_).Keys

                    ' Erstellt den Wertdatensatz mit Inhalt und Typangabe, damit der Buffer-Wert vollständig gespeichert wird.
                    Dim _ClonedValue_ As New Dictionary(Of String, Object)(StringComparer.OrdinalIgnoreCase)

                    ' Durchläuft die Felder des Wertdatensatzes, damit Inhalt und Typangabe in die Kopie übernommen werden.
                    For Each _FieldName_ As String In _Settings_(_KeyPath_)(_ValueName_).Keys

                        ' Liest den Feldinhalt aus dem ursprünglichen Wertdatensatz, damit Array-Werte bei Bedarf separat kopiert werden können.
                        Dim _FieldData_ As Object = _Settings_(_KeyPath_)(_ValueName_)(_FieldName_)

                        ' Erkennt Binärdaten, damit Bytearrays in der kopierten Struktur unabhängig bleiben.
                        If TypeOf _FieldData_ Is Byte() Then

                            ' Erstellt eine unabhängige Kopie, damit der Aufrufer die interne Struktur nicht unbeabsichtigt verändert.
                            _ClonedValue_(_FieldName_) = DirectCast(DirectCast(_FieldData_, Byte()).Clone(), Byte())

                        ' Erkennt Zeichenkettenarrays, damit mehrteilige Textwerte unabhängig kopiert werden.
                        ElseIf TypeOf _FieldData_ Is String() Then

                            ' Erstellt eine unabhängige Kopie, damit der Aufrufer die interne Struktur nicht unbeabsichtigt verändert.
                            _ClonedValue_(_FieldName_) = DirectCast(DirectCast(_FieldData_, String()).Clone(), String())

                        ' Kopiert einfache Feldwerte direkt, weil nur String-Arrays eine eigene Array-Kopie benötigen.
                        Else

                            ' Kopiert den einfachen Feldwert in die geklonte Wertstruktur, damit nicht-array-Daten unverändert erhalten bleiben.
                            _ClonedValue_(_FieldName_) = _FieldData_

                        End If

                    Next

                    ' Speichert die geklonte Wertstruktur unter dem ursprünglichen Wertnamen.
                    _ClonedValues_(_ValueName_) = _ClonedValue_

                Next

                ' Speichert die geklonte Werteliste unter dem ursprünglichen Schlüsselpfad.
                _ClonedSettings_(_KeyPath_) = _ClonedValues_

            Next

            ' Gibt die vollständig kopierte Buffer-Struktur an den Aufrufer zurück.
            Return _ClonedSettings_

        ' Behandelt Fehler während des Klonens und meldet die Kopie als nicht erstellbar.
        Catch _Exception_ As System.Exception

            ' Meldet eine nicht erstellbare Kopie der Ausgangsstruktur.
            Return Nothing

        End Try

    End Function

End Class