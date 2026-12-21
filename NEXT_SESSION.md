# Seuraava sessio: tästä jatketaan

Päivitetty: 2026-12-21

## Missä ollaan
- Ohjelma tallentaa valmiit 1 minuutin kynttilät PostgreSQL:n `candles`-tauluun (Npgsql).
- Jos tallennus epäonnistuu, siitä tulostetaan rivi ja ohjelma jatkaa. Puuttuvia kynttilöitä ei täytetä jälkikäteen (backfill myöhemmin).
- `candles`-taulu luodaan automaattisesti tiedostosta `db/01-create-candles.sql`, kun volume on tyhjä. Vanhaan volumeen tiedostoa ei ajeta.

## Käynnistys
- `docker compose up -d`
- `set -a; source .env; set +a; dotnet run`
- `.env`-tiedostossa ovat `POSTGRES_USER` ja `POSTGRES_PASSWORD` ilman välilyöntiä `=`-merkin jälkeen.
- Testitietokanta omalla volumella: `docker compose -p crypto-test up -d`. Poisto `docker compose -p crypto-test down -v`. Tarkista `-p` aina ennen `-v`:tä.

## Seuraavan session tehtävä (~1 h)
**`testConnection`-siivous:**
- `testConnection` pitää yhden tietokantayhteyden auki koko ajon ajan. Miten yhteyden voisi testata alussa ja sulkea heti?
- Selvitä, mitä `await using` tekee ja milloin se sulkee asian.
- Mieti ensin: mihin kohtaan ohjelmaa `testConnection` nyt suljetaan? Milloin se tapahtuu?

**Jos aikaa jää:** REST API:n suunnittelu. Mitä kysymyksiä dashboard haluaa esittää kynttilöille?
