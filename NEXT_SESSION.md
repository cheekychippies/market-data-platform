# Seuraava sessio: tästä jatketaan

Päivitetty: 2026-12-20

## Missä ollaan
- Ohjelma tallentaa valmiit 1 minuutin kynttilät PostgreSQL:n `candles`-tauluun (Npgsql).
- Jos tallennus epäonnistuu, siitä tulostetaan rivi ja ohjelma jatkaa. Puuttuvia kynttilöitä ei täytetä jälkikäteen (backfill myöhemmin).
- `candles`-taulu on luotu käsin, joten projektin kloonaaja ei saa sitä.

## Käynnistys
- `docker compose up -d`
- `set -a; source .env; set +a; dotnet run`
- `.env`-tiedostossa ovat `POSTGRES_USER` ja `POSTGRES_PASSWORD` ilman välilyöntiä `=`-merkin jälkeen.

## Seuraavan session tehtävä (~1 h)
**Taulun luonti automaattisesti:**
- Kirjoita `CREATE TABLE` SQL-tiedostoon ja aja se, kun tietokanta käynnistyy ensimmäisen kerran.
- Päivitä README:n esittely ja käynnistysohje: pelkkä `dotnet run` ei enää riitä.
- Mieti ensin: ajetaanko SQL-tiedosto, jos volumessa on jo tietokanta? Miten testaat sen menettämättä nykyisiä kynttilöitä?

## Pieni siivous
- `testConnection` pitää yhden yhteyden auki koko ajon ajan. Miten yhteyden voisi testata alussa ja sulkea heti?
