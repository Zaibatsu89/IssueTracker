# Handleiding: objectief schatten van Jira-issues

**Status: concept ter beoordeling door Jeroen. Niet geaccordeerd.** De normtijden en de overhead zijn startwaarden en geen gemeten waarden (zie paragraaf 3).

## 1. Doel en reikwijdte
Deze handleiding beschrijft een schattingsmethode voor Jira-issues die herleidbaar en herhaalbaar is en niet afhangt van de persoon die schat. Twee schatters met dezelfde issue, normtijdtabel en aannames komen op hetzelfde getal uit. Alle hoeveelheden staan in **uren**.

## 2. Werkwijze

1. **Opdelen:** splits het issue in deelproducten met een meetbaar volume (aantal en eenheid, bijvoorbeeld "6 tests" of "18 meldingen").
2. **Normtijd kiezen:** neem per eenheid de normtijd uit paragraaf 3.
3. **Subtotaal:** volume x normtijd, in uren, afgerond op 2 decimalen. Tel de deelproducten op tot de **productietijd**.
4. **Overhead:** 20% over de productietijd (inlezen, vragen, versiebeheer, afstemming, reviewrondes en verwerking van feedback). Dit is een **voorlopige startwaarde**, geen gemeten constante. Bij kleine issues (1-2 uur) kan een vast percentage scheef uitpakken. Stel het bij op basis van de toets in paragraaf 6.
   - Actief verwerken van feedback en afstemming valt onder de overhead en telt als effort.
   - Wachten op een review is passieve wachttijd en telt **niet** als effort.
5. **Basisinspanning:** productietijd + overhead.
6. **Risico-uren (conditioneel):** noem per afhankelijkheid wat er extra bij komt als die verandert, apart van de basis.
7. **Aannames en uitsluitingen:** leg ze vast in het issue. Wat niet is uitgesloten, valt binnen de schatting.

**Kernformule:** `basisinspanning = som(volume x normtijd) x 1,20`. Risico-uren komen daar apart bij, alleen als de afhankelijkheid daadwerkelijk optreedt.

**Uitgangspunt: schatten en bewaken op faseniveau.** Een issue bestaat uit een of meer fases. De deelproducten uit paragraaf 3 zijn bouwstenen *binnen* een fase. De schatting, Log Work en de controledrempels (67%, 100% en 150%) gelden per **fase**, niet per losse deeltaak. Na afronding van een fase worden de nog niet gestarte fases opnieuw ingeschat (paragraaf 4).

**Koppeling met Jira:**
- `Originele schatting` van een fase = de **basisinspanning** van die fase. Risico-uren staan er niet in.
- De originele schatting van een actieve of afgeronde fase blijft **onveranderlijk** (zie paragraaf 4). Een herziene prognose staat apart, bijvoorbeeld in een commentaar, en wordt pas opgevoerd na akkoord, wanneer een risico daadwerkelijk optreedt.
- De basisinspanning van de fase is ook de `schatting` voor de toets in paragraaf 6 en de controledrempels (67%, 100% en 150%) in paragraaf 5.

## 3. Normtijdtabel (startwaarden)
Elke waarde is een **startwaarde**: een taakinschatting op basis van componentcomplexiteit uit een eerdere schatting. Er is nog geen kalibratiedata. Waarden worden bijgesteld zodra de eerste issues zijn afgemeld en getoetst (paragraaf 6).

### Documentatie en tests
| Eenheid | Normtijd | Toelichting |
| :--- | :--- | :--- |
| Handleidinghoofdstuk (commando met syntax en parameters) | 60 min | Bij een eenvoudig commando 30 min |
| Gebruikersflow (stappen en prompts) | 30 min | Verwijst naar voorbeelduitvoer |
| Voorbeelduitvoer als codeblock | 5 min | Vereist een draaiende build |
| Foutmelding in bijlage (tekst, oorzaak, oplossing) | 5 min | Meldingsteksten bevroren |
| Domeinregel in referentiebijlage | 10 min | |
| Opslag, vergrendeling of troubleshooting-regel | 10 min | Vereist een testomgeving |
| Geautomatiseerde test, happy flow | 20 min | Inclusief schrijven en draaien |
| Geautomatiseerde test, edge-case of fout | 30 min | Inclusief schrijven en draaien |
| Herbruikbare testhelper | 60 min | Als er al een patroon bestaat |

