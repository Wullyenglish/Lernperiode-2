# Lern-Periode 2

## fertiges Projekt

Mein Programm ist ein Schulplaner. Man kann Prüfungen, Hausaufgaben und andere Termine hinzufügen, ändern und löschen. Zu jedem Termin lassen sich Notizen und eine Priorität speichern. Die Suche findet Termine nach Name oder Fach. Im Kalender und im Reiter «Woche» sieht man anstehende Termine.

Man kann Termine kopieren und für bis zu 52 Wochen wiederholen. Die erste Woche zählt dabei mit. Beim Kopieren werden die Eingaben vorbereitet. Erst mit «Hinzufügen» wird der neue Termin gespeichert. Wiederholte Termine werden einzeln angelegt und einzeln bearbeitet.

<img width="1136" height="820" alt="Schulplaner" src="https://github.com/user-attachments/assets/68406d24-9dc8-4352-b5b8-179fc5aed350" />

<img width="1136" height="820" alt="Suche" src="https://github.com/user-attachments/assets/e549c53d-9457-4479-996a-ce97c540b640" />

Mit Ctrl+F kommt man zur Suche und mit Ctrl+N zu einem neuen Termin. Enter übernimmt die ausgewählte Tabellenzeile in die Eingabefelder. Im Notizfeld fügt Enter eine neue Zeile ein. «Filter zurücksetzen» leert die Suche und setzt die drei Filter auf «Alle».

Die Termine werden beim Schliessen unter `%LOCALAPPDATA%\Schulplaner\termine.json` gespeichert. Eine Sicherung kann als JSON-Datei exportiert und wieder geladen werden. Für andere Programme gibt es einen CSV-Export. Erinnerungen erscheinen beim Start oder über den Button «Erinnerungen».

## Projekt

Mein neues Projekt ist ein Schul- und Prüfungsplaner in C# mit Windows Forms. Man soll Prüfungen, Hausaufgaben und andere Termine eintragen und verwalten können. Später möchte ich noch weitere Funktionen wie einen Kalender und Erinnerungen hinzufügen.

## Grob-Planung

Ich möchte ein C#-Programm erstellen, mit dem ich meine Prüfungen und Hausaufgaben organisieren kann. Man soll Termine hinzufügen, bearbeiten und löschen können. Die Termine sollen gespeichert werden, damit sie beim nächsten Start noch vorhanden sind.

## 16.10.2026

- [x] Ein neues Windows-Forms-Projekt erstellen und das Hauptfenster mit einem Titel gestalten.
- [x] Textfelder für den Namen, das Fach und das Datum eines Termins hinzufügen.

Ich habe heute das Hauptfenster für meinen Schulplaner erstellt und gestaltet. Danach habe ich die Textfelder für den Namen, das Fach und das Datum hinzugefügt. Dabei hatte ich keine grösseren Probleme gehabt.

## Hausaufgaben vom 16.10.2026

- [x] Einen Button zum Hinzufügen von Terminen erstellen und die eingegebenen Daten beim Anklicken mit einer MessageBox anzeigen.

Ich habe einen Hinzufügen-Button erstellt und mit einem Klick-Ereignis verbunden. Beim Anklicken werden Name, Fach und Datum aus den Textfeldern gelesen und in einer MessageBox angezeigt.

## 23.10.2026
- [x] Prüfen, ob Name und Fach ausgefüllt sind, und bei fehlenden Angaben eine Meldung anzeigen.
- [x] Das Datumsfeld durch einen DateTimePicker ersetzen, damit ein gültiges Datum ausgewählt werden kann.
- [x] Eine Tabelle mit den Spalten Name, Fach und Datum auf dem Formular einfügen.
- [x] Den Hinzufügen-Button so erweitern, dass neue Termine in der Tabelle erscheinen und die Eingabefelder danach geleert werden.

Heute haben wir den Schulplaner erweitert: Name und Fach werden vor dem Hinzufügen geprüft, und das Datum wird mit einem DateTimePicker ausgewählt. Neue Termine erscheinen in einer Tabelle mit den Spalten Name, Fach und Datum. Nach dem Hinzufügen werden die Eingaben zurückgesetzt. Ausserdem haben wir einen Löschen-Button eingebaut und einen Fehler behoben, durch den das Löschen nicht funktionierte. Als Nächstes wollen wir die Termine speichern, damit sie nach einem Neustart erhalten bleiben.

## Hausaufgaben vom 16.10.2026

- [x] In Form1.cs eine Methode erstellen, die alle Termine aus der Tabelle sammelt.

Ich habe eine Methode eingebaut, die alle Termine aus der Tabelle ausliest. Dabei musste ich darauf achten, dass leere Zellen keinen Fehler verursachen. Die Termine werden aber noch nicht gespeichert.

