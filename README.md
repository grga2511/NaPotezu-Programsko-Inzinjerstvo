# Aplikacija za društvene igre

Početna verzija projekta. Zasad postoje prijava korisnika, popis događaja, detalji te prijava i odjava s događaja.

## Pokretanje

Potreban je Visual Studio 2022 (17.8 ili noviji), radno opterećenje **ASP.NET and web development** i **.NET 8 SDK**.

1. Raspakiraj projekt.
2. Otvori `NaPotezu.sln` u Visual Studiju.
3. Ako je potrebno, postavi `NaPotezu.Web` kao startup project.
4. Pokreni profil `NaPotezu.Web` tipkom F5 ili Ctrl+F5.
5. Stranica se otvara na `http://localhost:5180/Account/Login`.

## Prijava

- E-mail: `demo@napotezu.hr`
- Lozinka: `Igra123!`

Možeš pritisnuti i gumb **Demo prijava**. Podaci su privremeno postavljeni u `AccountController.cs`. Nema baze ni registracije stvarnih računa.

Nakon prijave otvara se tablica događaja. Klikni **Odaberi** uz događaj, a zatim **Prijavi se na događaj**. Nakon prijave pojavljuje se gumb **Odjavi se s događaja**. Broj igrača i status u tablici ažuriraju se na poslužitelju.

Gumb **Odjavi se iz aplikacije** u zaglavlju odjavljuje korisnika iz cijele aplikacije i briše njegove demo prijave. Neprijavljeni korisnik ne može otvoriti događaje.

## Isprobavanje događaja

1. Klikni **Demo prijava** ili unesi demo podatke.
2. Uz **Večer Catana** klikni **Odaberi**.
3. Klikni **Prijavi se na događaj**: broj igrača mijenja se s 3/4 na 4/4.
4. Vrati se na popis i provjeri da piše **Prijavljen**.
5. Osvježi stranicu: tvoja prijava ostaje sačuvana.
6. Ponovno otvori događaj i klikni **Odjavi se s događaja**: broj se vraća na 3/4.
7. **Uno druženje** primjer je popunjenog događaja, pa prijava na njega nije dostupna.

Prijave se spremaju u ASP.NET Core sesiju na poslužitelju, bez baze. Čuvaju se pri osvježavanju i prelasku između stranica, do odjave, isteka sesije ili ponovnog pokretanja poslužitelja. Neaktivna sesija istječe nakon dva sata. Dva preglednika imaju odvojene demo sesije.

Početni broj drugih igrača jest ogledni podatak. U ovoj verziji mijenja se samo tvoje sudjelovanje unutar tvoje sesije; kapacitet se još ne dijeli između stvarnih korisnika. Za stvarne račune i zajedničke kapacitete kasnije treba dodati bazu.

## Gdje se nalazi kod

- `Controllers/AccountController.cs` — provjera demo podataka, prijava i odjava.
- `Controllers/EventsController.cs` — odabir, prijava, odjava i čuvanje demo prijava u sesiji.
- `Controllers/HomeController.cs` — preusmjeravanje na događaje i prikaz pogreške.
- `Models/LoginModel.cs` — podaci obrasca i provjera obaveznih polja.
- `Models/EventModel.cs` — podaci pojedinog događaja.
- `Views/Account/Login.cshtml` — obrazac prijave.
- `Views/Events/Index.cshtml` — popis događaja.
- `Views/Events/Details.cshtml` — detalji i gumbi za prijavu i odjavu.
- `Views/Shared/_Layout.cshtml` — zajedničko zaglavlje i podnožje.
- `wwwroot/css/site.css` — jednostavni CSS.
- `wwwroot/js/site.js` — prikaz i skrivanje lozinke.

Navedene putanje relativne su prema `src/NaPotezu.Web`.

## Git i nastavak rada

Na Git se stavlja cijela mapa koja sadrži `NaPotezu.sln`, `src`, `.gitignore` i ovaj README. `.gitignore` izostavlja `.vs`, `bin`, `obj` i lokalne postavke.

Za novi repozitorij može se koristiti **Git > Create Git Repository** u Visual Studiju. Ako repozitorij već postoji, kloniraj ga i prenesi datoteke u njega.

Kasnije možemo dodati registraciju, bazu korisnika i događaja, stvaranje događaja i rezervacije prostora. Demo prijava trenutačno je samo za prezentaciju.

.NET 8 odabran je za lokalni nastavni prototip kompatibilan s VS 2022. Njegova službena podrška završila je 10. studenoga 2026.; prije produkcijske objave treba prijeći na podržanu verziju.
