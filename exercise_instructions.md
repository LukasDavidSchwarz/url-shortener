# Coding Challenge: URL Shortener mit Analytics

## Einleitung

Willkommen zur Coding Challenge! Du baust eine REST-API für einen URL-Shortener-Service mit Analytics-Funktionalität – vergleichbar mit einem stark vereinfachten bit.ly.

**Zeitrahmen:** ca. 2–3 Stunden
**Sprache & Framework:** frei wählbar zwischen Ruby on Rails oder ASP.NET Core
**Abgabe:** Git-Repository (z.B. als ZIP oder Link zu GitHub/GitLab)

Tipp: Beue lieber **weniger Features** dafür aber sauber umgesetzt.

---

## Aufgabenstellung

Implementiere eine REST-API, mit der Nutzer lange URLs zu kurzen Links verkürzen können. Jeder Aufruf eines Kurzlinks soll getrackt werden, damit man später Statistiken auswerten kann.

### Funktionale Anforderungen

**Link erstellen**
Der Nutzer schickt eine lange URL an die API und bekommt einen Kurzlink zurück. Optional kann er einen Wunsch-Slug (z.B. `meine-aktion`) und ein Ablaufdatum angeben. Wenn kein Slug angegeben wird, generiert das System einen zufälligen, eindeutigen Slug.

**Link aufrufen**
Beim Aufruf des Kurzlinks (`GET /{slug}`) wird der Nutzer zur Original-URL weitergeleitet. Jeder Aufruf wird mitgeloggt – inklusive Zeitstempel, Referrer und User-Agent.

**Statistiken abrufen**
Über einen separaten Endpunkt können Statistiken zu einem Kurzlink abgerufen werden: Gesamtanzahl Klicks, Klicks pro Tag, Top-Referrer und Top-User-Agents.

**Link deaktivieren**
Ein Link kann deaktiviert werden. Ab dann liefert der Aufruf des Kurzlinks einen Fehler statt einer Weiterleitung.

**Ablauf**
Wenn ein Link ein Ablaufdatum hat und dieses überschritten ist, wird er nicht mehr weitergeleitet.

### Endpunkte (Vorschlag)

Du kannst die Routen anpassen, solange sie konsistent und ressourcen-orientiert sind.

| Methode | Pfad | Zweck |
|---|---|---|
| `POST` | `/api/links` | Neuen Kurzlink erstellen |
| `GET` | `/api/links/{slug}` | Metadaten zu einem Link abrufen |
| `GET` | `/api/links/{slug}/stats` | Klick-Statistiken abrufen |
| `DELETE` | `/api/links/{slug}` | Link deaktivieren |
| `GET` | `/{slug}` | Weiterleitung zur Original-URL (mit Klick-Tracking) |

### Beispiel-Requests

**Link anlegen:**
```http
POST /api/links
Content-Type: application/json

{
  "url": "https://www.example.com/sehr/langer/pfad?mit=parametern",
  "slug": "aktion-2025",
  "expires_at": "2025-12-31T23:59:59Z"
}
```

**Erwartete Antwort:**
```http
HTTP/1.1 201 Created
Location: /aktion-2025

{
  "slug": "aktion-2025",
  "short_url": "http://localhost:3000/aktion-2025",
  "url": "https://www.example.com/sehr/langer/pfad?mit=parametern",
  "expires_at": "2025-12-31T23:59:59Z",
  "created_at": "2026-05-05T10:15:00Z"
}
```

**Statistiken abrufen:**
```http
GET /api/links/aktion-2025/stats
```

**Erwartete Antwort:**
```json
{
  "slug": "aktion-2025",
  "total_clicks": 142,
  "clicks_per_day": [
    { "date": "2026-05-03", "count": 50 },
    { "date": "2026-05-04", "count": 60 },
    { "date": "2026-05-05", "count": 32 }
  ],
  "top_referrers": [
    { "referrer": "https://twitter.com", "count": 80 },
    { "referrer": "https://news.ycombinator.com", "count": 30 }
  ],
  "top_user_agents": [
    { "user_agent": "Mozilla/5.0 ...", "count": 95 }
  ]
}
```

---

## Technische Vorgaben

**Persistenz:** in-memory oder eine eingebettete Datenbank (SQLite, LiteDB) – beides ist okay. Begründe deine Wahl im README.

**Validierung:** Eingaben müssen geprüft werden. Insbesondere:
- Die übergebene URL muss eine gültige HTTP/HTTPS-URL sein
- Wunsch-Slugs müssen URL-safe sein und dürfen keine reservierten Werte (`api`, `admin` etc.) enthalten
- Ein bereits vergebener Slug darf nicht erneut vergeben werden

