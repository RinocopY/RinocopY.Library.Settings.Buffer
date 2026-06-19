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
    ''' Beschreibt die unterstützten Wertarten für gespeicherte Settings-Werte.
    ''' </summary>
    Public Enum ValueKind

        ' Kennzeichnet einen einfachen Textwert.
        [String] = 1

        ' Kennzeichnet einen erweiterbaren Textwert mit möglichen Umgebungsvariablen.
        [ExpandString] = 2

        ' Kennzeichnet Binärdaten als Bytearray.
        [Binary] = 3

        ' Kennzeichnet einen 32-Bit-Ganzzahlwert.
        [DWord] = 4

        ' Kennzeichnet mehrere Textwerte als Zeichenkettenarray.
        [MultiString] = 7

        ' Kennzeichnet einen 64-Bit-Ganzzahlwert.
        [QWord] = 11

    End Enum

End Class