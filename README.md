# VR Tutorial App – futtatási útmutató

## Unity-projekt letöltése

[KarsaiArtur/msc-onlab GitHub-repozitórium](https://github.com/KarsaiArtur/msc-onlab)

PowerShellben klónozza a Unity-projektet:

```powershell
git clone https://github.com/KarsaiArtur/msc-onlab.git
```

## Szükséges szoftverek

- Unity Hub
- Unity Editor `6000.3.10f1`
- Docker Desktop a backend futtatásához

## Projekt megnyitása

1. Indítsa el a Unity Hubot, válassza az **Add > Add project from
   disk** lehetőséget, majd jelölje ki a klónozott `msc-onlab` mappát, amely
   közvetlenül tartalmazza az `Assets`, `Packages` és `ProjectSettings` mappákat.
2. A projektet a `ProjectSettings/ProjectVersion.txt` fájlban megadott
   Unity-verzióval kell megnyitni.

## Helyi változók beállítása

1. A projekt megnyitása után másolja le az alábbi fájlt ugyanabba a mappába
   `Variables.cs` néven:

   `Assets/2025 önlab/Scripts/CleanArchitecture/Network/Variables/Variables.example.cs`

2. Állítsa be a környezethez tartozó értékeket:
   - `BackendUrl`: a backend gép címe, protokoll nélkül. Ha a Unity Editor és a
     backend ugyanazon a gépen fut, használja a `localhost` értéket. VR-headset
     esetén a fejlesztői gép helyi hálózati címét adja meg.
   - `BackendPort`: `3000`.
   - `PublicId`: a multiplayer/party kapcsolat többi résztvevője által elérhető
     host-azonosító vagy hálózati cím.
   - `Port`: `7777`, ha a multiplayer portja nincs átállítva.


## Backend indítása

A backend a dolgozathoz mellékelt mappában található. Indítsa el
**a Unity alkalmazás indítása előtt**. A backend futtatási útmutatója a backend
mappájában található `README.md` fájlban van.

## A megfelelő scene megnyitása

A Unity Editor **Project** ablakában keresse meg és nyissa meg ezt a scene-t:

`Assets\2025 önlab\Scenes\TutorialMakerHub.unity`

Ellenőrizze, hogy valóban a `TutorialMakerHub` scene van megnyitva, majd a
**Play** gombbal indítsa el az alkalmazást.
