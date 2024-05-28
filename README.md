# Integratieproject 1 - 2023-2024

## Teamleden

- Bryan Cant
- Olivier Christiaens
- Joppe Dechamps
- Lendert Scheers
- Razmik Barseghyan

## Projectomschrijving

In dit project hebben we een webapplicatie ontwikkeld met behulp van .NET en HTML. De webapplicatie stelt jongeren in staat hun ideeën te delen over verschillende thema's waarvan zij vinden dat er verbeteringen nodig zijn binnen hun gemeente, stad of organisatie. Daarnaast kunnen jongeren de voortgang van de ideeën die ze willen volgen bijhouden.

Leden van een organisatie of lokale overheid kunnen vragenlijsten creëren over bepaalde thema's en deze delen met de jongeren. De jongeren kunnen deze vragenlijsten beantwoorden door zich in een bepaald vakje te positioneren met behulp van een camera, die vervolgens hun antwoorden registreert.

### Hiërarchie van het Platform

Onze hiërarchie van platform tot de vragenlijst ziet er als volgt uit:

**Platform**

⬇️

**Subplatform**

⬇️

**Thema**

⬇️

**Subthema**

⬇️

**Vragenlijst**

### Functies en Rechten

- **Hoofdadmin**
  - Kan meerdere platformen aanmaken en managers hieraan toevoegen.

- **Manager**
  - Kan aan zijn subplatform andere managers en begeleiders toevoegen.
  - Kan themas's aanmaken en hieraan subthema's linken. Een subthema kan een vragenlijst bevatten.

- **Begeleider**
  - Kan alleen een vragenlijst starten, pauzeren en stoppen.
  - Kan notities aanmaken per vraag en deze later bekijken of aanpassen.

## Aanvullende informatie

### Instructies voor het Runnen van de Applicatie

- In `Phygital.UI/ClientApp` voer je `npm install` uit om de node_modules te installeren.

### Starten van de Vragenlijst met Camera

- Om de camera te laten werken, moet je de app 'Droidcam' downloaden op je smartphone en op het apparaat dat je gaat gebruiken voor de camera. Om de verbinding tussen de twee apparaten te starten, kun je een wifi-netwerk gebruiken. Als dit niet werkt, kun je je smartphone met een kabel verbinden met je apparaat. Dit vereist wel meer werk om alles in orde te zetten.

- [Link naar Droidcam](https://droidcam.app/)

- [Link om Developer Mode aan te zetten op Android](https://www.delasign.com/blog/how-to-enable-developer-mode-on-an-android-phone-or-tablet/)
- [Link om Developer Mode aan te zetten op iOS](https://www.wikihow.com/Enable-Developer-Mode-on-an-iPhone)

### Inloggegevens voor Testgebruikers

- **Hoofdadmin / Platformbeheerder**
  - Gebruikersnaam: `HeadMan`
  - Wachtwoord: `Admin123*`

- **Manager / Lokale overheid of organisatie**
  - Gebruikersnaam: `Manager`
  - Wachtwoord: `Manager123*`

- **Guide / Begeleider**
  - Gebruikersnaam: `Guide`
  - Wachtwoord: `Guide@123`

### Opmerkingen

- Als je als manager een nieuwe manager of begeleider wilt toevoegen, ontvang je een e-mail op het opgegeven e-mailadres. Let op dat deze e-mail mogelijk in je spamfolder terechtkomt.