### Implementatie en code
| Eenheid | Normtijd |
| :--- | :--- |
| Nieuw CLI-commando of endpoint | te kalibreren bij het eerste afgemelde issue |
| Validatie- of domeinregel in code | te kalibreren bij het eerste afgemelde issue |
| Buganalyse plus fix | te kalibreren bij het eerste afgemelde issue |
| Refactoring | te kalibreren bij het eerste afgemelde issue |

Zolang een normtijd ontbreekt, kan een issue met die eenheid niet objectief worden geschat. Vul de tabel eerst aan en leg de herkomst vast.

## 4. Vastleggen in Jira
1. Zet de basisinspanning van de fase in `Originele schatting`.
2. Leg aannames en uitsluitingen vast in het issue.
3. Log bestede tijd **uitsluitend** via Jira Log Work, per sessie, op de actieve fase.
4. De `Originele schatting` van een **actieve of afgeronde fase** wijzig je nooit. Daarop gelden de controledrempels uit paragraaf 5.
5. Na afronding van een fase worden alle **nog niet gestarte fases** opnieuw ingeschat op basis van nieuw inzicht en gewijzigde volumes. Die herziene inschatting komt in de `Originele schatting` van die fase **voordat** de fase opent. De eerdere totaalprognose blijft als referentie bewaard in een commentaar.
6. Een herziene prognose staat apart (commentaar) en wordt pas opgevoerd na akkoord. Dat geldt voor een restinschatting (gespendeerd + geschatte resttijd, bijvoorbeeld bij 67%) en voor een prognose na een daadwerkelijk opgetreden risico.
7. **Ontbrekende of nul-schatting:** een **nog niet gestarte** fase of een issue zonder schatting of met waarde `0` krijgt een vervangende `Originele schatting` van **5 minuten (5/60 uur)**. Dit is een terugvalregel, geen schatting: een issue met componenten zonder normtijd kan niet objectief volgens paragraaf 3 worden geschat, en komt een issue toch met `0` of zonder waarde binnen, dan geldt automatisch deze regel. Is een fase al actief of afgerond, dan blijft de `Originele schatting` ongewijzigd (regel 4): leg de ontbrekende schatting dan vast als commentaar en laat de controledrempels uit paragraaf 5 buiten werking tot Jeroen akkoord geeft op een formele prognose.

## 5. Controleregels
Dit zijn voorstellen uit het besluitpakket dat Jeroen nog moet beoordelen.
- Controleer **vóór elke implementatiesessie** het cumulatieve geloggde budget van de **actieve fase** tegen de originele schatting van die fase.
- **Ontbrekende of nul-schatting (alleen een nog niet gestarte fase of een issue):** de terugvalwaarde is 5 minuten (5/60 uur). Voor een actieve of afgeronde fase geldt dit niet: daar blijft de `Originele schatting` ongewijzigd en zijn de controledrempels buiten werking tot Jeroen akkoord geeft op een formele prognose (paragraaf 4, punt 7). Bij een nog niet gestarte fase is na 5 minuten dus **100%** bereikt en volgen direct de stappen van de 100%-drempel hieronder, met de 150%-deadline op 7,5 minuten. Zo verbruiken ongeschatte issues niet ongemerkt uren; maak zo snel mogelijk een formele schatting.
- Passief wachten is geen effort.
- **Drempels per fase** (alle drempels zijn uren van de ureninschatting van de actieve fase, geen kalenderdata):
  - **67% (2/3):**
    1. **Resttijd bepalen:** schat de nog benodigde tijd om de fase af te ronden.
    2. **Haalbaarheid toetsen** tegen de fase-inschatting (100%).
    3. **Meldplicht:** is afronding binnen de fase-inschatting onhaalbaar, meld dit direct aan Jeroen, voordat 100% wordt bereikt. Is het haalbaar, dan gaat het werk binnen de fase door.
    
    De restinschatting leggen we vast als herziene prognose (gespendeerd + geschatte resttijd), apart naast de onveranderlijke `Originele schatting` (paragraaf 4).
  - **100%:**
    1. **Resttijd bepalen.**
    2. **Haalbaarheid toetsen** tegen de 150%-deadline.
    3. **Meldplicht:** is afronding binnen de 150%-deadline onhaalbaar, meld dit dan aan Jeroen. Is het haalbaar, dan gaat het werk door en geldt uitsluitend de meldplicht bij onhaalbaarheid.
  - **150% (deadline van de fase):**
    1. **Oorzaakanalyse:** stel vast waarom de fase zo lang heeft geduurd.
    2. **Alternatievenonderzoek:** stel vast of snellere methoden mogelijk zijn.
    3. **Verificatie vóór escalatie:** test alle geformuleerde oorzaken en snellere alternatieven feitelijk voordat je Jeroen spreekt.
  - 150% is een uurplafond (50% uitloopruimte boven de 100%-grens), tenzij Jeroen expliciet een kalenderdoorlooptijd hanteert.

