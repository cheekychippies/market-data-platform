# Seuraava sessio: tästä jatketaan

Päivitetty: 2026-12-23

## Missä ollaan
- `Collector` kerää valmiit 1 minuutin kynttilät PostgreSQL:n `candles`-tauluun. Puuttuvia kynttilöitä ei täytetä jälkikäteen (backfill myöhemmin).
- `Api` palauttaa kynttilät osoitteesta `/candles` (`productId`, `startTime`, `endTime`). Loppuaika ei kuulu mukaan.
- Sallitut tuotteet ovat listassa `Api/Program.cs`:ssä. Nyt vain `BTC-USD`, muut saavat vastauksen 404.
- `candles`-taulu luodaan automaattisesti tiedostosta `db/01-create-candles.sql`, kun volume on tyhjä. Vanhaan volumeen tiedostoa ei ajeta.
- `dashboard` (Vite, React, TypeScript) hakee kynttilät API:sta ja näyttää ne taulukkona. Aikaväli on kirjoitettu kiinteästi tiedostoon `dashboard/src/App.tsx`, joten uudet kynttilät eivät näy.
- API:n CORS-lupa on vain osoitteella `http://localhost:5173`.

## Käynnistys
- `docker compose up -d`
- Kerääjä: `set -a; source .env; set +a; dotnet run --project Collector`
- API toisessa terminaalissa: `set -a; source .env; set +a; dotnet run --project Api`
- Dashboard kolmannessa terminaalissa: `npm --prefix dashboard run dev`. Uudella koneella ensin `npm --prefix dashboard install`.
- Jos dashboard aukeaa muuhun porttiin kuin 5173, vanha on vielä käynnissä ja haku kaatuu CORS-virheeseen.
- `.env`-tiedostossa ovat `POSTGRES_USER` ja `POSTGRES_PASSWORD` ilman välilyöntiä `=`-merkin jälkeen.
- `address already in use`: vanha API on vielä käynnissä. Pysäytä se `Ctrl+C`:llä.
- Testitietokanta omalla volumella: `docker compose -p crypto-test up -d`. Poisto `docker compose -p crypto-test down -v`. Tarkista `-p` aina ennen `-v`:tä.

## Seuraavan session tehtävä (~1 h)
**Taulukko luettavaksi ja tuoreeksi:**
- Muotoile aika Suomen aikaan ja hinnat kahteen desimaaliin. Muuta vain näyttöä, älä dataa.
- Korvaa kiinteä aikaväli viimeisellä tunnilla.
- Mieti ensin: missä ohjelmassa aika kannattaa muuttaa Suomen aikaan, API:ssa vai dashboardissa? Miksi?

**Sen jälkeen:** kynttiläkaavio.

**Myöhemmin:** yhteenveto pitkille aikaväleille. Miten minuuttikynttilöistä tehdään tuntikynttilä?
