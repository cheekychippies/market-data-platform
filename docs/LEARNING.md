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

## 2026-12-14: Uudelleenyhdistäminen ja poikkeusten käsittely

### Mitä tehtiin
- Kaksi sisäkkäistä silmukkaa: ulompi luo jokaiselle yritykselle uuden yhteyden, sisempi lukee viestejä.
- `try/catch (WebSocketException)` ulomman silmukan sisällä ja `Task.Delay(1000)` ennen uutta yritystä.

### Silmukat ja muuttujat
- Poikkeus hyppää ulos silmukasta `catch`iin, eikä sieltä palata takaisin. Siksi `try` on silmukan sisällä.
- Sääntö: muisti, joka kuuluu yhdelle yhteydelle, kuuluu silmukan sisään (`sb`, `previousPrice`). Työkalut, jotka eivät kanna tietoa yhteydestä toiseen, luodaan kerran ulkopuolella (`buffer`, `options`).
- Tarkennus 4.11. merkintään: "viestien välillä säilyvä tila" on sisemmän silmukan ulkopuolella, mutta ulomman sisällä.
- Jos `previousPrice` säilyisi katkoksen yli, hintamuutoksen vertailukohta olisi väärä.
- `ReceiveAsync` kirjoittaa bufferiin vain `result.Count` tavua, ja loppuun jää edellisen viestin jäämiä. Siksi luetaan vain `0..Count`.

### WebSocket
- `ClientWebSocket` on kertakäyttöinen kuten JS:n `WebSocket`. Suljettua oliota ei voi yhdistää uudelleen.
- Uudelleenyrityksen viive suojaa sekä omaa konetta että palvelinta. Jos kaikki yrittävät heti, palvelin voi kaatua uudestaan (thundering herd).
- Hiljaa katkennut yhteys ei aiheuta poikkeusta, koska odottaminen ei ole virhe. Ratkaisuna heartbeat-viestit ja aikakatkaisu.

### Poikkeukset
- Nappaa vain poikkeukset, joista tiedät, miten toipua. Verkkovirheestä toivutaan yrittämällä uudelleen, bugi korjataan.
- `InvalidOperationException` = metodia kutsuttiin väärällä hetkellä (vrt. Javan `IllegalStateException`). Se on bugi, ei verkkovirhe.
- Väärän poikkeuksen nappaaminen naamioi bugin verkkovirheeksi.
- Poikkeuksen tyypin selvitys: dokumentaation Exceptions-osio, editori tai kokeilu `ex.GetType().Name`:lla. `catch (Exception)` on vain tutkimustyökalu.

### Virheet, joita tein
- Arvasin, että `try` kuuluu silmukan ulkopuolelle.
- Valitsin dokumentaatiosta ensin `InvalidOperationException`in.
- Luulin, että wifin katkaisu tulostaisi virheen. Todellisuudessa `ReceiveAsync` jäi odottamaan.

### Päivän tärkein opetus
Nappaa vain ne virheet, joista osaat toipua. Muut saavat kaataa ohjelman, jotta bugi tulee näkyviin.

## 2026-12-15: Aikakatkaisu ja heartbeat

### Mitä tehtiin
- `CancellationTokenSource` + `CancelAfter(5 s)` jokaiselle `ReceiveAsync`-kutsulle ja oma `catch (OperationCanceledException)`.
- Tilattiin `heartbeat`-kanava `ticker`in rinnalle.

### Mitä opittiin
- `CancellationTokenSource` on katkaisija, `CancellationToken` johto, jota metodi kuuntelee. `CancellationToken.None` = ei voi koskaan peruuttaa.
- Peruutettu metodi heittää `OperationCanceledException`in. Aikakatkaisusta voi toipua uudella yhteydellä, joten se napataan.
- Katkaisijan paikka ratkaisee, mitä mitataan: sisemmässä silmukassa aikaa edellisestä viestistä, ulommassa yhteyden kestoa.
- Aikakatkaisu tarvitsee heartbeatin: ilman sitä hiljaista markkinaa ei erota kuolleesta yhteydestä. Heartbeatin sisällöllä ei ole väliä, riittää että se saapuu ajoissa.
- Puuttuva JSON-kenttä saa hiljaa oletusarvon (`Price` = 0), ja tyypin tarkistus estää sen päätymisen tulosteeseen.