## 30.10.2026
- [x] Die Termine beim Schliessen des Programms in einer JSON-Datei speichern.
- [x] Die gespeicherten Termine beim Start laden und wieder in der Tabelle anzeigen.
- [x] Testen, ob hinzugefügte und gelöschte Termine nach einem Neustart korrekt angezeigt werden.
- [x] Einen Termin in der Tabelle auswählen und seine Daten in die Eingabefelder übernehmen.
Heute habe ich meinen Schulplaner erweitert. Ich kann Termine jetzt hinzufügen, bearbeiten und löschen. Sie werden gespeichert und beim nächsten Start wieder geladen. Ausserdem habe ich einen Kalender und Erinnerungen für anstehende Termine eingebaut.

## Hausaufgaben vom 30.10.2026
- [x] Ein einheitliches Farbschema für das Fenster, die Buttons und die Tabelle gestalten.

## 06.11.2026
- [x] Abstände, Schriftgrössen und die Anordnung der Elemente verbessern, damit das Fenster übersichtlicher wird.
- [x] Einen Filter einbauen, der nur Prüfungen, Hausaufgaben oder andere Termine anzeigt.
- [x] Die Termine nach Datum sortieren, sodass die nächsten Termine oben stehen.
- [x] Termine als erledigt markieren und in der Tabelle entsprechend anzeigen.

Ich habe die Hausaufgaben und die Aufgaben vom für den 06.11.2026 beide am 01.11.2026 gemacht.
Ich habe die Farben, Schriftgrössen und Abstände im Schulplaner verbessert. Ausserdem kann ich Termine nach Art filtern, nach Datum sortieren und als erledigt markieren. Der Status bleibt auch nach einem Neustart gespeichert.

## 13.11.2026

- [x] Löschen absichern: Den Terminnamen in der Bestätigung anzeigen und «Ja» und «Nein» testen.
- [x] Statusfilter: Nach «Offen» oder «Erledigt» filtern und den Filter mit der Terminart kombinieren.
- [x] Überfällige Termine: Offene Termine vor heute farblich markieren und die Farbe unter der Tabelle erklären.
- [x] Notizen: Ein mehrzeiliges Notizfeld einbauen und prüfen, ob die Notiz nach einem Neustart wieder angezeigt wird.

Heute habe ich überfällige Termine farblich markiert und ein Notizfeld für meine Termine ergänzt. Die Notiz verschwand zuerst beim Wechseln zwischen Terminen, weil sie beim Ändern noch nicht übernommen wurde. Danach habe ich das Speichern und Laden der Notizen ergänzt und geprüft, ob sie nach einem Neustart erhalten bleiben.

## Hausaufgaben vom 13.11.2026

- [x] Über der Tabelle anzeigen, wie viele Termine offen, erledigt und überfällig sind.

Ich habe über der Tabelle Zähler für offene, erledigte und überfällige Termine eingebaut. Sie aktualisieren sich automatisch, wenn du Termine hinzufügst, änderst, löschst oder ihren Status wechselst.

## 20.11.2026

- [x] Beim Hinzufügen vor einem doppelten Termin mit gleichem Namen, Fach und Datum warnen.
- [x] Einen Button einbauen, mit dem ich meine Termine als CSV-Datei exportieren kann.
- [x] Für Termine eine Priorität wie «Niedrig», «Mittel» oder «Hoch» hinzufügen und speichern.
- [x] Das letzte Löschen rückgängig machen können und prüfen, ob der richtige Termin zurückkommt.

Ich habe eine Warnung vor doppelten Terminen und einen CSV-Export eingebaut. Ausserdem kann ich Terminen eine Priorität geben und speichern sowie den zuletzt gelöschten Termin wiederherstellen.

## Hausaufgaben vom 20.11.2026

- [x] Einen Prioritätsfilter einbauen und ihn mit den bestehenden Filtern für Terminart und Status kombinieren. 

Ich habe einen Prioritätsfilter eingebaut, mit dem ich Termine nach «Niedrig», «Mittel» oder «Hoch» anzeigen kann. Er funktioniert zusammen mit den Filtern für Terminart und Status; beim Anordnen der Felder musste ich noch eine kleine Überlappung beheben.

## 27.11.2026
- [x] Eine Wochenübersicht anzeigen, die offene Termine der nächsten sieben Tage nach Datum sortiert auflistet.
- [x] Auch beim Ändern vor doppelten Terminen warnen, ohne den ausgewählten Termin selbst als Duplikat zu zählen.

Ich habe im Schulplaner eine Wochenübersicht eingebaut. Sie zeigt die offenen Termine für heute und die nächsten sechs Tage nach Datum sortiert. Beim Ändern eines Termins erscheint jetzt auch eine Warnung, wenn ein anderer Termin denselben Namen, dasselbe Fach und dasselbe Datum hat.

## Hausaufgaben vom 27.11.2026
- [x] Einen Button für eine Sicherungskopie der Termine einbauen und prüfen, ob Notizen und Prioritäten darin enthalten sind.
- [x] Unter dem Kalender den Reiter «Woche» hinzufügen.