## 6. Achteraf toetsen met de EfficiencyTool
Na afmelden vergelijkt de EfficiencyTool schatting en werkelijke effort:
- **Factor 1:** `(schatting x 5/3) / effort`
- **Factor 2:** `(schatting x 5/3) / (effort + extra uren)`, waarbij extra uren uren boven 6 per dag zijn, bovenop de effort.
- Beide factoren worden afgerond op 5 decimalen. Een factor van `0,33333` of hoger heet "Programmeur"; lager heet "Lopende band werk".
- `schatting` is de `Originele schatting` uit Jira (basisinspanning).
- De effort bij afmelden is gelijk aan de roosteruren: ma, di, do en vr 09:00-12:30 en 13:00-15:30 (max. 6 uur per dag, 24 uur per week). Feestdagen worden niet uitgesloten. Roosteruren omvatten ook passieve wachttijd (bijvoorbeeld op een review), die volgens paragraaf 2 en 5 geen effort is: de gemeten factor wijkt daardoor af van de effort-definitie van deze methode en dit verschil wordt geaccepteerd. Zie de sectie over de EfficiencyTool in de `README.md` in de repo-root.

Na afloop van een fase zijn er twee aparte feedbacklussen:
- **Direct, voor dit issue:** nieuw inzicht in resterend werkvolume of complexiteit stuurt de herinschatting van de nog niet gestarte fases (paragraaf 4).
- **Methode-breed, na meerdere issues:** structurele afwijkingen van de factor ten opzichte van `0,33333` worden gebruikt om de startwaarden in de normtijdtabel (paragraaf 3) en de overhead bij te stellen. Een enkele afwijking is geen bewijs.

**Terugvalschatting:** de 5 minuten (5/60 uur) voorkomt een schatting van `0` in de factorberekening. Elke noemenswaardige tijdsbesteding zonder formele schatting verschijnt daardoor direct als sterke afwijking op de efficiëntiefactor.

## 7. Uitgewerkt voorbeeld (alleen ter illustratie)
Voorbeeld: handleiding en uitbreiding van geautomatiseerde tests voor de EfficiencyTool.

**Fase 1: Handleiding**

| Deelproduct | Volume | Normtijd | Uren |
| :--- | ---: | :--- | ---: |
| Hoofdstuk `start` | 1 | 60 min | 1,00 |
| Hoofdstuk `afmelden` | 1 | 60 min | 1,00 |
| Hoofdstuk `lijst` | 1 | 30 min | 0,50 |
| Hoofdstuk optie `--bestand` | 1 | 30 min | 0,50 |
| Gebruikersflows | 6 | 30 min | 3,00 |
| Voorbeelduitvoer | 11 | 5 min | 0,92 |
| Bijlage foutmeldingen | 18 | 5 min | 1,50 |
| Bijlage domeinregels | 24 | 10 min | 4,00 |
| Bijlage opslag, vergrendeling, troubleshooting | 8 | 10 min | 1,33 |
| **Productietijd fase 1** | | | **13,75** |
| Overhead 20% | | | 2,75 |
| **Basisinspanning fase 1 = Originele schatting fase 1** | | | **16,50** |

**Fase 2: Geautomatiseerde tests**