### Virheet, joita tein
- Kirjoitin JSON-listan väärin kahdesti (`["a"]["b"]` ja `["a"],["b"]`). Oikein on yksi lista: `["a","b"]`.
- Coinbasen `Malformed JSON` -virhe katosi hiljaa tyyppisuodattimeen. Löytyi vasta raakatulosteella.

### Päivän tärkein opetus
Aikakatkaisu muuttaa hiljaisuuden virheeksi, josta voi toipua.

## 2026-12-16: Exponential backoff ja error-viestit

### Mitä tehtiin
- Uudelleenyrityksen odotus kasvaa 1 s → 2 s → 4 s → … → 30 s ja nollautuu, kun ticker saapuu.
- Coinbasen `error`-viestit tulostetaan (`Message` + `Reason`).

### Mitä opittiin
- Muuttuja, jonka pitää säilyä kierrosten välillä, esitellään silmukan ulkopuolella. Sisällä se luodaan joka kierros uudestaan.
- `Math.Min(a, b)` toimii kattona: arvo kasvaa, mutta ei yli rajan.
- `Task.Delay(int)` tulkitsee luvun millisekunneiksi. Yksikkö kannattaa kirjoittaa nimeen (`waiterMs`).
- `=` asettaa, `==` vertaa.
- String interpolation: `$"teksti {muuttuja}"` (vrt. TS:n `` `${x}` ``).
- `JsonSerializer` yhdistää kentät nimen perusteella, ei järjestyksen. Nullable-kenttä (`string?`) saa puuttua JSONista.
- Coinbase lähettää yhden virheen per tilattu kanava.
- "Yhteys toimii" -merkiksi ei kelpaa mikä tahansa viesti. Virheviestikin on kokonainen viesti.

### Virheet, joita tein
- Laitoin tuplauksen vastaanottosilmukkaan, jolloin se ei koskaan ajautunut epäonnistumisen jälkeen.
- Nollaus oli paikassa, jonka jokainen viesti ohitti, joten virheviesti nollasi backoffin.
- Luulin, että rivien järjestys korjaisi nollauksen. Ratkaisevaa oli, minkä `if`in sisällä rivi on.
- Ajattelin, että `message` ja `reason` lisätään subscribeen. Ne kuuluvat recordiin, koska ne tulevat Coinbaselta.

### Päivän tärkein opetus
Koodirivin paikka ratkaisee, **milloin** ja **kenelle** se ajetaan. Kysy aina: mikä tilanne vie suorituksen tälle riville?

## 2026-12-17: 1 minuutin kynttilä muistissa

### Mitä tehtiin
- `Ticker`-recordiin lisättiin `DateTimeOffset Time`.
- Kaupan aika pyöristetään minuuttiin nollaamalla sekunnit.
- Open, High, Low ja Close kerätään minuutilta, ja valmis kynttilä tulostetaan minuutin vaihtuessa.

### Mitä opittiin
- Aika otetaan Coinbasen `time`-kentästä. Oma kello ja verkkoviive voivat viedä kaupan väärään kynttilään, jolloin edellisen kynttilän Close ja seuraavan Open (ja mahdollisesti High tai Low) ovat väärin.
- Vertailuun käytetään kokonaista aikaa, ei pelkkää `.Minute`-lukua, koska muuten 02:04 ja 03:04 menisivät sekaisin.
- Minuutin vaihtuminen huomataan seuraavasta kaupasta, joten ajastinta ei tarvita.
- Aaltosulkeet ovat kuin yksisuuntainen ikkuna: sisemmästä lohkosta näkee ulompaan, mutta ulommasta ei näe sisempään.
- Kääntäjä tarkistaa sulkeiden määrän, ei niiden paikkaa.

### Virheet, joita tein
- `=` vs `==` uudestaan.
- `tradeMinute` oli `previousPrice`-lohkon sisällä, joten ensimmäinen kauppa olisi jäänyt pois.
- Close jäi päivittämättä saman minuutin aikana.
- `sb.Clear()` päätyi ticker-lohkon sisään. Muut viestit liimautuivat yhteen, ja JSON-luku kaatui.
- Tulostin kynttilän päivityksen jälkeen, joten näin juuri aloitetun kynttilän, jonka kaikki hinnat olivat samoja.

