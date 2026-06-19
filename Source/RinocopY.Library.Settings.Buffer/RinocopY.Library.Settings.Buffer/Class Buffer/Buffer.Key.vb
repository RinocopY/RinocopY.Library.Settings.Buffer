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
    ''' Bündelt Funktionen zum Verwalten von Schlüsselpfaden im jeweiligen Settings-Speicher.
    ''' </summary>
    Partial Public Class Key

        ''' <summary>
        ''' Erstellt einen Schlüssel unterhalb des angegebenen übergeordneten Schlüsselpfads.
        ''' </summary>
        ''' <param name="_Settings_">Die Settings-Struktur, die gelesen, geändert, gespeichert oder geprüft werden soll.</param>
        ''' <param name="_BufferKeyPath_">Der Schlüsselpfad innerhalb der Buffer-Settings-Struktur.</param>
        ''' <returns>Ein Ergebniswert aus Buffer.Key.Result.Create für erfolgreiches Anlegen, ungültige Eingaben oder Fehler beim Schlüsselaufbau.</returns>
        Public Shared Function [Create](_Settings_ As Dictionary(Of String, Dictionary(Of String, Dictionary(Of String, Object))), _BufferKeyPath_ As String) As Buffer.Key.Result.Create

            ' Sichert das Erstellen des Schlüsselpfads ab, damit unerwartete Strukturfehler als Create.Error zurückgegeben werden.
            Try

                ' Bricht ab, wenn keine Settings-Struktur übergeben wurde, weil ohne Datenbasis kein Schlüssel oder Wert verarbeitet werden kann.
                If _Settings_ Is Nothing = True Then

                    ' Meldet eine fehlende Settings-Struktur, damit der Aufrufer die Schlüsseloperation mit gültiger Datenbasis wiederholen kann.
                    Return Buffer.Key.Result.Create.InvalidSettings

                End If

                ' Bricht ab, wenn kein Schlüsselpfad übergeben wurde, weil der gewünschte Settings-Bereich sonst nicht eindeutig bestimmt werden kann.
                If _BufferKeyPath_ Is Nothing = True Then

                    ' Kennzeichnet einen ungültigen Schlüsselpfad, damit der Aufrufer keinen mehrdeutigen oder leeren Settings-Bereich verwendet.
                    Return Buffer.Key.Result.Create.InvalidKeyPath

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
                If _Settings_.ContainsKey("\") = False Then

                    ' Legt den Root-Schlüssel der Settings-Struktur an, damit auch leere Konfigurationen einen gültigen Einstiegspunkt besitzen.
                    _Settings_("\") = New Dictionary(Of String, Dictionary(Of String, Object))(StringComparer.OrdinalIgnoreCase)

                End If

                ' Prüft, ob der Schlüsselpfad in der Buffer-Struktur vorhanden ist.
                If _Settings_.ContainsKey(_CleanKeyPath_) = True Then

                    ' Meldet einen bereits vorhandenen Schlüsselpfad, damit Create keine bestehende Struktur überschreibt.
                    Return Buffer.Key.Result.Create.AlreadyExists

                End If

                ' Startet den schrittweisen Pfadaufbau am Root-Schlüssel, damit jedes folgende Segment kontrolliert angefügt werden kann.
                Dim _CreateKeyPath_ As String = "\"

                ' Prüft, ob ein echter Unterpfad statt des Root-Schlüssels verarbeitet wird, damit Root und Unterbereiche getrennt behandelt werden.
                If _CleanKeyPath_ <> "\" Then

                    ' Durchläuft die einzelnen Pfadsegmente, damit beim Erstellen auch fehlende Zwischenschlüssel angelegt werden.
                    For Each _KeyPart_ As String In _CleanKeyPath_.Trim("\"c).Split("\"c)

                        ' Überspringt leere Pfadsegmente, damit doppelte Backslashes keine künstlichen Zwischenschlüssel erzeugen.
                        If _KeyPart_ <> String.Empty Then

                            ' Erkennt den Start am Root-Schlüssel, damit das nächste Pfadsegment korrekt mit führendem Backslash angefügt wird.
                            If _CreateKeyPath_ = "\" Then

                                ' Setzt den ersten anzulegenden Unterpfad, damit der Pfadaufbau direkt unterhalb des Root-Schlüssels beginnt.
                                _CreateKeyPath_ = "\" & _KeyPart_

                            ' Ergänzt den nächsten Pfadabschnitt, nachdem der erste Schlüsselteil bereits vorbereitet wurde.
                            Else

                                ' Initialisiert den anzulegenden Schlüsselpfad, damit die folgenden Pfadbestandteile schrittweise ergänzt werden können.
                                _CreateKeyPath_ &= "\" & _KeyPart_

                            End If

                            ' Prüft, ob der benötigte Settings-Bereich fehlt, damit fehlende Schlüsselpfade nicht wie vorhandene Daten verarbeitet werden.
                            If _Settings_.ContainsKey(_CreateKeyPath_) = False Then

                                ' Erstellt eine Dictionary-Struktur mit ordinalem Textvergleich, damit Schlüssel- und Wertnamen einheitlich verglichen werden.
                                _Settings_(_CreateKeyPath_) = New Dictionary(Of String, Dictionary(Of String, Object))(StringComparer.OrdinalIgnoreCase)

                            End If

                        End If

                    Next

                End If

                ' Bestätigt das erfolgreiche Anlegen des Schlüsselpfads und aller benötigten Zwischenschlüssel.
                Return Buffer.Key.Result.Create.Success

            ' Behandelt Fehler während des Schlüsselpfadaufbaus und meldet den Fehler über Create.Error an den Aufrufer.
            Catch _Exception_ As System.Exception

                ' Meldet einen Fehler beim Erstellen des Schlüsselpfads.
                Return Buffer.Key.Result.Create.Error

            End Try

        End Function

        ''' <summary>
        ''' Entfernt den angegebenen Schlüsselpfad aus dem jeweiligen Settings-Speicher.
        ''' </summary>
        ''' <param name="_Settings_">Die Settings-Struktur, die gelesen, geändert, gespeichert oder geprüft werden soll.</param>
        ''' <param name="_BufferKeyPath_">Der Schlüsselpfad innerhalb der Buffer-Settings-Struktur.</param>
        ''' <returns>Ein Ergebniswert aus Buffer.Key.Result.Delete für erfolgreiches Löschen, ungültige Eingaben, nicht leere Schlüssel oder Fehler.</returns>
        Public Shared Function [Delete](_Settings_ As Dictionary(Of String, Dictionary(Of String, Dictionary(Of String, Object))), _BufferKeyPath_ As String) As Buffer.Key.Result.Delete

            ' Sichert das Entfernen eines leeren Schlüsselpfads ab, damit Löschfehler als Delete.Error zurückgegeben werden.
            Try

                ' Bricht ab, wenn keine Settings-Struktur übergeben wurde, weil ohne Datenbasis kein Schlüssel oder Wert verarbeitet werden kann.
                If _Settings_ Is Nothing = True Then

                    ' Meldet eine fehlende Settings-Struktur, damit der Aufrufer die Schlüsseloperation mit gültiger Datenbasis wiederholen kann.
                    Return Buffer.Key.Result.Delete.InvalidSettings

                End If

                ' Bricht ab, wenn kein Schlüsselpfad übergeben wurde, weil der gewünschte Settings-Bereich sonst nicht eindeutig bestimmt werden kann.
                If _BufferKeyPath_ Is Nothing = True Then

                    ' Kennzeichnet einen ungültigen Schlüsselpfad, damit der Aufrufer keinen mehrdeutigen oder leeren Settings-Bereich verwendet.
                    Return Buffer.Key.Result.Delete.InvalidKeyPath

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

                ' Erkennt den Root-Schlüssel, damit Root und Unterpfade beim Lesen und Schreiben getrennt behandelt werden.
                If _CleanKeyPath_ = "\" Then

                    ' Verhindert das Löschen eines Schlüssels, der noch Werte oder Unterschlüssel enthält.
                    Return Buffer.Key.Result.Delete.NotEmpty

                End If

                ' Prüft, ob der angeforderte Schlüsselpfad in der Buffer-Struktur vorhanden ist.
                If _Settings_.ContainsKey(_CleanKeyPath_) = False Then

                    ' Meldet einen fehlenden Schlüsselbaum, damit nicht vorhandene Bereiche getrennt vom Löschfehler behandelt werden.
                    Return Buffer.Key.Result.Delete.NotFound

                End If

                ' Prüft, ob Einträge vorhanden sind, damit nur vorhandene Daten in das Ergebnis übernommen werden.
                If _Settings_(_CleanKeyPath_).Count > 0 Then

                    ' Verhindert das Löschen eines Schlüssels, der noch Werte oder Unterschlüssel enthält.
                    Return Buffer.Key.Result.Delete.NotEmpty

                End If

                ' Ermittelt die Anzahl der Unterschlüssel, damit nur ein wirklich leerer Schlüssel gelöscht wird.
                Dim _SubKeyCount_ As Integer? = Buffer.Key.GetSubKeyCount(_Settings_, _CleanKeyPath_)

                ' Bricht ab, wenn die Unterschlüsselanzahl nicht ermittelt werden konnte, weil dann kein sicheres Löschen möglich ist.
                If _SubKeyCount_.HasValue = False Then

                    ' Meldet einen Fehler beim Prüfen der Unterschlüsselanzahl.
                    Return Buffer.Key.Result.Delete.Error

                End If

                ' Prüft die Anzahl gefundener Unterschlüssel, damit nur ein positiver Zählwert als Ergebnis zurückgegeben wird.
                If _SubKeyCount_.Value > 0 Then

                    ' Verhindert das Löschen eines Schlüssels, der noch Werte oder Unterschlüssel enthält.
                    Return Buffer.Key.Result.Delete.NotEmpty

                End If

                ' Entfernt den Wertnamen aus dem angegebenen Schlüsselpfad.
                _Settings_.Remove(_CleanKeyPath_)

                ' Bestätigt das erfolgreiche Entfernen des leeren Schlüsselpfads.
                Return Buffer.Key.Result.Delete.Success

            ' Behandelt Fehler während des Schlüsselpfad-Löschens und meldet den Fehler über Delete.Error an den Aufrufer.
            Catch _Exception_ As System.Exception

                ' Meldet einen Fehler beim Entfernen des Schlüsselpfads.
                Return Buffer.Key.Result.Delete.Error

            End Try

        End Function

        ''' <summary>
        ''' Verarbeitet einen Schlüsselpfad im Buffer-Settings-Speicher.
        ''' </summary>
        ''' <param name="_Settings_">Die Settings-Struktur, die gelesen, geändert, gespeichert oder geprüft werden soll.</param>
        ''' <param name="_BufferKeyPath_">Der Schlüsselpfad innerhalb der Buffer-Settings-Struktur.</param>
        ''' <returns>Ein Ergebniswert aus Buffer.Key.Result.DeleteTree für erfolgreiches Entfernen, ungültige Eingaben, fehlende Schlüsselbäume oder Fehler.</returns>
        Public Shared Function [DeleteTree](_Settings_ As Dictionary(Of String, Dictionary(Of String, Dictionary(Of String, Object))), _BufferKeyPath_ As String) As Buffer.Key.Result.DeleteTree

            ' Sichert das Entfernen eines Schlüsselbaums ab, damit Strukturfehler als DeleteTree.Error zurückgegeben werden.
            Try

                ' Bricht ab, wenn keine Settings-Struktur übergeben wurde, weil ohne Datenbasis kein Schlüssel oder Wert verarbeitet werden kann.
                If _Settings_ Is Nothing = True Then

                    ' Meldet eine fehlende Settings-Struktur, damit der Aufrufer die Schlüsseloperation mit gültiger Datenbasis wiederholen kann.
                    Return Buffer.Key.Result.DeleteTree.InvalidSettings

                End If

                ' Bricht ab, wenn kein Schlüsselpfad übergeben wurde, weil der gewünschte Settings-Bereich sonst nicht eindeutig bestimmt werden kann.
                If _BufferKeyPath_ Is Nothing = True Then

                    ' Kennzeichnet einen ungültigen Schlüsselpfad, damit der Aufrufer keinen mehrdeutigen oder leeren Settings-Bereich verwendet.
                    Return Buffer.Key.Result.DeleteTree.InvalidKeyPath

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

                    ' Meldet einen fehlenden Schlüsselbaum, damit nicht vorhandene Bereiche getrennt vom Löschfehler behandelt werden.
                    Return Buffer.Key.Result.DeleteTree.NotFound

                End If

                ' Sammelt alle zu löschenden Schlüsselpfade, damit Unterbereiche vor dem Entfernen vollständig erfasst sind.
                Dim _DeleteKeyPaths_ As New List(Of String)

                ' Durchläuft alle gespeicherten Schlüsselpfade, damit der Zielschlüssel und seine Unterbereiche zum Löschen vorgemerkt werden.
                For Each _StoredKeyPath_ As String In _Settings_.Keys

                    ' Erkennt den Root-Schlüssel, damit Root und Unterpfade beim Lesen und Schreiben getrennt behandelt werden.
                    If _CleanKeyPath_ = "\" OrElse _StoredKeyPath_.Equals(_CleanKeyPath_, StringComparison.OrdinalIgnoreCase) = True OrElse _StoredKeyPath_.StartsWith(_CleanKeyPath_ & "\", StringComparison.OrdinalIgnoreCase) = True Then

                        ' Merkt den passenden Schlüsselpfad für das spätere Entfernen des Schlüsselbaums vor.
                        _DeleteKeyPaths_.Add(_StoredKeyPath_)

                    End If

                Next

                ' Durchläuft die vorbereiteten Schlüsselpfade, damit untergeordnete Settings-Bereiche vor dem Zielschlüssel entfernt werden.
                For Each _DeleteKeyPath_ As String In _DeleteKeyPaths_

                    ' Entfernt den vorhandenen Eintrag, damit der Speicherzustand dem gewünschten Ergebnis entspricht.
                    _Settings_.Remove(_DeleteKeyPath_)

                Next

                ' Prüft, ob der angeforderte Schlüsselpfad in der Buffer-Struktur vorhanden ist.
                If _Settings_.ContainsKey("\") = False Then

                    ' Legt den Root-Schlüssel der Settings-Struktur an, damit auch leere Konfigurationen einen gültigen Einstiegspunkt besitzen.
                    _Settings_("\") = New Dictionary(Of String, Dictionary(Of String, Object))(StringComparer.OrdinalIgnoreCase)

                End If

                ' Bestätigt das erfolgreiche Entfernen des Schlüsselbaums aus der Buffer-Struktur.
                Return Buffer.Key.Result.DeleteTree.Success

            ' Behandelt Fehler während des Schlüsselbaum-Löschens und meldet den Fehler über DeleteTree.Error an den Aufrufer.
            Catch _Exception_ As System.Exception

                ' Meldet einen Fehler beim Entfernen des Schlüsselbaums.
                Return Buffer.Key.Result.DeleteTree.Error

            End Try

        End Function

        ''' <summary>
        ''' Prüft, ob der angegebene Schlüsselpfad im jeweiligen Settings-Speicher vorhanden ist.
        ''' </summary>
        ''' <param name="_Settings_">Die Settings-Struktur, die gelesen, geändert, gespeichert oder geprüft werden soll.</param>
        ''' <param name="_BufferKeyPath_">Der Schlüsselpfad innerhalb der Buffer-Settings-Struktur.</param>
        ''' <returns>Ein Ergebniswert aus Buffer.Key.Result.Exists für vorhandene, fehlende, ungültige oder fehlerhaft geprüfte Schlüsselpfade.</returns>
        Public Shared Function [Exists](_Settings_ As Dictionary(Of String, Dictionary(Of String, Dictionary(Of String, Object))), _BufferKeyPath_ As String) As Buffer.Key.Result.Exists

            ' Sichert die Existenzprüfung des Schlüsselpfads ab, damit Prüfprobleme als Exists.Error zurückgegeben werden.
            Try

                ' Bricht ab, wenn keine Settings-Struktur übergeben wurde, weil ohne Datenbasis kein Schlüssel oder Wert verarbeitet werden kann.
                If _Settings_ Is Nothing = True Then

                    ' Meldet eine fehlende Settings-Struktur, damit der Aufrufer die Schlüsseloperation mit gültiger Datenbasis wiederholen kann.
                    Return Buffer.Key.Result.Exists.InvalidSettings

                End If

                ' Bricht ab, wenn kein Schlüsselpfad übergeben wurde, weil der gewünschte Settings-Bereich sonst nicht eindeutig bestimmt werden kann.
                If _BufferKeyPath_ Is Nothing = True Then

                    ' Kennzeichnet einen ungültigen Schlüsselpfad, damit der Aufrufer keinen mehrdeutigen oder leeren Settings-Bereich verwendet.
                    Return Buffer.Key.Result.Exists.InvalidKeyPath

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

                ' Prüft, ob der Schlüsselpfad in der Buffer-Struktur vorhanden ist.
                If _Settings_.ContainsKey(_CleanKeyPath_) = True Then

                    ' Meldet einen vorhandenen Schlüssel oder Wert, damit der Aufrufer den Treffer ohne weitere Abfrage auswerten kann.
                    Return Buffer.Key.Result.Exists.Exists

                End If

                ' Meldet einen nicht vorhandenen Schlüssel oder Wert, damit der Aufrufer den fehlenden Zustand gezielt behandeln kann.
                Return Buffer.Key.Result.Exists.NotExists

            ' Behandelt Fehler während der Schlüsselprüfung und meldet den Fehler über Exists.Error an den Aufrufer.
            Catch _Exception_ As System.Exception

                ' Meldet einen Fehler bei der Schlüssel-Existenzprüfung.
                Return Buffer.Key.Result.Exists.Error

            End Try

        End Function

        ''' <summary>
        ''' Gibt die Namen der direkt untergeordneten Schlüssel zurück.
        ''' </summary>
        ''' <param name="_Settings_">Die Settings-Struktur, die gelesen, geändert, gespeichert oder geprüft werden soll.</param>
        ''' <param name="_BufferKeyPath_">Der Schlüsselpfad innerhalb der Buffer-Settings-Struktur.</param>
        ''' <returns>Die Namen der direkt untergeordneten Schlüssel oder Nothing, wenn der Basisschlüssel nicht auswertbar ist.</returns>
        Public Shared Function [GetSubKeyNames](_Settings_ As Dictionary(Of String, Dictionary(Of String, Dictionary(Of String, Object))), _BufferKeyPath_ As String) As List(Of String)

            ' Sichert das Ermitteln der direkten Unterschlüsselnamen ab, damit eine nicht auswertbare Struktur als Nothing gemeldet wird.
            Try

                ' Bricht ab, wenn kein Schlüsselpfad übergeben wurde, weil der gewünschte Settings-Bereich sonst nicht eindeutig bestimmt werden kann.
                If _Settings_ Is Nothing = True OrElse _BufferKeyPath_ Is Nothing = True Then

                    ' Meldet fehlende Eingaben oder einen nicht vorhandenen Basisschlüssel durch Nothing.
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

                    ' Meldet fehlende Eingaben oder einen nicht vorhandenen Basisschlüssel durch Nothing.
                    Return Nothing

                End If

                ' Legt die Ergebnisliste für direkte Unterschlüssel an.
                Dim _SubKeyNames_ As New List(Of String)

                ' Durchläuft alle gespeicherten Schlüsselpfade, damit direkte Kinder des Basisschlüssels gefunden werden.
                For Each _StoredKeyPath_ As String In _Settings_.Keys

                    ' Überspringt den Basisschlüssel selbst, weil nur untergeordnete Schlüssel gemeldet werden sollen.
                    If _StoredKeyPath_.Equals(_CleanKeyPath_, StringComparison.OrdinalIgnoreCase) = False Then

                        ' Initialisiert den relativen Restpfad, bevor Root- und Unterpfadfälle ausgewertet werden.
                        Dim _RelativeKeyPath_ As String = Nothing

                        ' Erkennt den Root-Schlüssel, damit Root und Unterpfade beim Lesen und Schreiben getrennt behandelt werden.
                        If _CleanKeyPath_ = "\" Then

                            ' Entfernt den führenden Backslash, damit der gefundene Schlüsselpfad als relativer Unterschlüsselname ausgegeben werden kann.
                            _RelativeKeyPath_ = _StoredKeyPath_.TrimStart("\"c)

                        ' Prüft, ob der gespeicherte Schlüssel unterhalb des Basisschlüssels liegt.
                        ElseIf _StoredKeyPath_.StartsWith(_CleanKeyPath_ & "\", StringComparison.OrdinalIgnoreCase) = True Then

                            ' Schneidet den Basisschlüsselpfad ab, damit nur der relative Unterschlüsselname im Ergebnis steht.
                            _RelativeKeyPath_ = _StoredKeyPath_.Substring((_CleanKeyPath_ & "\").Length)

                        End If

                        ' Prüft, ob ein relativer Unterschlüsselpfad angegeben wurde, bevor der Basispfad erweitert wird.
                        If _RelativeKeyPath_ IsNot Nothing AndAlso _RelativeKeyPath_ <> String.Empty Then

                            ' Trennt den ersten relativen Pfadabschnitt ab, weil nur direkte Unterschlüssel zurückgegeben werden.
                            Dim _SubKeyName_ As String = _RelativeKeyPath_.Split("\"c)(0)

                            ' Verhindert doppelte Unterschlüsselnamen, wenn mehrere tiefere Schlüssel denselben direkten Elternpfad besitzen.
                            If _SubKeyNames_.Contains(_SubKeyName_, StringComparer.OrdinalIgnoreCase) = False Then

                                ' Fügt den eindeutigen direkten Unterschlüsselnamen zur Ergebnisliste hinzu.
                                _SubKeyNames_.Add(_SubKeyName_)

                            End If

                        End If

                    End If

                Next

                ' Sortiert die zurückgegebenen Namen ohne Beachtung der Groß- und Kleinschreibung, damit die Ausgabe stabil und lesbar bleibt.
                _SubKeyNames_.Sort(StringComparer.OrdinalIgnoreCase)

                ' Gibt die gefundenen Unterschlüsselnamen an den Aufrufer zurück.
                Return _SubKeyNames_

            ' Behandelt Auswertungsfehler der gespeicherten Schlüsselpfade und meldet die Unterschlüsselliste als nicht ermittelbar.
            Catch _Exception_ As System.Exception

                ' Meldet eine nicht ermittelbare Unterschlüsselanzahl.
                Return Nothing

            End Try

        End Function

        ''' <summary>
        ''' Gibt die Anzahl der direkt untergeordneten Schlüssel zurück.
        ''' </summary>
        ''' <param name="_Settings_">Die Settings-Struktur, die gelesen, geändert, gespeichert oder geprüft werden soll.</param>
        ''' <param name="_BufferKeyPath_">Der Schlüsselpfad innerhalb der Buffer-Settings-Struktur.</param>
        ''' <returns>Die Anzahl der direkt untergeordneten Schlüssel oder Nothing, wenn die Unterschlüsselliste nicht ermittelt werden konnte.</returns>
        Public Shared Function [GetSubKeyCount](_Settings_ As Dictionary(Of String, Dictionary(Of String, Dictionary(Of String, Object))), _BufferKeyPath_ As String) As Integer?

            ' Liest die direkten Unterschlüsselnamen, damit deren Anzahl ohne doppelte Pfadlogik berechnet werden kann.
            Dim _SubKeyNames_ As List(Of String) = Buffer.Key.GetSubKeyNames(_Settings_, _BufferKeyPath_)

            ' Bricht ab, wenn die Unterschlüsselliste nicht ermittelt wurde, weil daraus keine zuverlässige Anzahl berechnet werden kann.
            If _SubKeyNames_ Is Nothing = True Then

                ' Meldet eine nicht ermittelbare Unterschlüsselanzahl.
                Return Nothing

            End If

            ' Gibt die Anzahl der direkten Unterschlüssel zurück.
            Return _SubKeyNames_.Count

        End Function

    End Class

End Class