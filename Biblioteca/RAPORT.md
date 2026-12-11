
# RAPORT – Proiect individual

**Student:** Fălcușan Anamaria
**Aplicație:** Biblioteca
**Întrebarea aleasă:** Nr. 5

## 1. Întrebarea de cercetare

La ce volum devine gRPC mai rapid decât REST + JSON?

## 2. Configurațiile și metodologia

- C1 – REST + JSON
- C2 – gRPC Unary
- C3 – gRPC Server Streaming

Am utilizat fișierul carti_10000.csv pus la dispoziție
de cadrul didactic, care conține 10.000 de cărți.

Volumele testate sunt 10, 100, 1000 și 10000 de cărți.

Toate configurațiile utilizează aceleași date.
Pentru fiecare configurație se efectuează o rulare
de încălzire și cinci măsurători.

Se calculează mediana timpilor de răspuns în milisecunde
și dimensiunea payload-ului serializat în octeți,
fără overhead-ul protocoalelor de transport.

## 3. Rezultatele experimentului

| Volum | Configurație | Mediana ms | Octeți payload |
|---:|---|---:|---:|
| 10 | C1 REST JSON | 5.237 | 1498 |
| 10 | C2 gRPC Unary | 6.692 | 1312 |
| 10 | C3 gRPC Streaming | 3.549 | 1287 |
| 100 | C1 REST JSON | 5.497 | 15067 |
| 100 | C2 gRPC Unary | 4.477 | 13311 |
| 100 | C3 gRPC Streaming | 5.913 | 13056 |
| 1000 | C1 REST JSON | 18.559 | 151589 |
| 1000 | C2 gRPC Unary | 19.506 | 134198 |
| 1000 | C3 gRPC Streaming | 27.023 | 131578 |
| 10000 | C1 REST JSON | 143.966 | 1533369 |
| 10000 | C2 gRPC Unary | 116.940 | 1360283 |
| 10000 | C3 gRPC Streaming | 187.459 | 1333358 |

## 4. Interpretarea rezultatelor

Pentru 10 cărți, gRPC Streaming este configurația
cea mai rapidă, cu un timp median de 3.549 ms.

Pentru 100 de cărți, gRPC Unary este configurația
cea mai rapidă, cu un timp median de 4.477 ms.

Pentru 1000 de cărți, REST + JSON obține cel mai
bun rezultat, cu un timp median de 18.559 ms.

Pentru 10000 de cărți, gRPC Unary este configurația
cea mai rapidă, cu un timp median de 116.940 ms,
comparativ cu 143.966 ms pentru REST + JSON.

La volumul maxim testat, gRPC Unary reduce timpul
de răspuns cu aproximativ 18.77% și dimensiunea
payload-ului cu aproximativ 11.29% față de REST.

gRPC Streaming produce cel mai mic payload pentru
toate volumele, dar nu este întotdeauna cel mai rapid.

## 5. Concluzie

Configurația aleasă: C2 – gRPC Unary.

gRPC Unary depășește REST pentru prima dată la
100 de cărți dintre volumele testate, dar avantajul
nu se menține la 1000 de cărți.

La 10000 de cărți, gRPC Unary oferă cel mai bun
timp de răspuns și un payload mai mic decât REST.

Prin urmare, pentru transferul integral al unui
volum mare de cărți, aleg configurația gRPC Unary.

Rezultatele depind de mediul de execuție și nu
demonstrează existența unui prag universal de volum.

## 6. Implementarea în aplicație

În proiectul Biblioteca.Client a fost adăugată
opțiunea 4 – Benchmark.

Utilizatorul poate selecta un volum individual
sau poate testa toate volumele introducând 0.

Aplicația afișează automat timpul median și
dimensiunea payload-ului pentru fiecare configurație.

Componentele implementate sunt:

- Endpoint REST: /api/v2/benchmark/books
- Serviciul gRPC: CatalogBenchmark
- Metoda Unary: GetBooks
- Metoda Server Streaming: StreamBooks

Fișiere adăugate:

- CatalogBenchmarkService.cs
- CatalogExperiment.cs

Fișiere modificate:

- Biblioteca/Program.cs
- Biblioteca/Protos/recommender.proto
- Biblioteca.Client/Program.cs
- Biblioteca.Client/Protos/recommender.proto

## 7. Utilizarea instrumentelor AI

Instrument utilizat: ChatGPT.

Acesta a fost utilizat ca instrument de asistență pentru
adaptarea codului, rezolvarea problemelor tehnice
și structurarea raportului.

Rezultatele experimentale au fost obținute prin
rularea aplicației în mediul local, utilizând
setul de date furnizat.