### Päivän tärkeimmät opit
- Kuvaile säännöt omin sanoin ennen kuin kirjoitat koodia.
- Tulostus pitää tehdä ennen kuin pyyhkii vanhan, vähän niin kuin ysärillä kasetin päälle nauhoittaessa.

## 2026-12-18: Candle-record ja vajaiden kynttilöiden hylkäys

### Mitä tehtiin
- Viisi erillistä kynttilämuuttujaa korvattiin `Candle`-recordilla ja yhdellä `Candle?`-muuttujalla.
- Vajaat kynttilät hylätään: käynnistyksen ensimmäinen minuutti, yhteyskatkossa kesken jäänyt kynttilä ja katkon jälkeinen ensimmäinen minuutti.

### Mitä opittiin
- Record on muuttumaton (immutable). Kenttää ei voi muuttaa, vaan `with` tekee kopion, jossa muutos on. Tieto pysyy eheänä.
- `with { High = x }`: sulkeiden sisään tulee pelkkä kentän nimi, ei `candle.High`.
- Määrittely on lomakepohja (kenttien nimet), `new` täyttää lomakkeen oikeilla arvoilla.
- "Ei kynttilää" ilmaistaan muuttujalla `Candle? candle = null`, ei recordin kentällä.
- `var` päättelee tyypin alkuarvosta. Pelkästä `null`ista se ei pysty päättelemään, joten tyyppi kirjoitetaan itse. `var kissa = 0` toimii, koska `0` on `int`.
- Yksi sääntö kattaa sekä käynnistyksen että yhteyskatkon: kun yhteys aukeaa, unohda kesken oleva kynttilä ja hylkää seuraava ensimmäinen.
- Kyllä/ei-tiedolle `bool`-lappu, joka esitellään yhteyden alussa, jolloin se nollautuu joka yhteydellä.
- Vajaa kynttilä on pahempi kuin puuttuva, koska kaaviosta ei näe virhettä. Vajaiden tallentaminen merkinnällä odottaa backfillia.

### Virheet, joita tein
- `new Candle(...)` ilman `candle =` -alkua: kynttilä luotiin ja heitettiin pois, eikä kääntäjä valittanut.
- `new Candle(StartMinute, Open, ...)`: kirjoitin kenttien nimet arvojen tilalle.
- `candle.low` pienellä kirjaimella.
- `with { candle.High = ... }`.
- Luulin, että lapun repiminen ennen tulostusta estäisi tulostuksen. Tarkistus pitää tehdä ennen repimistä.

### Päivän tärkein opetus
Kääntäjä tarkistaa kieliopin, ei logiikkaa. Käy koodi läpi aikajanalla konkreettisilla kellonajoilla ja kysy jokaisella rivillä, mitä muuttujissa on nyt.

## 2026-12-19: PostgreSQL Dockerilla ja candles-taulu

### Mitä tehtiin
- `docker-compose.yml` käynnistää PostgreSQL 18:n. Käyttäjä ja salasana ovat `.env`-tiedostossa, joka ei mene gittiin.
- `candles`-taulu luotiin käsin SQL:llä, ja säännöt testattiin lisäämällä rivejä.

### Mitä opittiin
- Juokseva id sopii esimerkiksi tilauksille, koska sama asiakas voi ostaa saman tuotteen kahdesti päivässä.
- Ilman volumea data katoaa containerin mukana.
- Hinnoille `numeric` (tarkka) ja ajalle `timestamptz` (yksiselitteinen hetki).
- `NOT NULL` hylkää vajaan kynttilän, vaikka C#-koodissa olisi bugi.
- `ON CONFLICT DO NOTHING` ohittaa tuplan. `INSERT 0 0` = ei lisätty, `INSERT 0 1` = yksi rivi lisätty.
- Kun ohjelma yrittää tallentaa kynttilän, joka on jo taulussa, se ohittaa tuplan, kirjoittaa siitä lokiin ja jatkaa. Jos ohjelma kaatuisi, kaikki seuraavat kynttilät jäisivät tallentamatta, kunnes joku käynnistää sen uudestaan. Uudelleenyritys on turha, koska kynttilä on jo tallessa.

