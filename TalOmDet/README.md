# Tal Om Det
En lokal testversion i C# og ASP.NET Core Razor Pages. Kræver .NET 10 SDK.

Pak projektet ud, åbn mappen i en terminal og kør:

    dotnet run --urls http://localhost:5080

Åbn http://localhost:5080. Du kan forhåndsvise telefonlayoutet med mobilvisningen i browserens udviklerværktøjer. Skriv ikke localhost-adressen på telefonen, da den peger på telefonen selv. Når du har sat hosting op, åbner deltagerne den hostede adresse på deres telefon.

Brug kaldenavne. Spillets tilstand opbevares midlertidigt i serverens hukommelse, og siden indsamler ingen testsvar. Start forfra på slutskærmen til næste gruppe.

QR-trinnet er simuleret. Appen bruger tekstbaseret vejledning og en enkel, mobilvenlig fortolkning af designet. Figma-filens værkbilleder, museumskort og børneindstilling er ikke inkluderet. Spørgsmålsbanken er et lille redigerbart udvalg i Pages/Index.cshtml.cs.

## Find rundt i koden

1. **Pages/Index.cshtml.cs** indeholder værker, temaer og spørgsmål øverst under `Works`. Længere nede viser `OnPost`, hvor hver knap fører hen. Eksempelvis går `("scan", "simulate")` fra QR-skærmen til værksiden.
2. **Pages/Index.cshtml** indeholder skærmene og knapperne. En knap med `name="move" value="next"` sender handlingen `next` til `OnPost`. Den korte JavaScript-kode viser det valgte antal navnefelter.
3. **wwwroot/site.css** styrer farver, afstande og layout. Nederst ligger reglerne for smalle skærme.
4. **Program.cs** starter Razor Pages og gør det muligt at huske gruppens spil mellem klik.
