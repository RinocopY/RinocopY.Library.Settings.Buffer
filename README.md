# RinocopY.Library.Settings.Buffer

## Deutsche Fassung

### Beschreibung

**RinocopY.Library.Settings.Buffer** stellt einen reinen Arbeitsspeicher-Puffer für RinocopY-Settings bereit. Die Bibliothek verwendet dieselbe Dictionary-Struktur wie FileINI, FileJSON, FileXML und Registry, speichert die Daten aber nicht selbst in eine Datei oder Registry. Dadurch eignet sich Buffer als gemeinsamer Zwischenspeicher für Einstellungen.

### Technische Daten

| Eigenschaft | Wert |
|---|---|
| Zielframework | .NET Framework 4.8 |
| Programmiersprache | Visual Basic .NET |
| Hersteller | Severino Remus / RinocopY |

### Autor

Copyright (c) 2026 Severino Remus / RinocopY.

### Lizenz

Die Nutzung richtet sich nach der Datei `LICENSE.md` im Repository.

### Grundkonzept

Buffer verwaltet Settings direkt in einem Dictionary. Die Funktionen bearbeiten KeyPaths und Werte innerhalb dieser Struktur. Das Dictionary kann anschließend an ein Datei- oder Registry-Projekt übergeben werden.

### Datenmodell

Die Settings-Projekte verwenden gemeinsam diese Dictionary-Struktur:

```vb
Dictionary(Of String, Dictionary(Of String, Dictionary(Of String, Object)))
```

Die erste Ebene ist der logische KeyPath. Die zweite Ebene ist der ValueName. Die dritte Ebene enthält die beiden festen Einträge `Data` und `Type`.

```text
KeyPath
  ValueName
    Data = Wertdaten
    Type = Werttyp als Text
```

Der Root-KeyPath `\` steht für die oberste Ebene des jeweiligen Speicherbereichs. Unterpfade werden mit Backslashes geschrieben, zum Beispiel `\App\Window`. Ein absoluter KeyPath mit abschließendem Backslash wird auf dieselbe eindeutige Form ohne abschließenden Backslash normalisiert.

### Funktionsübersicht

- Erstellen eines leeren Settings-Dictionaries.
- Leeren oder Klonen eines vorhandenen Settings-Dictionaries.
- Anlegen, Löschen und Prüfen logischer KeyPaths.
- Setzen, Lesen, Löschen und Prüfen einzelner Werte.
- Auslesen von Wertnamen, Wertanzahl, Unterkeynamen und Unterkeyanzahl.
- Verwendung derselben Werttypen wie die Datei-Settings-Projekte.

### Öffentliche Funktionen

#### Buffer.Create

Erstellt ein neues leeres Settings-Dictionary. Der Root-KeyPath `\` wird als oberste Ebene angelegt.

#### Buffer.Clear

Leert ein vorhandenes Settings-Dictionary und setzt es wieder auf eine gültige leere Struktur zurück.

#### Buffer.Clone

Erstellt eine Kopie eines vorhandenen Settings-Dictionaries. Die Kopie kann anschließend unabhängig weiterverarbeitet werden.

### Key-Funktionen

#### Buffer.Key.Create

Erstellt einen logischen KeyPath. Fehlende Zwischenpfade werden dabei mit angelegt, damit ein Unterpfad vollständig erreichbar ist.

#### Buffer.Key.Delete

Löscht einen KeyPath nur dann, wenn dieser keine Unterkeys mehr enthält. Damit wird verhindert, dass versehentlich eine komplette Struktur entfernt wird.

#### Buffer.Key.DeleteTree

Löscht einen KeyPath inklusive aller darunterliegenden Unterkeys und Werte. Diese Funktion ist für bewusstes Entfernen eines ganzen Zweigs gedacht.

#### Buffer.Key.Exists

Prüft, ob ein KeyPath vorhanden ist.

#### Buffer.Key.GetSubKeyNames

Gibt die Namen der direkten Unterkeys eines KeyPath zurück. Es werden nur direkte Kinder geliefert, nicht die komplette Baumstruktur.

#### Buffer.Key.GetSubKeyCount

Gibt die Anzahl der direkten Unterkeys eines KeyPath zurück.

### Value-Funktionen

#### Buffer.Value.Set

Erstellt oder überschreibt einen Wert unter einem KeyPath. Dabei werden die Wertdaten unter `Data` und der Werttyp unter `Type` gespeichert.

#### Buffer.Value.Get

Liest die Wertdaten eines vorhandenen Wertes aus und gibt den gespeicherten Inhalt zurück.

#### Buffer.Value.GetValueKind

Liest den gespeicherten Werttyp eines vorhandenen Wertes aus.

#### Buffer.Value.Delete

Löscht einen einzelnen Wert unter einem KeyPath, ohne den KeyPath selbst zu entfernen.

#### Buffer.Value.Exists

Prüft, ob ein bestimmter Wert unter einem KeyPath vorhanden ist.

#### Buffer.Value.GetValueNames

Gibt die Namen aller Werte zurück, die direkt unter einem KeyPath gespeichert sind.

#### Buffer.Value.GetValueCount

Gibt die Anzahl der Werte zurück, die direkt unter einem KeyPath gespeichert sind.

### Werttypen

Die unterstützten Werttypen sind `String`, `ExpandString`, `DWord`, `QWord`, `Binary` und `MultiString`. Die Typbezeichnung wird im Dictionary als Text unter `Type` gespeichert, damit die Daten zwischen den Settings-Projekten austauschbar bleiben.

### Praxisbeispiel

Ein typischer Einsatzfall ist das Erstellen eines Settings-Dictionaries im Arbeitsspeicher. Das Dictionary kann anschließend mit KeyPaths und Werten befüllt und später an ein Datei- oder Registry-Projekt übergeben werden.

```vb
Dim _Settings_ As Dictionary(Of String, Dictionary(Of String, Dictionary(Of String, Object)))

