# Seuraava sessio: tästä jatketaan

Päivitetty: 2026-12-22

## Missä ollaan
- `Collector` kerää valmiit 1 minuutin kynttilät PostgreSQL:n `candles`-tauluun. Puuttuvia kynttilöitä ei täytetä jälkikäteen (backfill myöhemmin).
- `Api` palauttaa kynttilät osoitteesta `/candles` (`productId`, `startTime`, `endTime`). Loppuaika ei kuulu mukaan.
- Sallitut tuotteet ovat listassa `Api/Program.cs`:ssä. Nyt vain `BTC-USD`, muut saavat vastauksen 404.
- `candles`-taulu luodaan automaattisesti tiedostosta `db/01-create-candles.sql`, kun volume on tyhjä. Vanhaan volumeen tiedostoa ei ajeta.

## Käynnistys
- `docker compose up -d`
- Kerääjä: `set -a; source .env; set +a; dotnet run --project Collector`
- API toisessa terminaalissa: `set -a; source .env; set +a; dotnet run --project Api`
- `.env`-tiedostossa ovat `POSTGRES_USER` ja `POSTGRES_PASSWORD` ilman välilyöntiä `=`-merkin jälkeen.
- `address already in use`: vanha API on vielä käynnissä. Pysäytä se `Ctrl+C`:llä.
- Testitietokanta omalla volumella: `docker compose -p crypto-test up -d`. Poisto `docker compose -p crypto-test down -v`. Tarkista `-p` aina ennen `-v`:tä.

## Seuraavan session tehtävä (~1 h)
**React-dashboardin aloitus:**
- Luo React/TypeScript-projekti omaan kansioonsa.
- Hae kynttilät API:sta ja näytä ne tavallisena taulukkona. Kaavio tulee vasta sen jälkeen.
- Mieti ensin: dashboard ja API ovat eri osoitteissa (eri portit). Saako selaimessa toimiva sivu hakea dataa mistä tahansa osoitteesta?

**Jos aikaa jää:** yhteenveto pitkille aikaväleille. Miten minuuttikynttilöistä tehdään tuntikynttilä?
