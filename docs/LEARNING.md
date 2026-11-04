# Oppimispäiväkirja

## 2026-11-03: WebSocket-syöte ja ensimmäiset askeleet C#:lla

- Coinbase Exchange tarjoaa julkisen WebSocket-syötteen markkinadatalle. Yhteys avataan subscribe-viestillä.
- Ticker-viesti lähtee jokaisesta kaupasta. Siinä on kaupan tiedot (`price`, `last_size`, `side`, `trade_id`), tilanne kaupan jälkeen (`best_bid`, `best_ask`) ja 24 h tilastot.
- `trade_id` yksilöi kaupan. `sequence` on juokseva numero kaikille orderbook-tapahtumille, joten tickerissä se hyppii normaalisti.
- Spread on parhaan myynti- ja ostotarjouksen erotus. Kapea spread kertoo likvidistä markkinasta.
- Hinnat tulevat merkkijonoina, koska liukuluvut eivät esitä desimaalilukuja tarkasti.
- C# on kieli ja .NET on alusta (runtime, standardikirjasto, työkalut). ASP.NET Core on kehys .NETin päällä.
- `.csproj` on projektin keskus (Vähän kuin package.json). Editori tarvitsee sen tulkitakseen koodin oikein, muuten tulee virheellisiä virheilmoituksia.
- `dotnet build` antaa virheet rivinumeroineen. Korjaa aina ensimmäinen virhe ensin, koska muut voivat johtua siitä.

## 2026-11-04: Viestien kokoaminen, JSON ja tila

### Viestien pilkkoutuminen
- Verkko siirtää tavuja, ei viestejä. Iso viesti voi tulla useana palana, ja `EndOfMessage` kertoo, milloin viesti on kokonainen.
- Palat kootaan `StringBuilder`illä, ja kokoaja tyhjennetään vasta käsittelyn jälkeen.
- Puskuri tarvitaan, koska viestin koko ei ole tiedossa etukäteen ja muistinkäyttö pitää rajata. Pieni puskuri testauksessa paljastaa virheet, jotka iso piilottaisi.

### JSON-parsinta
- `System.Text.Json` jättää täsmäämättömät kentät oletusarvoihin ilman virhettä (product_id vs ProductId). Parsittu data pitää siis aina tarkistaa.
- Snake_case-nimet hoidetaan `JsonNamingPolicy.SnakeCaseLower`-asetuksella, ja merkkijononumerot `JsonNumberHandling.AllowReadingFromString`-asetuksella. Asetukset luodaan kerran silmukan ulkopuolella.
- `decimal` on tarkka kymmenjärjestelmän tyyppi rahalle, `double` pyöristää.
- Kanavassa kulkee useita viestityyppejä (esim. `subscriptions`), joten tyyppi tarkistetaan ennen käsittelyä.

### Tila ja null
- Viestien välillä säilyvä tila (kokoaja, edellinen hinta) määritellään silmukan ulkopuolella.
- Nullable-tyyppi (`decimal?`) ilmaisee rehellisesti "ei arvoa vielä", toisin kuin 0, joka olisi väärää dataa.
- `?.` estää kaatumisen, jos olio on null.

### C#-syntaksia
- `=` on sijoitus ja `==` vertailu, `&&` on looginen JA, ehto kirjoitetaan sulkeisiin.
- Isot ja pienet kirjaimet erotellaan (`Console`, ei `console`).

### Päivän tärkein opetus
Hiljaa väärä data on vaarallisempaa kuin kaatuminen. Tämä toistui kolmesti: katkenneet viestit, täsmäämättömät kentät ja `subscriptions`-viesti.