_Settings_ = Buffer.Create()

Buffer.Key.Create(_Settings_, "\App\Window")
Buffer.Value.Set(_Settings_, "\App\Window", "Width", 1024, Buffer.ValueKind.DWord)
Buffer.Value.Set(_Settings_, "\App\Window", "Title", "Demo", Buffer.ValueKind.[String])
```

Der Buffer selbst speichert nichts dauerhaft. Er eignet sich deshalb besonders als Zwischenschicht, wenn Einstellungen vor dem endgültigen Speichern aufgebaut, geprüft oder verändert werden sollen.

### Fehler- und Rückgabeverhalten

Verändernde Funktionen geben eigene Result-Enums zurück. Dadurch kann der aufrufende Code zwischen Erfolg, ungültigen Argumenten, nicht vorhandenen KeyPaths, nicht vorhandenen Werten und allgemeinen Fehlern unterscheiden.

Lesende Funktionen geben den angefragten Wert, eine Liste, eine Anzahl, einen ValueKind oder `Nothing` zurück. `Nothing` bedeutet, dass der Wert nicht ermittelt werden konnte oder dass die übergebene Struktur nicht passend ausgewertet werden konnte. Leere Listen oder der Wert `0` können dagegen gültige Ergebnisse sein, wenn der abgefragte Bereich vorhanden ist, aber keine passenden Untereinträge enthält.

### Hinweise

Buffer schreibt keine Daten auf einen Datenträger und verändert keine Registry. Für dauerhafte Speicherung kann das Dictionary an FileINI, FileJSON, FileXML oder Registry übergeben werden.

---

## English Version

### Description

**RinocopY.Library.Settings.Buffer** provides an in-memory buffer for RinocopY settings. The library uses the same dictionary structure as FileINI, FileJSON, FileXML and Registry, but does not store the data in a file or the registry by itself. This makes Buffer useful as a shared temporary settings store.

### Technical data

| Property | Value |
|---|---|
| Target framework | .NET Framework 4.8 |
| Programming language | Visual Basic .NET |
| Publisher | Severino Remus / RinocopY |

### Author

Copyright (c) 2026 Severino Remus / RinocopY.

### License

Usage is governed by the `LICENSE.md` file in the repository.

### Basic concept

Buffer manages settings directly inside a dictionary. The functions edit KeyPaths and values inside that structure. The dictionary can later be passed to a file or registry project.

### Data model

The settings projects share this dictionary structure:

```vb
Dictionary(Of String, Dictionary(Of String, Dictionary(Of String, Object)))
```

The first level is the logical KeyPath. The second level is the ValueName. The third level contains the two fixed entries `Data` and `Type`.

```text
KeyPath
  ValueName
    Data = value data
    Type = value type as text