### Virheet, joita tein
- `image: postgres 18`: välissä pitää olla kaksoispiste.
- Portista ja volumesta puuttui toinen puoli (`Mac:container`, `volume:kansio`).
- Unohdin hintasarakkeista `NOT NULL`.
- Unohdin puolipisteen, jolloin `psql` jäi odottamaan jatkoa (`crypto-#`).

### Päivän tärkein opetus
Composite key `(product_id, start_minute)` yksilöi kynttilän ja estää tuplat. Pelkkä juokseva id ei estä niitä, koska tupla saisi vain uuden numeron.

## 2026-12-20: Kynttilöiden tallennus C#:sta

### Mitä tehtiin
- `Candle`-recordiin lisättiin `ProductId`.
- Ohjelma tallentaa valmiit kynttilät PostgreSQL:ään Npgsql-kirjastolla.
- Testattiin sammuttamalla tietokanta kesken ajon: yksi kynttilä jäi tallentamatta, ja seuraava tallentui itsestään.

### Mitä opittiin
- `.env` ei mene GitHubiin, joten jokainen luo omansa. `dotnet run` ei lue sitä, vaan arvot annetaan ympäristömuuttujina.
- Gitiin päätynyt salasana jää versiohistoriaan, vaikka sen poistaisi. Se pitää vaihtaa.
- Puuttuva salasana tarkistetaan heti alussa. Muuten virhe näkyisi vasta ensimmäisen kynttilän tallennuksessa.
- `NpgsqlDataSource.Create` ei vielä yhdistä, vasta `OpenConnectionAsync` yhdistää.
- Arvot annetaan SQL-lauseelle parametreina (`$1`, `$2`), ei tekstiin liimaamalla (SQL injection).
- `ExecuteNonQueryAsync` palauttaa lisättyjen rivien määrän: 1 = tallennettu, 0 = oli jo taulussa.
- `try/catch` on vain tallennuksen ympärillä. Koodin lopussa se katkaisisi myös Coinbase-yhteyden.

### Virheet, joita tein
- Kirjoitin `ProductId`, vaikka arvo tulee viestistä: `ticker.ProductId`. Vastaus oli samalla rivillä hinnan kohdalla, mutta ajattelin asiaa liian hankalasti.
- Kirjoitusvirheitä nimissä (`Enviroment`, `Npsql`). Lainausmerkkien sisällä olevaa virhettä (`POSTGRESS_PASSWORD`) kääntäjä ei huomaa.
- Välilyönti `=`-merkin jälkeen `.env`-tiedostossa.
- Oletin, että `dotnet run` lukee `.env`-tiedoston.

### Päivän tärkein opetus
Kysy jokaisesta arvosta, mistä se tulee. Katso ensin, mistä saman rivin muut arvot tulevat.

## 2026-12-21: Taulun luonti automaattisesti

### Mitä tehtiin
- `CREATE TABLE candles` siirrettiin tiedostoon `db/01-create-candles.sql`.
- `docker-compose.yml` näyttää `db`-kansion containerille kansiossa `/docker-entrypoint-initdb.d`, joten Postgres luo taulun ensimmäisellä käynnistyksellä.
- Testattiin omalla projektinimellä `-p crypto-test`, jolloin oikea volume pysyi koskemattomana.
- README:n esittely ja käynnistysohje päivitettiin.

### Mitä opittiin
- `initdb.d`-kansion tiedostot ajetaan vain, kun volume on tyhjä. Jos tietokanta on jo olemassa, kansio ohitetaan ilman varoitusta.
- Tiedostot ajetaan aakkosjärjestyksessä. Numeroalku (`01-`, `02-`) määrää järjestyksen, ja etunolla tarvitaan, koska `10` tulee aakkosissa ennen `2`:ta.
- `./db:...` on bind mount (Macin oikea kansio). `tallennukset:...` on named volume, jota Docker hallitsee itse.
- `-p` antaa projektille nimen, josta tulee containerin ja volumen nimen alku. Ilman sitä nimi tulee kansion nimestä.
- `down -v` poistaa volumen. Se on turvallinen vain, kun `-p` osoittaa testiprojektiin.
- Toinen service compose-tiedostossa pelkkää testiä varten on huono idea, koska tiedosto muuttuu ja sen siivoaminen voi rikkoa oikean servicen.
- `-d` (compose) = taustalle. `grep` = näytä vain rivit, joissa on tietty sana. `|` = putki. `psql -c` = aja yksi komento.
- `grep` voi piilottaa olennaisen rivin: `CREATE TABLE` ei näkynyt, koska rivillä ei ollut sanaa `initdb`.

