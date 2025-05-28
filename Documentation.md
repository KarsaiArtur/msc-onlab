# Osztályok
- Interaktív objektumok
  - Prefab-ek
    - [GeneralInteractiveObject](#generalinteractiveobject)
    - [Action Button](#action-button)
    - [Actions Panel](#actions-panel)
    - [Interaction Button](#interaction-button)
    - [Info Button](#info-button)
  - Szkriptek
    - [Actions.cs](#actionscs)
    - [LevitateGrabInteractable.cs](#levitategrabinteractablecs)
    - [ItemObject.cs](#itemobjectcs)
    - [InteractiveButton.cs](#interactivebuttoncs)
    - [InfoButton.cs](#infobuttoncs)

- InfoHub tablet
  - Prefab-ek
    - [Info Hub](#info-hub)
    - [Info Hub Spawner](#info-hub-spawner)
    - [Information Window](#information-window)
    - [Main Category](#main-category)
    - [Item](#item-1)
  - Szkriptek
    - [InfoHub.cs](#infohubcs)
    - [Window.cs](#windowcs)
    - [InformationWindow.cs](#informationwindowcs)
    - [MainCategory.cs](#maincategorycs)
    - [Item.cs](#itemcs)
    - [InfoHubGrabHandler.cs](#infohubgrabhandlercs)
    - [SocketRespawner.cs](#socketrespawnercs)

- XR Rig és controllerek
  - Prefab-ek
    - [XR Rig](#xr-rig)
    - Interactor-ok
      - [Teleport Interactor](#teleport-interactor)
      - [Direct Interactor](#direct-interactor)
      - [Ray Interactor](#ray-interactor)
      - [Custom Ray Interactor](#custom-ray-interactor)

- Tutorial
  - Prefab-ek
    - [Tutorial](#tutorial)
    - [Tutorial Level](#tutorial-level)
    - [Tutorial Informations Window](#tutorial-informations-window)
  - Szkriptek
    - [Tutorial.cs](#tutorialcs)
    - [TutorialLevel.cs](#tutoriallevelcs)
    - [TutorialInformationsWindow.cs](#tutorialinformationswindowcs)


## Interaktív objektumok
A felhasználó bizonyos modellekhez létrehozhat egy lekicsinyített interaktív másolatot, amelyen különféle műveleteket végezhet el. Az alapvető interakciók közé tartozik a megfogással történő mozgatás, forgatás, valamint a nagyítás és kicsinyítés. Emellett egy dedikált panelen további, gombnyomással aktiválható egyedi akciók is definiálhatók.
### Prefab-ek
 - #### GeneralInteractiveObject
    Egy általános prefab sablon az interaktív objektumok számára, amely előre be van állítva a különféle akciók kezelésére. Új interaktív objektum létrehozásához elegendő ezt a prefabot lemásolni, majd gyermekobjektumként hozzárendelni a kívánt 3D modellt. Ezután az ***Item UI*** gyerekének meg lehet adni az ***Actions Panel***-t, illetve az ***Info Buttons Panel*** és az ***Interactive Buttons Panel***-nek pedig az ***Info Button*** és ***Interactive Button*** gombokat lehet beállítani. Az objektum méretének korlátait az ***XR General Grab Transformer*** komponensben lehet megadni a minimális és maximális értékek beállításával. A forgatási sebesség pedig a ***Levitate Grab Interactable*** komponens Rotation Speed értékének módosításával állítható.

  - #### Action Button
    Ez a gomb, amellyel megadhatóak további akciók. Új akció hozzáadásához egy onClick eseményt kell hozzáadni.
    ##### Fontosabb gyerekei
    - ##### Icon
      Konfigurálható az akciógomb ikonja és színe.

 - #### Actions Panel
    Ez a panel a lekicsinyített modell alatt jeleníthető meg, és lehetőséget biztosít egyéb akciógombok megjelenítésére. Egy új modellhez le kell ezt másolni, illetve hozzáadni az ***Action Button*** prefab-eket.
    ##### Fontosabb gyerekei
    - ##### Buttons 
      A kívánt ***Action Button gombokat*** ennek a panelnek a gyerekeként kell hozzáadni. A rendszer ezeket automatikusan egymás mellé, egy sorban helyezi el.
    - ##### Action Functions
      A kívánt akció függvények ezen az objektumon keresztül érthetőek el. Az ***Action Button gombok*** onClick hozzáadásakor ezt az objektumot kell hozzárendelni, majd kiválasztani a lefuttatni kívánt függvényt.

 - #### Interaction Button
    Ez egy 3D-s gomb, amelyet el lehet helyezni az interaktív objektumon belül, amely megnyomásának hatására kiváltható egy esemény. A gomb átlátszódik a modellen, tehát a belselyébe is elhelyezhető.

 - #### Info Button
    Ez egy 3D-s gomb, amelyet el lehet helyezni az interaktív objektumon belül, amely megnyomásának hatására megjelenik egy ablak, amelyben egyedi információ jeleníthető meg. Az ablak konfigurálását (szöveg, színek) egyszerűbb a rajta található ***InfoButton.cs*** szkripttel végezni.

### Szkriptek
 - #### Actions.cs
    Ebben az osztályban definiálhatóak azok a függvények amelyeket az ***Action Button gombok*** megnyomásakor szeretne a felhasználó lefuttatni. Az ***Actions Panel*** prefab-ben található ***Action Functions*** objektumra van rárakva.

 - #### LevitateGrabInteractable.cs
    Ez az osztály van az interaktív objektumokon, a ***XRGrabInteractable*** osztályból öröklődik. Az objektum kívánt viselkedését szabályozza megfogáskor és elengedéskor illetve a forgatását valósítja meg. Elengedéskor az objektum pozíciója lefagy, megfogáskor viszont feloldódik ez a korlátozás.

 - #### ItemObject.cs
    Ebben az osztályban lehet megadni az interaktív objektumhoz tartozó fontos adatokat.
    További fontos adatok megadásához érdemes leszármaztatni egy szkriptet ebből az osztályból és azt ráhelyezni a ***GeneralInteractiveObject*** objektumra. Ha a leszármaztatott osztály ezen információira esetlegesen később szükség lenne, az ***itemProperties*** Dictionary-ben ezeket el lehet tárolni kulcs-érték párokként, így könnyen hozzáférhető például egy prefab.
    - Példa:

          public class Animal : ItemObject {
            [SerializeField] GameObject foodPrefab;

            override public void InitProperties()
            {
                base.InitProperties();
                itemProperties["foodPrefab"] = foodPrefab;
            }
          }
 - #### InteractiveButton.cs
    Az ***Interaction Button*** prefab-en található szkript, amelyben definiálható, hogy milyen esemény váltódjon ki a megnyomás hatására.

 - #### InfoButton.cs
    Az ***Info Button*** prefab-en található szkript. A `SetData(InfoButonData data)` függvénnyel egyszerűen beállítható többek között az ablak és a szöveg színe, a gomb pozíciója a modellhez képest, illetve maga a szöveg. Továbbá az is megadható, hogy az ablak a gombhoz képest melyik irányba nyíljon meg: TopLeft, TopRight, BottomLeft, BottomRight.

## InfoHub tablet
Ez az eszköz a program 3D-s főmenüjeként szolgál. A felhasználó ezen az eszközön keresztül vezérelheti a program működését és annak interaktív elemeit. Itt határozható meg, hogy milyen típusú interaktív objektumok jelenjenek meg a programban. Az eszköz emellett hozzáférést biztosít a Tutorial-ok irányításához, lehetővé téve a lépések közötti navigációt és a tanulási folyamat támogatását. Továbbá ezen a felületen keresztül jeleníthetők meg a felhasználó számára fontos információk és visszajelzések.
### Prefab-ek
  - #### Info Hub
    Maga a felhasználó által megfogható eszköz, amelyhez tartozik a megjelenített felhasználói felület.
    ##### Fontosabb gyerekei
    - ##### UI 
      A programban megadható, hogy az interaktív modellek milyen fő kategóriára bonthatók. Ezek a főkategóriák itt adhatóak meg. Továbbá az is megadható, hogy milyen ablakok jelenjenek meg az ***Info Hub*** felhasználói felületén. Ez maximum 2 darab lehet.
    - ##### Tabs
      A két megjelenített ablak között vált.

  - #### Info Hub Spawner
    Ez egy asztal, ami az ***InfoHub*** létrehozását intézi. Ha a felhasználó elveszi róla az aktuális ***InfoHub***-ot, akkor automatikusan létrehoz egy újat. Az ***Info Hub Socket***-nek a ***Socket Respawner*** komponensén lehet megadni a létrehozni kívánt ***InfoHub*** prefab-jét, és beállítani néhány paramétert.

  - #### Information Window
    Ezen az ablakon jelennek meg az elérhető interaktív modellek és azok főkategóriái. A felhasználó itt böngészhet a különböző típusok között, majd egy kiválasztott modellt a jelenetbe helyezhet.
    
  - #### Tutorials Window
    Ezen az ablakon jelennek meg az elérhető interaktív modellekhez tartozó Tutorialok szintekre bontva. Megadhatóak olyan Tutorial szintek is, amelyek alapból nincsenek feloldva, csak ha a többi már teljesítve van.
    
  - #### Tutorials Window
    Ezen az ablakon jelennek meg az elérhető interaktív modellekhez tartozó Tutorialok szintekre bontva. Megadhatóak olyan Tutorial szintek is, amelyek alapból nincsenek feloldva, csak ha a többi már teljesítve van.

  - #### Tutorial
    Egy adott interaktív objektumhoz tartozó Tutorial UI prefab-je. Az objektum nevét írja ki automatikusan.

  - #### Tutorial Level
    Egy adott interaktív objektumhoz tartozó Tutorial egy szintjének az UI prefab-je. A szint nevét írja ki automatikusan. Továbbá ikonnal automatikusan jelződik a szint státusza: nem megcsinált, megcsinált, zárolt.
    
  - #### Tutorial Informations Window
    Tutorial közben itt vannak megjelenítve a felhasználó számára fontos információk. A jelenlegi feladat leírása, és hogy hol tart benne, illetve az egész tutorial progressziója.

  - #### Main Category
    Az ***Information Window*** bal oldali paneljén megjelenített főkategóriák prefabje. Kiírja a megadott nevet.

  - #### Item
    A főkategóriákhoz tartozó interaktív modellek felhasználói felületi prefabje. Az ***Information Window*** jobb oldalán jelennek meg. Kiírja a megadott nevet.


### Szkriptek
  - #### Window.cs
    A felhasználói felületen megjelenített ablakok ősosztálya. Definiálható benne, hogy mi történjen annál az eseménynél, amikor egy ***Info Hub*** megfogásra kerül, vagy egy Tutorial elkészül.
  
  - #### InformationWindow.cs
    Az ***Information Window*** prefab-hez tartozó szkript. Létrehozza a főkategóriákat, illetve beállítja, hogy az adott kategóriához tartozó modellek jelenjenek meg.

  - #### TutorialProgressionWindow.cs
    A ***Tutorial Informations Window*** prefab-hez tartozó szkript. Feliratkozik minden tutorial feladat `ProgressChanged` eseményére, és ha ez kiváltódik, akkor frissíti az ablak állapotát, az új információkkal.
    
  - #### MainCategory.cs
    A ***Main Category*** prefab-hez tartozó szkript. Megadható a főkategóriához, hogy milyen interaktív modellek (***Item***) tartozzanak. Továbbá megadható a kategória neve is.

  - #### InfoHub.cs
    Az ***Info Hub*** eszköz irányításáért felel. Felelőssége az ablakok kezelése: ablakok létrehozása, tab váltás, eszköz megfogásakor onGrab lefuttatás, illetve Tutorial teljesítésénél onTutorialComplete lefuttatás.

  - #### Item.cs
    Ez a szkript az ***Item*** prefab-hez tartozik. Segítségével megadható a hozzárendelt lekicsinyített modell (***ItemObject***), amely a felhasználó gombnyomására automatikusan elhelyezésre kerül a jelenetben. Továbbá itt kerülnek inicializálásra az ***ItemObject***-ek ***itemProperties*** Dictionary-je.
    
  - #### TutorialsWindow.cs
    Ez a szkript a ***Tutorial Window*** prefab működését vezérli. A `CreateOrUpdateTutorials(string mainCategory)` függvény alapján létrehozza a megadott ***MainCategory Item***-ekhez tartozó Tutorial-okat. Minden egyes Tutorial több szintet tartalmaz, amelyek Unity Scene-ként vannak definiálva. Egy szintre kattintva automatikusan betöltődik a hozzá tartozó jelenet. A betölthető szintek nevét két külön listában lehet megadni: az egyik a szabadon elérhető (sima), a másik a zárolt szinteket tartalmazza. Ez a szkript felelős azért, hogy értesítse a ***TutorialLevel***-eket a felhasználói felület frissítésének szükségességéről, amennyiben változás történik a szintek státuszában. Ez a folyamat független attól, hogy az ***Info Hub*** eszköz éppen a felhasználó kezében van, vagy csak most veszi fel azt – a frissítés mindkét esetben automatikusan megtörténik.
  
  - #### Tutorial.cs
    A ***Tutorial*** prefab-hoz tartozó szkript. Felelőssége a hozzá tartozó interaktív objektum Tutorial szintek státuszának inicializálása.
  
  - #### TutorialLevel.cs
    Egy Tutorial szinthez tartozó szkript. El van benne tárolva a szint jelenlegi státusza egy ***TutorialLevelStatus*** enum-ként. Státusz változás során felelőssége a felhasználói felületen a státusz ikon frissítése.
    

  - #### InfoHubGrabHandler.cs
    Azért felel, hogy az ***InfoHub*** megfogásakor megjelenítse a UI felületét, de csak akkor, ha nem egy socket fogta meg.

  - #### SocketRespawner.cs
    Ez egy általános célú szkript, amely objektumok automatikus létrehozására szolgál. Egy megadott prefab alapján új példányt hoz létre, valahányszor az aktuális példány eltávolításra kerül. Beállítható, hogy mekkora távolságra kell kerülnie a meglévő példánynak, vagy mennyi időnek kell eltelnie az elvétel után az új példány létrehozásához. A socket meg is fogja az objektumot, tehát ha egy olyan prefab van megadva, ami akciót hajt végre megfogásra, akkor arra külön figyelni kell.

## XR Rig és controllerek
Az ***XR Rig*** a felhasználó VR-beli nézőpontját és vezérlését biztosítja. Tartalmazza a főkamerát, valamint a bal és jobb kézhez tartozó kontrollereket, amelyekhez különféle interaktorok kapcsolhatók a környezettel való interakciókhoz és a mozgáshoz.
### Prefab-ek
  - #### XR Rig
    Itt található a ***Main Camera*** és a kettő kéz controllere.
    ##### Fontosabb gyerekei
    - ##### Locomotion System
      A gyerekeként adhatóak meg a különböző mozgási rendszerek. Például ***Teleportation Provider***.
    - ##### LeftHand Controller és RightHand Controller
      Ezek gyerekeként kell beállítani a különböző ***Interactor***-okat, és ezután az ***XR Interaction Group*** komponensen fontossági sorrendben megadni őket, mert az előrébb lévők, felülírhatják a hátrébb lévőket.
  - #### Interactor-ok
    - ##### Teleport Interactor
      Egyenes sugár szerinti teleportációra használható.
    - ##### Direct Interactor
      Objektumokkal való direkt megfogásra és interakcióra használható.
    - ##### Ray Interactor
      Objektumokkal és UI felülettel való sugaras megfogásra és interakcióra használható.
    - ##### Custom Ray Interactor
      Objektumokkal és UI felülettel való sugaras megfogásra és interakcióra használható. A hagyományos működéshez képest annyiban tér el, hogy a ***Custom XR Ray Interactor*** komponensén meg lehet adni tag-eket, és az ilyen tag-ekkel rendelkező objektumokat nem ForceGrab mechanizmussal fogja meg, de a többit igen. Kifejezetten az interaktív objektumok megfogására és mozgatására lett ez létrehozva.

### Szkriptek
  - #### CustomXRRayInteractor.cs
    Az ***XRRayInteractor*** osztályból származik. A listában lévő tag-gel rendelkező objektumokat nem ForceGrab mechanizmussal fogja meg, a többinek viszont beállítja a pozícióját a sajátjára.

## Tutorial

### Prefab-ek
  - #### Boundary
    Egy láthatatlan téglatest alakú korlát, amely megakadályozza, hogy a felhasználó túllépje a meghatározott terület határait. A ***Boundary*** komponensének meg kell adni az ***XR Rig*** releváns részeit, valamint a korlát közepét és méretét. Ezek mellett megadható egy ***Plane*** is, ami szintén akkora lesz mint a korlát. Itt érdemes egy ***Teleportation Area*** komponenssel rendelkező objektumot megadni, mert akkor a felhasználónak a teleportálás csak a korláton belül lesz megengedve.
    ##### Fontosabb gyerekei
    - ##### DarkEffect
      Ez a vizuális figyelmeztető rendszer azt a célt szolgálja, hogy jelezze a felhasználónak, ha túl közel kerül a határhoz. Ilyenkor a képernyő fokozatosan elsötétül, csökkentve ezzel a térérzékelési zavarokból eredő kellemetlenségeket, mint a szédülés vagy hányinger. A ***Dark Effect*** komponensen az ***Offset*** megadásával állítható be, hogy a korláttól mennyire kezdődjön az effektus, a ***Fade Duration*** beállításával pedig, hogy mennyi idő alatt feketedjen el teljesen.

    - ##### Canvas
      A fekete képet tartalmazza, aminek az átlátszósága változik.

### Szkriptek
  - #### TutorialController.cs
    Ez az osztály kezeli a ***TutorialTask***-okat, amelyeket egy listában tárol. Minden tutorial scene-hez kell egy külön. Amikor elkészül egy feladat, akkor a `TaskDone()` függvénye lefut, ami vált a következő feladatra, vagy ha kész, akkor értesíti a ***TutorialManager***-t. Le lehet tőle kérni a jelenlegi feladat leírását és állapotát, illetve az egész tutorial progresszióját.
  
  - #### TutorialTask.cs
    A tutorial feladatok alapját képező ősosztály, amelyből minden egyes feladatnak származnia kell. Itt van számontartva a teendő leírása, célja, jelenlegi állása, és, hogy készen van-e. Egy eseményt is biztosít, amelyet a leszármazott osztályok a `RaiseChange()` metódus meghívásával válthatnak ki. Erre az eseményre iratkozik fel a ***TutorialProgressionWindow***, hogy tudja mikor kell frissítenie magát. Amikor egy leszármazott osztály feladat elkészül, akkor a `TaskCompleted()` függvényt kell meghívnia, és ez értesíti a ***TutorialController***-t a `TaskDone()` metódusa meghívásával.
  
  - #### TutorialManager.cs
    Ez egy singleton osztály, amely a teljes Tutorial rendszer központi vezérléséért felelős. Jelenetek között megőrzi az interaktív objektumokhoz tartozó szintek állapotát, egy belső Dictionary segítségével, amely nyomon követi, hogy melyik modell melyik szintje milyen státuszban van. Az osztály tartalmazza az aktuálisan betöltött Tutorial jelenet nevét is, valamint lehetőséget biztosít a jelenlegi interaktív objektumhoz tartozó ***itemProperty***-k lekérdezésére, amelyeket a Tutorial jelenetben lehet hasznosítani. Ezen felül tárolja a felhasználó által éppen megfogott ***Info Hub*** eszközt is, amely automatikus értesítést kap, ha egy Tutorial szint teljesítésre került. A jelenetek közötti váltásért szintén ez az osztály felel. DontDestroyOnLoad segítségével jelenetek között is megmarad.

  - #### Boundary.cs
    A megadott pozíció és méret alapján meghatározza a határok méretét és elhelyezkedését, valamint opcionálisan a hozzá tartozó ***Plane*** méretét is. A `LateUpdate()` metódus során folyamatosan ellenőrzi, hogy a felhasználó az érvényes területen belül tartózkodik-e, és ha túllépi a határt, automatikusan visszaállítja az ***XR Rig*** pozícióját. Mivel a ***Main Camera*** helyzete nem módosítható közvetlenül, a mozgás korrekcióját az ***XR Rig*** mozgatásával végzi.

  - #### DarkEffect.cs
    A határközeli vizuális visszajelzést vezérli a ***Boundary*** adatai alapján. Beállítja a ***Collider*** pozícióját és méretét úgy, hogy az az ***Offset*** érték figyelembevételével kissé kisebb legyen a tényleges korlátnál. Az ***OnTriggerExit*** és ***OnTriggerEnter*** események hatására ***Coroutine*** segítségével elindítja az elsötétedést vagy a kivilágosodást, a folyamatot pedig szükség esetén megszakítja. A sötétedés egy fekete UI-kép alfa csatornájának fokozatos változtatásával valósul meg.

## Példa implementáció
  ### ItemObject implementáció
  - #### Animal.cs
    Egy állatot modellez. Megadható benne, hogy milyen táplálékot fogyaszt, illetve milyen éghajlatú talajt preferál. Ezek utána elmentésre kerülnek az ***itemProperties*** attribútumban, így ezeket az információkat fel lehet használni később a Tutorial-okban.
    Emellett az állat modell egyes tulajdonságai JSON fájllal is konfigurálható, így akár szervertől is lekérhetőek a fájlok. Ilyen az állat neve, illetve az ***Interaction*** és ***Info Button***-ök. Ezek külön data osztályok segítségével működnek (InfoButtonData, InteractionButtonData, AnimalData), amelyekbe beolvasódik az adat, majd a megadott paraméterek alapján beállítódnak.

    Példa JSON file:

        {
          "name": "Horse",
          "infoButtons":[
              {
                  "buttonName": "nose",
                  "offset": {
                      "x": 0.078,
                      "y": 2.7,
                      "z": 2.441
                  },
                  "direction":"bottomLeft",
                  "color": "00FF00",
                  "textColor": "99FFCC",
                  "text": "Horse nose."
              },
              {
                  "buttonName": "head",
                  "offset": {
                      "x": 0,
                      "y": 3.359,
                      "z": 3
                  },
                  "direction":"topRight",
                  "color": "9933FF",
                  "text": "Big AHHHH head"
              }
          ],
          "interactionButtons":[
              {
                  "offset": {
                      "x": 0.55,
                      "y": 1.2,
                      "z": 0.81
                  },
                  "bones":[
                      {
                          "name":"Leg2",
                          "rotationOffset":{
                              "x":40,
                              "y":11,
                              "z":8
                          }
                      }
                  ]
              }
          ]
        }
  ### Interactive Button implementáció
  - #### AnimalInteractiveButton.cs
    Az implementáció működéséhez szükséges, hogy a modellnek legyenek csontjai. A gomb megnyomására a megadott csontok a megadott irányba elfordulnak, majd újbóli megnyomás hatására visszafordulnak eredeti pozíciójukba. Itt figyelni kell, mert a Blender Z tengelyt használ felfelé irányként, és eltérő alapértelmezett csontforgatási rendszert alkalmaz. Exportáláskor, mivel a Unity Y-tengelyes rendszert használ más előre irányuló tengellyel, a gyermekcsontok forgatása tükrözöttnek tűnhet a szülőjükhöz képest.

  ### Tutorial Task implementációk
  - #### Bin.cs
    Az ***OntriggerEnter*** és ***OnTriggerExit*** függvényeiben ellenőrzi az objektum tag-jét, és ha az "Dropping", akkor növeli, vagy csökkenti a `progression` változót, és meghívja a `RaiseChange()` metódust. Ha pedig a `progression` annyi mint a `goal`, akkor a `TaskCompleted()` függvényt is meghívja.
  
  - #### AnimalFoodSocketManager.cs
    Egy listában tárolja a tutorialban lévő ***AnimalFoodSocket*** példányokat. Az `Update()` függvényében ellenőrzi, hogy a socket-ekben megfelelő objektum van-e, és ha szükséges frissíti a `progression` értéket illetve meghívja a `RaiseChange()` metódust. Ha pedig a `progression` annyi mint a `goal`, akkor a `TaskCompleted()` függvényt is meghívja.

  - #### CoordManager.cs
    Egy grid alapú talaj felületet hoz létre, amelynek a talaj textúrája megváltoztatható. Létrehoz koordinátákat egy listában, amely alapján a felület felosztódik gridekre. ***TerrainType***-ok is hozzárendelődnek a koordinátákhoz, amelyek megváltoztatásával, majd az `Initialize()` függvény újbóli meghívásával a felületen más talaj textúra renderelődik ki. A Tutorial-ban ellenőrizve van az állat által preferált talajtípus, amely ellenőrizve van minden ***TerrainType*** változáskor és ha mind megfelelő, a ***TutorialTask*** elkészült.
  
  ### Egyéb tutorial-hoz tartozó osztályok
  - #### TerrainTool.cs
    Egy eszköz, amely segítségével teljesíthető a talajtípusos Tutorial-t. Megfogásakor az eszköz fölött megjelenik egy kis felhasználói felület, ahol a kontroller balra és jobbra mozgatásával lehet váltani a talajtextúrák között. A ***CooordManager*** felületére mutatva körvonalazódik egy adott grid, majd a kontroller használatával megváltoztatható a talaj textúrája a jelenleg kiválaszottra. A gombot letartva egyszerre több grid talajtípusa is könnyedén megváltoztatható.

  - #### LaserSoundController.cs
    Tartalmaz három ***AudioSource*** változót, egy eleje, egy közepe és egy vége hangot. A `PlayActivationSound()` függvény meghívására lejátsza az eleje hangot és utána ismétlődve a közepét. A `PlayDeactivationSound()` metódus megállítja az ismétlődést, és lejátsza a vége hangot.

  - #### AnimalFoodSocket.cs
    Egy socket, ami ellenőrzi, hogy a nála lévő objektum `foodName` változója megegyezik-e a neki megadottal, és ha igen, akkor az `isCorrect` változója igaz értéket vesz fel.
  
  - #### Tool.cs
    Kétkezes eszközökhöz készült. Amikor megfogja a felhasználó, akkor beállítódik, hogy meglehessen kettő kézzel fogni. Erre azért volt szükség, mert csak így működött jól, hogyha elvettem egy socket-től.

  - #### FeedableAnimal.cs
    Létrehozza a ***TutorialManager***-ben megadott állat egy példányát.

  - #### AnimalFood.cs
    Megadható neki egy `foodIcon` kép és egy `foodName`, hogy ezeket később el lehessen kérni.

  - #### DontDestroyScript.cs
    Az objektum, amin rajta van ez a szkript, nem szűnik meg létezni scene váltáskor.