```

The root KeyPath `\` represents the top level of the selected storage area. Subpaths use backslashes, for example `\App\Window`. An absolute KeyPath with a trailing backslash is normalized to the same unique form without the trailing backslash.

### Function overview

- Create an empty settings dictionary.
- Clear or clone an existing settings dictionary.
- Create, delete and check logical KeyPaths.
- Set, read, delete and check individual values.
- Read value names, value counts, subkey names and subkey counts.
- Use the same value types as the file-based settings projects.

### Public functions

#### Buffer.Create

Creates a new empty settings dictionary. The root KeyPath `\` is created as the top level.

#### Buffer.Clear

Clears an existing settings dictionary and resets it to a valid empty structure.

#### Buffer.Clone

Creates a copy of an existing settings dictionary. The copy can then be processed independently.

### Key functions

#### Buffer.Key.Create

Creates a logical KeyPath. Missing intermediate paths are created as well so a subpath becomes fully reachable.

#### Buffer.Key.Delete

Deletes a KeyPath only when it no longer contains subkeys. This prevents accidentally removing a complete structure.

#### Buffer.Key.DeleteTree

Deletes a KeyPath including all nested subkeys and values. This function is intended for deliberately removing an entire branch.

#### Buffer.Key.Exists

Checks whether a KeyPath exists.

#### Buffer.Key.GetSubKeyNames

Returns the names of the direct subkeys of a KeyPath. Only direct children are returned, not the complete tree.

#### Buffer.Key.GetSubKeyCount

Returns the number of direct subkeys of a KeyPath.

### Value functions

#### Buffer.Value.Set

Creates or overwrites a value below a KeyPath. The value data is stored under `Data` and the value type under `Type`.

#### Buffer.Value.Get

Reads and returns the data of an existing value.

#### Buffer.Value.GetValueKind

Reads the stored type of an existing value.

#### Buffer.Value.Delete

Deletes a single value below a KeyPath without removing the KeyPath itself.

#### Buffer.Value.Exists

Checks whether a specific value exists below a KeyPath.

#### Buffer.Value.GetValueNames

Returns all value names that are stored directly below a KeyPath.

#### Buffer.Value.GetValueCount

Returns the number of values stored directly below a KeyPath.

### Value types

The supported value types are `String`, `ExpandString`, `DWord`, `QWord`, `Binary` and `MultiString`. The type name is stored as text under `Type` so the data remains interchangeable between the settings projects.

### Practical example

A typical use case is creating a settings dictionary in memory. The dictionary can then be filled with key paths and values and later passed to a file or registry project.

```vb
Dim _Settings_ As Dictionary(Of String, Dictionary(Of String, Dictionary(Of String, Object)))

_Settings_ = Buffer.Create()

Buffer.Key.Create(_Settings_, "\App\Window")
Buffer.Value.Set(_Settings_, "\App\Window", "Width", 1024, Buffer.ValueKind.DWord)
Buffer.Value.Set(_Settings_, "\App\Window", "Title", "Demo", Buffer.ValueKind.[String])
```

The buffer itself does not persist data. It is therefore useful as an intermediate layer when settings should be built, checked or modified before final storage.

### Error and result behavior

Modifying functions return dedicated result enums. This allows calling code to distinguish between success, invalid arguments, missing key paths, missing values and general errors.

Read functions return the requested value, a list, a count, a ValueKind or `Nothing`. `Nothing` means that the value could not be determined or that the supplied structure could not be evaluated correctly. Empty lists or the value `0` can still be valid results when the queried area exists but contains no matching child entries.

### Notes

Buffer does not write data to disk and does not modify the registry. For persistent storage, the dictionary can be passed to FileINI, FileJSON, FileXML or Registry.