### Virheet, joita tein
- Taulun nimi `candle`, vaikka koodi kirjoittaa tauluun `candles`.
- Kopioin vanhan `CREATE TABLE`:n tarkistamatta sitä loppuun, ja hintasarakkeista puuttui `NOT NULL`. Sama virhe sattui 19.12.

### Päivän tärkein opetus
Vertaa kopioitua koodia rivi riviltä alkuperäiseen. Toimiva tietokanta on paras lähde: `\d candles` näyttää, mitä siellä oikeasti on.

## 2026-12-22: REST API ja kerääjän siirto omaan kansioon

### Mitä tehtiin
- `testConnection` vapautuu heti testin jälkeen.
- Kerääjä siirrettiin `Collector`-kansioon, ja sen rinnalle tehtiin `Api` (ASP.NET Core).
- `/candles` palauttaa kynttilät tuotteen ja aikavälin mukaan.

### Mitä opittiin
- `testConnection` piti yhteyttä turhaan "panttina". Yhteys vapautuu, kun lohkosta `{ }` poistutaan.
- `dataSource` on hylly, joka luodaan kerran. Palautettu yhteys kelpaa seuraavalle.
- Kerääjä ja API ovat eri ohjelmia. Muuten API:n sammuttaminen sammuttaisi myös kerääjän.
- 404 = tuotetta ei ole, 400 = pyyntö on virheellinen, 200 ja `[]` = kysymys oli oikein, mutta dataa ei ole.
- Aikavälin loppuun `<`, jotta peräkkäiset haut eivät palauta samaa kynttilää kahdesti.
- `address already in use` = vanha ohjelma on vielä käynnissä.

### Virheet, joita tein
- Luulin, että `GetDecimal(2)` tarkoittaa kahta desimaalia. Se on sarakkeen paikka, joten kaikki neljä hintaa olivat `open`.
- Käytin SQL:ssä C#:n nimiä (`StartMinute`, oikein `start_minute`).
- Jätin `INSERT`-lauseen osia `SELECT`-kyselyyn.

### Päivän tärkein opetus
Vaikka data näyttää oikealta, vertaa yhtä riviä alkuperäiseen lähteeseen.

## 2026-12-23: React-dashboardin aloitus

### Mitä tehtiin
- Luotiin `dashboard` (Vite, React, TypeScript).
- API:in lisättiin CORS-lupa osoitteelle `http://localhost:5173`.
- Dashboard hakee kynttilät API:sta ja näyttää ne taulukkona.

### Mitä opittiin
- Selain estää sivua lukemasta vastausta, joka tulee eri originista. Lupa annetaan API:ssa, koska muuten kuka tahansa voisi antaa sen itselleen.
- `builder.Build()` laittaa paketin kasaan ja sulkee sen. `AddCors` pitää tehdä ennen sitä.
- Vite on tulkki: se kääntää TypeScriptin ja JSX:n selaimelle. Valmis projekti on jo käännetty, joten Viteä ei enää tarvita.
- Ilman `useEffect`iä haku jäisi ikuiseen silmukkaan: haku muuttaa muistin, ja muistin muutos käynnistää haun.
- `key`-arvon pitää yksilöidä rivi. Tuote ja minuutti yhdessä riittävät, kuten tietokannan primary keyssä.
- Vianetsintä kannattaa aloittaa ketjun puolivälistä: onko tietokannassa dataa? Jos on, tutki API:a. Jos ei, tutki Collectoria ja Coinbasea.

### Virheet, joita tein
- `AddCors` oli `Build()`-rivin väärällä puolella.
- `setCandles(data)` oli nuolifunktion ulkopuolella, jossa `data`a ei ole.
- `key` oli ensin pelkkä `productId`, joka on kaikilla riveillä sama.
- Käytin `key`-arvossa tavallisia lainausmerkkejä gravis-merkkien sijaan, joten `${ }` jäi pelkäksi tekstiksi.

### Päivän tärkein opetus
Kääntäjä ja linter tarkistavat kieliopin, eivät sitä, tekeekö ohjelma oikean asian. Katso myös selaimen Console.