Ich habe einen Button eingebaut, mit dem man alle Termine als Sicherungskopie speichern kann. Beim Test waren die Notizen und Prioritäten mit dabei. Ausserdem habe ich geprüft, dass der Reiter «Woche» die offenen Termine der nächsten sieben Tage nach Datum sortiert anzeigt.

## 04.12.26
- [x] Offene Termine der nächsten sieben Tage nach Datum sortiert anzeigen.
- [x] Beim Ändern vor doppelten Terminen warnen und den ausgewählten Termin bei der Prüfung überspringen.

Heute habe ich die Wochenübersicht und die Duplikatwarnung beim Ändern geprüft. Beide Funktionen waren bereits eingebaut und haben die Tests bestanden.

## Hausaufgaben vom 04.12.26

- [x] Sicherung laden: Eine gespeicherte JSON-Datei auswählen, die Termine daraus anzeigen und prüfen, ob Notizen und Prioritäten erhalten bleiben.

Ich habe den Button „Sicherung laden“ eingebaut. Du kannst eine JSON-Datei auswählen; vor dem Ersetzen der aktuellen Termine erscheint eine Bestätigung. Notizen und Prioritäten werden übernommen, und beim Schliessen wird der wiederhergestellte Stand gespeichert.

## 11.12.26
- [x] Eine Suche einbauen, mit der man Termine nach Name oder Fach findet.
- [x] Beim Anklicken eines Termins im Reiter «Woche» den passenden Eintrag in der Tabelle auswählen, damit man ihn direkt bearbeiten kann.

Ich habe eine Suche eingebaut, mit der du Termine nach Name oder Fach finden kannst. Beim Tippen zeigt die Tabelle automatisch die passenden Einträge an.

Beim Anklicken eines Termins in "Woche" wird der passende Eintrag in der Termintabelle ausgewählt und sichtbar gemacht. Über "Bearbeiten" oder einen Doppelklick kannst du ihn direkt bearbeiten.

## Hausaufgaben vom 11.12.26 und die Aufgaben für den 18.12.26
- [x] Einen Button "Duplizieren" einbauen, der den ausgewählten Termin mit Fach, Notizen und Priorität kopiert und vor dem Speichern ein neues Datum auswählen lässt.
- [x] Wiederkehrende Termine hinzufügen: Beim Erstellen auswählen können, ob ein Termin einmalig oder während einer angegebenen Anzahl Wochen wiederholt wird.
- [x] Tastenkürzel ergänzen: Mit Ctrl+F die Suche auswählen, mit Ctrl+N einen neuen Termin vorbereiten und mit Enter einen ausgewählten Termin zum Bearbeiten übernehmen.
- [x] Einen Button "Filter zurücksetzen" einbauen, der Suche, Terminart, Status und Priorität zurücksetzt, und die Anordnung der Such- und Filterfelder fertig gestalten.
- [x] In der README den Abschnitt "Fertiges Projekt" mit einer Beschreibung und Screenshots ergänzen und eine Reflexion mit 100–200 Wörtern über meine Arbeitsweise schreiben.
- [ ] Das Projekt abschliessen: Den Code aufräumen, verständliche Kommentare ergänzen und Code, README sowie Screenshots auf GitHub hochladen und für die Abgabe kontrollieren.

Ich habe einen Button zum Duplizieren und eine wöchentliche Wiederholung ergänzt. Ausserdem gibt es jetzt die Tastenkürzel Ctrl+F, Ctrl+N und Enter sowie einen Button zum Zurücksetzen der Suche und Filter. Die Felder sind neu angeordnet. Die Funktionen wurden mit getrennten Beispieldaten geprüft.

## Reflexion

In dieser Lern-Periode habe ich meinen Schulplaner Schritt für Schritt erweitert. Am Anfang konnte ich nur einen Namen, ein Fach und ein Datum eingeben. Danach kamen die Tabelle, das Speichern und weitere Funktionen dazu. Bei den Notizen gab es ein Problem, weil Änderungen beim Wechseln zwischen Terminen verloren gingen. Dadurch musste ich genauer darauf achten, wann Daten aus den Feldern übernommen werden. Auch die Warnung vor doppelten Terminen brauchte beim Bearbeiten eine eigene Prüfung, damit der ausgewählte Termin sich nicht selbst als Duplikat erkennt. Bei Fragen zur Umsetzung habe ich ChatGPT als Hilfe verwendet. Für mich ist dabei wichtig, den Code danach selbst durchzugehen und erklären zu können. Rückblickend würde ich die Zeit für das Anordnen der Oberfläche und die Dokumentation früher einplanen. Beim nächsten Projekt möchte ich kleinere Arbeitsschritte festlegen und nach jeder Änderung auch das Speichern und erneute Laden berücksichtigen.