| Deelproduct | Volume | Normtijd | Uren |
| :--- | ---: | :--- | ---: |
| Tests, happy flow | 6 | 20 min | 2,00 |
| Tests, edge-cases en fouten | 9 | 30 min | 4,50 |
| Testhelper | 1 | 60 min | 1,00 |
| **Productietijd fase 2** | | | **7,50** |
| Overhead 20% | | | 1,50 |
| **Basisinspanning fase 2 = Originele schatting fase 2** | | | **9,00** |

**Totaal:** 16,50 + 9,00 = **25,50 uur**. Fase 2 wordt opnieuw ingeschat zodra fase 1 is afgerond; de 9,00 uur is dus een voorlopige waarde en de 25,50 uur een totaalprognose.

**Risico-uren (staan buiten de Originele schatting):** +0,67 uur als het feestdagenbeleid verandert (1 regel documentatie van 10 min en 1 test van 30 min); +0,08 uur (5 min, conform de normtijd in paragraaf 3) per uitvoertekst of foutmelding die na aanvang wijzigt.

**Aannames:** specificaties en CLI-teksten zijn bevroren bij aanvang; reviewers reageren binnen 2 werkdagen; de bestaande testomgeving werkt en de bestaande testmethoden blijven ongewijzigd; er is toegang tot een Windows-omgeving.

**Uitsluitingen:** herschrijven na scopewijzigingen, regressietesten na bugfixes, vertalingen, integratietest tegen echte Jira, oplossen van gevonden afwijkingen in de tool zelf.

**Voorbeeld van een open vraag bij aanvang:** de gebruiksaanwijzing in de tool noemt `--bestand` alleen bij `lijst`, terwijl de optie bij alle commando's werkt. Blijft de tool zoals hij is, dan kost dit geen extra uren. Een tekstwijziging na aanvang valt onder de risicopost per gewijzigde uitvoertekst.

## 8. Checklist voor de schatter
- [ ] Het issue is opgedeeld in fases en deelproducten met meetbaar volume.
- [ ] Elke eenheid heeft een normtijd uit paragraaf 3 (geen lege normtijd).
- [ ] Een ontbrekende of nul-schatting van een nog niet gestarte fase of een issue is vervangen door de terugvalwaarde van 5 minuten (5/60 uur); bij een actieve of afgeronde fase is de `Originele schatting` ongewijzigd en staat de ontbrekende schatting als commentaar.
- [ ] Subtotalen zijn herberekend en opgeteld.
- [ ] De overhead van 20% is toegepast over de productietijd.
- [ ] Risico-uren staan apart en niet in de Originele schatting.
- [ ] Aannames en uitsluitingen staan in het issue.
- [ ] De basisinspanning van de fase staat in `Originele schatting` van die fase.
- [ ] Bestede tijd wordt per sessie via Log Work vastgelegd.
- [ ] Het cumulatieve budget van de actieve fase is gecontroleerd vóór elke implementatiesessie.
- [ ] Bij 67%: resttijd en haalbaarheid tegen 100% zijn bepaald; bij onhaalbaarheid is direct aan Jeroen gemeld.
- [ ] Bij 100%: resttijd en haalbaarheid tegen 150% zijn bepaald; bij onhaalbaarheid is aan Jeroen gemeld.
- [ ] Bij 150%: oorzaken en snellere alternatieven zijn feitelijk getest vóór het gesprek met Jeroen.
- [ ] Na afronding van een fase zijn de nog niet gestarte fases opnieuw ingeschat en is de efficiëntiefactor vastgelegd.

**Sjabloon**

| Fase / deelproduct | Volume | Normtijd / eenheid | Subtotaal (uren) | Afhankelijkheid |
| :--- | ---: | :--- | ---: | :--- |
| | | | | |
| **Productietijd** | | | | |
| Overhead 20% | | | | |
| **Basisinspanning van de fase** | | | | |

## 9. Open punten voor Jeroen
De werkwijze (faseniveau, 5-minutenregel, drempels 67%, 100% en 150%) is in deze handleiding vastgelegd. Open:

1. **Accordering** van deze handleiding door Jeroen.
2. **Kalibratie** van normtijden en overhead, bij het eerste afgemelde issue en daarna na meerdere issues.

Zolang het akkoord ontbreekt, is de status van de handleiding concept.
