
# RAPORT – Proiect individual

**Student:** Fălcușan Anamaria  
**Aplicație:** Biblioteca  
**Întrebarea aleasă:** Nr. 5

## 1. Întrebarea de cercetare

La ce volum devine gRPC mai rapid decât REST + JSON?

Scopul experimentului este identificarea volumului de date
de la care utilizarea gRPC oferă performanțe mai bune
decât REST + JSON, analizând timpul de răspuns și
dimensiunea datelor serializate.

## 2. Configurațiile comparate

- C1 – REST + JSON
- C2 – gRPC Unary
- C3 – gRPC Server Streaming

Pentru realizarea experimentului am utilizat fișierul
carti_10000.csv, care conține 10.000 de cărți generate
sintetic, deoarece setul de date original nu a fost
disponibil.

Volumele analizate sunt:
- 10 cărți
- 100 de cărți
- 1.000 de cărți
- 10.000 de cărți

Toate cele trei configurații utilizează același set de date.

Pentru fiecare configurație se efectuează o rulare de
încălzire și cinci măsurători, calculându-se mediana
timpilor de execuție.

Metricile analizate sunt:
- Timpul de răspuns, exprimat în milisecunde.
- Dimensiunea payload-ului serializat, exprimată în octeți,
  fără overhead-ul protocoalelor de transport.

## 3. Rezultatele experimentului

| Volum | Configurație | Mediana (ms) | Octeți payload |
|---:|---|---:|---:|
| 10 | C1 – REST + JSON | - | - |
| 10 | C2 – gRPC Unary | - | - |
| 10 | C3 – gRPC Streaming | - | - |
| 100 | C1 – REST + JSON | - | - |
| 100 | C2 – gRPC Unary | - | - |
| 100 | C3 – gRPC Streaming | - | - |
| 1000 | C1 – REST + JSON | - | - |
| 1000 | C2 – gRPC Unary | - | - |
| 1000 | C3 – gRPC Streaming | - | - |
| 10000 | C1 – REST + JSON | - | - |
| 10000 | C2 – gRPC Unary | - | - |
| 10000 | C3 – gRPC Streaming | - | - |

## 4. Interpretarea rezultatelor

Pentru volume mici:
[DE COMPLETAT]

Pentru volume medii:
[DE COMPLETAT]

Pentru volume mari:
[DE COMPLETAT]

Volumul de la care gRPC devine mai rapid decât REST:
[DE COMPLETAT]

## 5. Concluzie

Configurația aleasă: [DE COMPLETAT]

Motivul alegerii: [DE COMPLETAT]

## 6. Implementarea în aplicație

În cadrul proiectului Biblioteca.Client a fost adăugată
opțiunea 4 – Benchmark.

Această funcționalitate permite utilizatorului să selecteze
un volum de cărți sau să testeze toate volumele disponibile.

Aplicația execută automat cele trei configurații și
afișează rezultatele într-un tabel comparativ.

Componentele implementate sunt:

- Endpoint REST: /api/v2/benchmark/books
- Serviciul gRPC: CatalogBenchmark
- Metoda gRPC Unary: GetBooks
- Metoda gRPC Server Streaming: StreamBooks

Fișierele adăugate:
- CatalogBenchmarkService.cs
- CatalogExperiment.cs

Fișierele modificate:
- Biblioteca/Program.cs
- Biblioteca/Protos/recommender.proto
- Biblioteca.Client/Program.cs
- Biblioteca.Client/Protos/recommender.proto

## 7. Utilizarea instrumentelor AI

Instrument utilizat: ChatGPT.

Etapele în care a fost utilizat:

- Analiza cerințelor proiectului.
- Adaptarea și integrarea codului existent.
- Generarea setului de date sintetic.
- Implementarea celor trei configurații.
- Automatizarea măsurătorilor de performanță.
- Structurarea raportului.

Rezultatele experimentale sunt obținute prin rularea
aplicației în mediul local.