**Fehlerbehandlung:** Strukturierte Fehlerantworten mit passenden HTTP-Statuscodes.

**Tests:** Mindestens für die Kernlogik. Der Umfang ist deine Entscheidung – aber begründe sie.

**Dokumentation:** Ein README mit Setup-Anleitung, Architekturentscheidungen, Annahmen und – falls vorhanden – Trade-offs und bewusst weggelassenen Aspekten.

---

## Was wir nicht brauchen

Damit du dich auf das Wesentliche konzentrieren kannst, brauchst du **nicht**:

- Authentifizierung / Multi-User-Funktionalität
- Frontend / UI
- Deployment / Containerisierung
- Komplexe Datenbankschemata mit Migrations-Setup (für 2–3 Stunden zu viel)
- Geo-IP-Tracking für Klicks
- Vollständige OpenAPI-Spezifikation (gerne aber als Bonus)

---

## Bewertungskriterien

Wir bewerten in folgenden Dimensionen:

**API-Design**
Sind die Endpunkte ressourcen-orientiert? Werden HTTP-Statuscodes korrekt verwendet (201, 301/302, 404, 409, 410, 422)? Sind die Antwortformate konsistent?

**Architektur & Codequalität**
Ist die Logik sinnvoll in Schichten aufgeteilt (HTTP-Handler, Domain/Service-Logik, Persistenz)? Gibt es klare Verantwortlichkeiten? Ist der Code lesbar und idiomatisch für die gewählte Sprache?

**Domänenmodellierung**
Sind Konzepte wie "Link", "Klick" und "Statistik" sauber modelliert? Liegen Geschäftsregeln (Ablauf, Deaktivierung, Slug-Eindeutigkeit) in der Domäne und nicht in der HTTP-Schicht?

**Slug-Generierung**
Wie werden Slugs generiert? Wie werden Kollisionen behandelt? Wird auf Vorhersagbarkeit geachtet?

**Tracking-Implementierung**
Beeinflusst das Tracking die Performance des Redirects? Ist es synchron oder asynchron? Werden die Daten so gespeichert, dass die Statistiken effizient berechnet werden können?

**Validierung & Fehlerbehandlung**
Werden Eingaben sauber geprüft? Sind Fehlerantworten aussagekräftig und konsistent?

**Tests**
Werden Domänenregeln und Edge Cases getestet (abgelaufener Link, deaktivierter Link, Slug-Kollision, ungültige URL, nicht existenter Slug)? Sind Tests deterministisch (Stichwort: Zeitabhängigkeit)?

**Dokumentation & Git-Historie**
Ist das README hilfreich? Erklärt es Entscheidungen und Trade-offs? Ist die Commit-Historie nachvollziehbar?

---

## Erwartete Edge Cases

Diese Fälle solltest du explizit bedenken (auch wenn du nicht alle implementieren musst, sollten sie zumindest im README erwähnt werden):

- Aufruf eines nicht existierenden Slugs → was wird zurückgegeben?
- Aufruf eines abgelaufenen Links → 410 Gone? 404 Not Found?
- Aufruf eines deaktivierten Links → derselbe oder ein anderer Statuscode?
- Wunsch-Slug ist bereits vergeben → 409 Conflict
- Wunsch-Slug ist ein reserviertes Wort (`api`, `admin`, `health`) → 422 oder 400
- Übergebene URL ist syntaktisch ungültig → 422
- Statistiken werden für einen nicht existierenden Slug abgefragt → 404
- Was passiert bei sehr vielen gleichzeitigen Klicks auf denselben Link? (Race Conditions zumindest gedanklich adressieren)

---

## Bonus (nur wenn Zeit übrig)

Diese Punkte sind **kein Muss**. Falls du Zeit hast und Lust, fühl dich frei:

- OpenAPI-/Swagger-Dokumentation
- Strukturiertes Logging
- Rate Limiting für die `POST /api/links`-Route
- Überlegungen zu Skalierung im README (z.B. wie würdest du das für Millionen Klicks pro Tag aufbauen?)
- Healthcheck-Endpunkt

---

## Abgabe

Nach der Abgabe vereinbaren wir ein Folgegespräch (ca. 30 Minuten), in dem du deinen Code vorstellst. Sei bereit, deine Architekturentscheidungen zu erklären, Trade-offs zu diskutieren und zu erläutern, was du bei mehr Zeit anders machen würdest.

Wir freuen uns auf deine Lösung – viel Spaß beim Bauen!
