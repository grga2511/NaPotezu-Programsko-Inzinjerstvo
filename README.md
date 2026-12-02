# Aplikacija za društvene igre

Studentski projekt aplikacije za dogovaranje igranja društvenih igara.
Aplikacija je napravljena u C# koristeći ASP.NET Core MVC.

## Što trenutačno radi

- Prijava korisnika i odjava iz aplikacije.
- Pregled i odabir događaja.
- Prikaz detalja događaja.
- Prijava i odjava s događaja.
- Prikaz broja igrača i provjera slobodnih mjesta.

## Pokretanje

Potreban je Visual Studio 2022 s instaliranim .NET 8 SDK-om
i opcijom "ASP.NET and web development".

1. Preuzmi ili kloniraj projekt.
2. Otvori NaPotezu.sln u Visual Studiju.
3. Pokreni projekt tipkom F5.

## Podaci za prijavu

E-mail: demo@napotezu.hr
Lozinka: Igra123!

Može se koristiti i gumb "Demo prijava".

## Kako aplikacija radi

Nakon prijave prikazuje se popis događaja. Klikom na "Odaberi"
otvaraju se detalji događaja i mogućnost prijave.

Prijavom se povećava broj igrača, a odjavom se mjesto oslobađa.
Na popunjen događaj nije moguće prijaviti se.

Događaji i početni broj igrača zasad su ogledni podaci.
Tvoje prijave čuvaju se privremeno u sesiji na poslužitelju,
bez baze podataka. Ostaju nakon osvježavanja stranice,
ali se brišu odjavom iz aplikacije, istekom sesije ili
ponovnim pokretanjem poslužitelja.

## Gdje se nalazi kod

Unutar mape src/NaPotezu.Web:

- Controllers/AccountController.cs – prijava i odjava korisnika.
- Controllers/EventsController.cs – pregled događaja i upravljanje prijavama.
- Models – podaci za prijavu i model događaja.
- Views – stranice koje se prikazuju korisniku.
- Views/Shared/_Layout.cshtml – zajedničko zaglavlje i podnožje.
- wwwroot/css/site.css – izgled stranica.
- wwwroot/js/site.js – prikazivanje i skrivanje lozinke.
- Program.cs – pokretanje i postavke aplikacije.
