## Progetto:
- disk analyzer
- RAM analyzer
- network analyzer
- process analyzer

> Per i releases, creare distribuzioni almeno per debian (.deb) e windows (.exe).
Magari nei releases fare una versione con dipendenze incluse (molto più pesante) e una versione che richiede .NET runtime (tutto da specificare nel README).
Per gli aggiornamenti si potrebbe implementare una chiamata alla API di github che controlla se c'è una nuova release e notifica l'utente da terminale che potrà scaricare la nuova versione


* Bisognerà creare un README prima della prima release dove si indica all'utente come installare il programma o come compilarlo da sorgente, indicare le dipendenze

* Quando il progetto comincia a crescere potremmo implementare dei test automatici con la libreria [xUnit](https://xunit.net/?tabs=cs)


**Pacchetti**:
- [Spectre.Console](https://spectreconsole.net/)


**Regole**:
- nomi variabili, funzioni ecc in INGLESE
- commenti in ITALIANO
- feature/<nome-feature>
- messaggi commit in INGLESE e minimamente esplicativi
- naming rules seguire RIDER
- ogni feature nuova deve avere il suo branch, che poi dovrà avere una pull request per tornare nel main
- utilizzare il linguaggio più recente di C#

