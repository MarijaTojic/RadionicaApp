# RadionicaApp

Web aplikacija za organizaciju radionica i prijavu učesnika, urađena u ASP.NET MVC 5.

## Funkcionalnosti

**Učesnik**
- registracija i prijava na sistem
- pregled aktivnih radionica i slobodnih mesta
- prijava na radionicu i otkazivanje (najkasnije 24 h pre početka)
- pregled, filtriranje i sortiranje svojih prijava

**Predavač**
- kreiranje i brisanje svojih radionica
- pregled prijavljenih učesnika sa filtriranjem i sortiranjem

**Administrator**
- kreiranje, izmena i blokiranje predavača (blokiranjem se brišu i njegove radionice)
- pretraga i sortiranje predavača

## Tehnologije

- C#, ASP.NET MVC 5 (.NET Framework 4.7.2)
- Razor, Bootstrap, jQuery
- čuvanje podataka u JSON fajlovima (`App_Data`), uz Newtonsoft.Json

## Pokretanje

Potrebni su Windows i Visual Studio sa paketom „ASP.NET and web development“.

1. Klonirati repozitorijum:
   ```
   git clone https://github.com/MarijaTojic/RadionicaApp.git
   ```
2. Otvoriti `RadionicaApp.sln`.
3. Uraditi **Build** (NuGet paketi se preuzimaju pri prvom build-u).
4. Pokrenuti sa **F5** (IIS Express).
