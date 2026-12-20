# Ohjelmistotuotanto - Ryhmä 3 miniprojekti
[Projektin backlog](https://docs.google.com/spreadsheets/d/1WhkS42En0qwV-iNKMXV1Y5yeEsKkszIruz_aUnhb2qA/edit?usp=sharing)
[![codecov](https://codecov.io/gh/topiasisojarvi/ohtu-ryhma3/graph/badge.svg?token=ZL7ZMARKKM)](https://codecov.io/gh/topiasisojarvi/ohtu-ryhma3)
[![CI](https://github.com/topiasisojarvi/ohtu-ryhma3/actions/workflows/main.yml/badge.svg?branch=main)](https://github.com/topiasisojarvi/ohtu-ryhma3/actions/workflows/main.yml)
[Loppuraportti] (https://docs.google.com/document/d/1VztVnEjfuGGYM6aDw20YuZ7uMYuTTeW5tgD_lepxLzw/edit?usp=sharing)

## Definition of done:

- ominaisuus on pilkottu taskeiksi sprintin backlogille ja sille on kirjattu hyväksymiskriteerit
- ominaisuus on ohjelmoitu
- ominaisuudelle on kirjoitettu yksikkötestit
- ominaisuus täyttää sille asetetut hyväksymiskriteerit
- kaikki yksikkötestit menevät läpi GitHub Actionssissa
- Asennus- ja käyttöohjeet on päivitetty
- ominaisuus on integroitu osaksi muuta ohjelmistoa
- ominaisuuden taskit on merkitty valmiiksi sprintin backlogille

## Sovelluksen asennus ja käyttöohjeet

Ohjelmisto voidaan kopioida paikalliselle tietokoneelle tästä repositoriosta.
Toimiakseen tietokoneella tulee olla asennettuna .NET 11.0

Sovellus ajetaan komentoriviltä sovelluksen juurihakemistossa komennolla "dotnet run"
Käynnistyttyään sovellus antaa ohjeet mahdollisista toimenpiteistä:

- L = lue lähteet
- Enter = lisää lähde
- M = muokkaa lähdettä
- P = poista lähde
- B = muunna BibTeX-muotoon

## C#-koodin laaduntarkastus

Projektissa käytetään automaattista C#-koodin laaduntarkastusta GitHub Actionsissa.

Laaduntarkastus sisältää:
- Koodin muotoilun tarkastuksen (dotnet format)
- Staattisen koodianalyysin käytössä olevilla säännöillä
- Käännösvaroitusten tarkastuksen (dotnet build -warnaserror)

Laaduntarkastuksen raportit ovat ladattavissa GitHub Actionsin Artifacts-osiosta nimellä lint-report.