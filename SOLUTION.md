# Solution

## 1. Delivery dates
### Designvalg
* Bestemte mig for private metode da det er små ændringer til begrænset projekt.
* Valgte at give tidsstempel med i paramter, af hensyn til unit testing.

### Antagelser
* Antager at de 2 arbejdsdage for levering, skal regnes med i den nye dato.
* Antager at der ikke bliver sendt i weekender

### Trade-offs
* privat metode i samme fil giver bloat på sigt, men overskuelighed ved begrænset antal transformeringer.
* de 2 arbejdsdage er hardcoded, hvilket er fint for hurtig løsning, men bør være konfigurerbart på sigt.

### AI tilgang
* Benyttet mig af en sparringspartner til at diskutere løsningen, og kun givet den begrænset adgang til projektstrukturen.

---

## 2. Freight
### Designvalg
* Fulgt tidligere struktur med at tilføje privat metode til transformer fil.

### Antagelser
* Antager at prisen er korrekt hvis der står noget
* Antager at ``request-simple-quote`` er det eneste tilfælde hvor det her er et nødvendigt tjek.

### Trade-offs
* Igen en hardcoded værdi som bør være en konfiguration i prod.

### AI tilgang
* Benyttet mig af en sparringspartner til at diskutere løsningen, og kun givet den begrænset adgang til projektstrukturen.

---

## 3. Sweden
### Designvalg
* Guardclause som i de øvrige metoder
* stadig en privat metode i samme transform klasse.

### Antagelser
* At der ikke er andet end ``BP`` som prefix.
* At resten af nummeret er validt i deres system.

### Trade-offs
* I stedet for at sammenligne med specifikke værdier til area og iteration, kunne man sammenligne med valide værdier i en seperat fil eller config, undgå voksende liste med hardcoded værdier i koden.

### AI tilgang
* Benyttet mig af en sparringspartner til at diskutere løsningen, og kun givet den begrænset adgang til projektstrukturen.

---

## 4. Sales rep
### Designvalg
* Lavet en salesrepservice der henter og cacher en person fra randomuser.me/api
* ny salesrep kobles på headeren for den ordre der bliver transformeret, og hvis der er et match på cach id og kundeid så benyttes cached data.
* sparer kald til ekstern service ved at tjekke cache, vigtigt med flaky service.

### Antagelser
* at der kun kan være 1 salesrep pr. kunde
* at account_id er permanent for den specifikke kunde

### Trade-offs
* gemt data i cache i stedet for database, mindre permanent og meget en lappeløsning

### AI tilgang
* Benyttet mig af en sparringspartner til at diskutere løsningen, og kun givet den begrænset adgang til projektstrukturen.
* Har brugt AI til at holde overblik over filer der skulle påvirkes.

---

## 5. Automation
Her ville jeg lave et tjek på summen af ordrens værdi, og hvis den er under 10.000 dkk vil jeg markere ordren til en iteration den ville få efter "first".
Jeg har undladet at kode noget, da det her er en sag jeg føler mangler uddybning af kunden Lars. Jeg vil blive nødt til at forstå workflow efter transformeringen og muligvis tage en snak med Lars om det workflow han forventer der skal til.

