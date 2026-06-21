# Levend Landschap
**Aiden Deighton**

Levend Landschap is een interactief co-creatieprototype dat niet-menselijke actoren zichtbaar maakt binnen participatieve ontwerpsessies. Deelnemers plaatsen fysieke objecten op een geprinte parkkaart, waarna een camera de posities detecteert en doorstuurt naar een Unity-simulatie waarin vijf diersoorten in real-time reageren op het ontwerp.

---

## Mappenstructuur

```
LevendLandschap/
├── Application/
│   ├── Levend Landschap.exe
│   └── (overige Unity build-bestanden)
├── ArUco/
│   ├── MarkerImages/
│   │   └── marker0 t/m marker24.png
│   ├── ArUco-markers Print Klaar.pdf
│   └── markerlijst.txt
├── Python/
│   └── (alle benodigde Python-scripts)
├── Unity/
│   ├── Assets/
│   ├── Packages/
│   └── ProjectSettings/
└── install.bat
```

---

## Application
Bevat de uitvoerbare applicatie van het prototype:
- **Application/** — de Unity build met het `.exe`-bestand en alle benodigde build-bestanden
- **Python/** — de benodigde Python-scripts om de applicatie uit te kunnen voeren
- **install.bat** — installeert automatisch Python en de benodigde Python-packages

Voor installatie- en gebruiksinstructies, zie **Bijlage H** van het afstudeerverslag.

> **Aanbeveling:** voor het uitvoeren van de applicatie is aanvullende apparatuur nodig (camera, projector, statief). Het wordt aangeraden de demonstratievideo te bekijken voor een indruk van het prototype in gebruik. Tijdens de verdediging zal ook een live demonstratie worden gegeven.

---

## Unity
Bevat het volledige Unity-project met alle bijbehorende bestanden:
- **Assets/Scripts/** — alle Unity C#-scripts van het prototype
- **Python/** — de bijbehorende Python-scripts

---

## ArUco
Bevat alle benodigde ArUco-markers voor gebruik met het prototype:
- **MarkerImages/** — losse PNG-bestanden van alle 25 markers (ID 0 t/m 24)
- **ArUco-markers Print Klaar.pdf** — afdrukklaar overzichtsdocument
- **markerlijst.txt** — overzicht van alle marker-ID's en bijbehorende objecten

---

## Video's
- 🎥 [Demonstratievideo — Levend Landschap](https://www.youtube.com/watch?v=fb3deget3DI&t=236s)
- 🎥 [Opstarten & Kalibratie](https://www.youtube.com/watch?v=w9Zq11m_PGE&t=9s)
