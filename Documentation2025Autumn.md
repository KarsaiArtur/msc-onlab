## Tutorial objektumok
A felhasználó létrehozhat interaktív objektumokat, amelyen különféle műveleteket végezhet el. Az alapvető interakciók közé tartozik a megfogással történő mozgatás, forgatás. Emellett egy dedikált panelen további, gombnyomással aktiválható akciók is vannak. Ez a panel az objektum megfogásakor jelenik meg, és ilyenkor ki is jelölődik az objektum. Egyszerre csak egy objektum lehet kijelölve.
### Prefab-ek
 - #### InteractiveCube
    Jelenleg az egyetlen tutorial objektum. Ezeket tudja a szerkesztő létrehozni és tutorialt összerakni belőle.

### Szkriptek
 - #### InteractiveObject.cs
    A ***TutorialObject*** és a ***TargetArea*** osztályok közös absztrakt őse. Megvalósítja az objektumok közös viselkedését, és közös akció gombjaiknak a funkcióit.
    - ##### DeleteObject:
      Kitörli az objektumot, és ha van a hozzá tartozó feladatot és célterületeket.
    - ##### Deselect:
      Megszünteti az objektum kijelölését.
    - ##### ToggleIsLocked:
      Zárolja, vagy feloldja az objektum mozgatását.
    - ##### ToggleTransformGizmo:
      Be vagy kikapcsolja a futásidejű gizmokat.

 - #### TutorialObject.cs
    Az ***InteractiveObject*** osztályból öröklődik. Megvalósítja az ***InteractiveObject*** által még meg nem valósított gombjainak a funkcióit.
    - ##### ToggleGravity:
      Be vagy kikapcsolja, hogy hasson-e az objektumra a gravitáció játék módban.
    - ##### ToggleHoldableByPlayer:
      Be vagy kikapcsolja, hogy megfogható legyen-e az objektum a játékos által játék módban.
    - ##### TogglePhaseThrough:
      Be vagy kikapcsolja, hogy átmehessen-e más objektumokon.
    - ##### CreateTask:
      Létrehoz egy új feladatot az objektumhoz.
    - ##### CreateTargetArea:
      Létrehoz egy új célterületet az objektumhoz tartozó feladathoz.
    - ##### ToggleTargetAreas:
      Be vagy kikapcsolja, hogy látszódjanak-e az objektumhoz tartozó feladat célterületei.

 - #### ObjectGrabInteractable.cs
    Az ***XRGrabInteractable*** osztályból öröklődik. Az objektum kívánt viselkedését szabályozza megfogáskor és elengedéskor illetve a forgatását valósítja meg. Elengedéskor az objektum pozíciója lefagy, megfogáskor viszont feloldódik ez a korlátozás.

 - #### TutorialObject.Data.cs
    Mentéskor a ***TutorialObject*** példányokat átkonvertáljuk ebbe az osztályba, hogy könnyen elmenthetőek legyenek JSON-ben.

## Célterületek
A felhasználó létrehozhat célterületeket, amik a tutorial elkészültségének vizsgálásához szükségesek.
### Prefab-ek
 - #### TargetCube
    A cél terület, ami félig átlátszó, és nem ütközik más objektumokkal.

### Szkriptek
 - #### TargetArea.cs
    Az ***InteractiveObject*** osztályból öröklődik. A `ShowCollider` függvényével a láthatósága állítható, játék módban viszont teljesen láthatatlan, mert kikapcsolom a renderer-ét. Az `OnTriggerEnter` és az `OnTriggerExit` metódusaiban ellenőrzi, hogy a vele interakcióba lépett objektum tutorial címkéje megyezik-e a sajátjával, és ha igen kiváltja a `TargetNumberChanged` eseményét.

 - #### TargetArea.Data.cs
    Mentéskor a ***TargetArea*** példányokat átkonvertáljuk ebbe az osztályba, hogy könnyen elmenthetőek legyenek JSON-ben.

 - #### Vector3.Data.cs
    Mentéskor a ***Vector3*** mezőket átkonvertáljuk ebbe az osztályba, hogy könnyen elmenthetőek legyenek JSON-ben.

## Futásidejű Gizmo
Futásidejű gizmok objektumokhoz. Lehet vele az objektumokat mozgatni, forgatni és átméretezni.
### Prefab-ek
 - #### SelectTransformGizmo
    Kell azokba a jelenetekbe, ahol szeretnénk futásidejű gizmokat.

### Szkriptek
 - #### SelectTransformGizmo.cs
    Nem a saját osztályom, csak átalakítottam, hogy VR-ban is működjön. Bekapcsolja és vezérli a futásidejű gizmokat. Forrás: DA LAB (https://www.youtube.com/@DA-LAB).

 - #### Egyéb osztályok
    Sok más osztály, amik a gizmok megfelelő működéséhez kellenek, amiket nem én csináltam, csak átalakítottam, hogy VR-ban is működjenek. Forrás: Peter @sHTiF Stefcek.

## Tutorial szerkesztő vezérlő
Ez felelős a szerkesztő mód vezérléséért. 
### Szkriptek
 - #### TutorialEditorManager.cs
    Singleton osztály. Tutorial betöltésekor a SpawnPointManager osztály segítségével a szerkesztőt a tutorialban megadott kezdőpozícióra teszi. A `SaveTutorial` függvénye a tutorialban szereplő tutorial objektumokat és célterületeket átkonvertálja az adat osztályaikká, és így menti. A `SetSpawnPoint` függvénye beállítja a tutorial kezdőpozícióját a szerkesztő jelenlegi helyzetére. A `CreateTask` metódusa, hoz létre új feladatot. A feladatok sorrendjének változtatását is ez az osztály végzi a `MoveTaskUp` és a `MoveTaskDown` függvényeivel.

 - #### SpawnPointManager.cs
    Singleton osztály. A `SetPositions` függvényével adható meg neki, hogy mi a kamera pozíciója, és hogy mi legyen a felhasználó helyzete. Az `OnSceneLoaded` metódusa, akkor fut le, amikor betöltődött egy új jelenet. Ilyenkor állítja be a felhasználó pozícióját a korábban megadottra.

## Tutorial játék mód vezérlő
Ez felelős a játék mód vezérléséért. 
### Szkriptek
 - #### TutorialPlayModeManager.cs
    Singleton osztály. Tutorial betöltésekor a SpawnPointManager osztály segítségével a szerkesztőt a tutorialban megadott kezdőpozícióra teszi. Tutorial betöltésekor elmenteti a célterületekkel, hogy mennyi objektum szerepel bennük kezdetben. Ezután az első feladat célterületeinek `TargetNumberChanged` eseményére feliratkoztatja a `ProgressChanged` függvényét. Ez a metódus összeszámolja a jelenlegi feladat célterületeiben lévő objektumok számát, és ha ez megegyezik a feladatban megadott `targetNumber` értékkel, akkor elkészült a feladat. Amikor a játékos tovább lép a következő feladatra, akkor lefut a `TaskDone` függvény, ami beállítja az új feladatot, és feliratkozik a célterületeinek eseményére.

  - #### DontDestroyScript.cs
    Az objektum, amin rajta van ez a szkript, nem szűnik meg létezni scene váltáskor.

## Objektum vezérlő
Ez felelős az objektumok vezérléséért szerkesztő és játék módban is.
### Szkriptek
 - #### ObjectManager.cs
    Singleton osztály. A `Start` függvényében, ami akkor fut le, amikor létrejön ez a gameObject, létrehozza az éppen betöltött tutorial objektumait és célterületeit. Ennek az osztálynak a segítségével lehet a jelenlegi tutorialban lévő objektumokat és célterületeket lekérni, hozzáadni, törölni és megtalálni.
    
## IHViewElement
Az oldalakon megjelenített adatok osztályai.
### Szkriptek
 - #### IHViewElement.cs
    Az oldalakon megjelenített adatok ősosztálya.

 - #### IHTask.cs
    Az ***IHViewElement*** osztályból származik le, és a feladat információit tartalmazza. A `DetectMode` azt adja meg, hogy a feladatban objektumok, vagy pedig a játékos pozícióját kell vizsgálni. Az `ObjectDetectMode` pedig azt adja meg, hogy belerakást/belépést vagy kivételt/távozást kell vizsgálni. A `tagName` az a címke, amiáltal ellenőrizni tudják a célterületek, hogy a velük interakcióba lépett objektumok a megfelelőek-e. A célterületek a feladataiktól kapják ezt a címkét, tutorial objektumoknak pedig meg lehet adni. Jelenleg 4 fajta feladat hozható létre. Adott számú objektum elhelyezése egy területen; adott számú objektum eltávolítása onnan; a játékos belépése egy adott helyre; illetve a játékos távozása egy adott területről.

 - #### IHTutorial.cs
    Az ***IHViewElement*** osztályból származik le, és a tutorial információit tartalmazza. 

 - #### IHTutorialList.cs
    Az ***IHViewElement*** osztályból származik le, és a tutorial lista nézetben megjelenő információit tartalmazza. 

 - #### IHTutorialObject.cs
    Az ***IHViewElement*** osztályból származik le, és az objektum információit tartalmazza. 

 - #### IHTutorialSimple.cs
    Az ***IHViewElement*** osztályból származik le, és a tutorial legalapabb információit tartalmazza. 

## InfoHub tablet
Ez az eszköz a program 3D-s főmenüjeként szolgál. A felhasználó ezen az eszközön keresztül vezérelheti a program működését és annak interaktív elemeit. Továbbá ezen a felületen keresztül jeleníthetők meg a felhasználó számára fontos információk és visszajelzések. Minden jelenetben/módban (Főmenü, Szerkesztő mód és Játék mód) különböző ablakokkal felkonfigurált InfoHub prefabok elérhetőek, így mindig csak a releváns ablakok nyithatóak meg.
### Prefab-ek
  - #### Info Hub
    Maga a felhasználó által megfogható eszköz, amelyhez tartozik a megjelenített felhasználói felület.
    ##### Fontosabb gyerekei
    - ##### UI 
      Az UI egy állandó háttérrel rendelkezik, amelyre mindig az aktuálisan megnyitott ablak tartalma kerül. Ablakváltáskor mindig a View példányok cserélődnek.
    - ##### Menu
      Az InfoHub-nak megadható, hogy milyen ablakok legyenek megnyithatóak, amelyek itt adhatóak meg. A menu gyerekei lesznek azok a menügombok, amelyeket megnyomva kerül sor ablakváltásra.
    - ##### View Hander
      A jelenleg megjelenített ablakért, illetve az ablakok váltásáért felel. InfoHubonként egy példány.

  - #### Info Hub Spawner
    Ez egy asztal, ami az ***InfoHub*** létrehozását intézi. Ha a felhasználó elveszi róla az aktuális ***InfoHub***-ot, akkor automatikusan létrehoz egy újat. Az ***Info Hub Socket***-nek a ***Socket Respawner*** komponensén lehet megadni a létrehozni kívánt ***InfoHub*** prefab-jét, és beállítani néhány paramétert.

  - #### View típusok
    - #### Újrahasználható nézetek
      Olyan nézetek, amelyek valamilyen célra szolgálnak és konnyen újra lehet használni őket, azonos de másra, ilyen a listás és a lépéses nézet.
      - #### ListView
        Listás nézet, amely felsorolja vertikálisan a megadott elemeket. Ezt a prefabet nem szabad módosítani, használatához le kell másolni.
        - #### Placed Tutorial Objects View
          Listás nézetet használó oldal, amely felsorolja a tutorialban lerakott Tutorial objektumokat.
        - #### Tutorial List View
          Listás nézetet használó oldal, amely felsorolja a felhőben és lokálisan elérhető tutorialokat.
        - #### Tutorial Object Prefabs View
          Listás nézetet használó oldal, amely szerkeztő módban felsorolja a lerakható objektumokat.
        - #### Tutorial Tasks View
          Listás nézetet használó oldal, amely  szerkeztő módban felsorolja a tutorialban létrehozott taskokat.
          
        A listás nézeteknél meg kell adni a sorok felépítését egy előre elkészített prefabbel.
        - #### IH Placed Tutorial Object View
          Lerakott tutorial objektumok listázásához megadja, hogy egy sor hogyan épüljön fel. A sor elején kiírásra kerül az objektum neve, mellette pedig megjelenik egy gomb, amelyet megnyomva az objektum szerkesztő oldalra navigál.
        - #### IH Tutorial Row
          Az elérhető tutorialok listázásához megadja, hogy egy sor hogyan épüljön fel. A sor elején kiírásra kerül az tutorial neve, illetve egy ikon, amely jelzi, hogy a tutorialnak még csak lokális mentése létezik (felhőbe nincs feltöltve). Mellette két gomb közül az egyik jelenik meg, attól függően, hogy a tutorial le van-e töltve: letöltés gomb, vagy részletes nézet gomb.
        - #### IH Tutorial Object Prefab Row
          A lerakható objektumok listázásához megadja, hogy egy sor hogyan épüljön fel. A sor elején kiírásra kerül az objektum neve, mellette pedig megjelenik egy gomb, amelyet megnyomva az objektum lerakásra kerül a jelenetbe.
        - #### IH Tutorial Task Row
          A létrehozott taskok listázásához megadja, hogy egy sor hogyan épüljön fel. A sor elején kiírásra kerül a task neve, mellette pedig egy fel és le gomb. Ezekkel változtatni lehet a taskok sorrendjét. Ezektől jobbra még található egy task szerkesztő oldal megnyitás gomb.
      - #### ListView
        Lépéses nézet, amely előre-hátra lépkedve teszi lehetővé a hozzá csatolt elemek bejárását. Ezt a prefabet nem szabad módosítani, használatához le kell másolni.
        - #### Play Mode Tutorials View
          Lépéses nézetet használó oldal, amely felsorolja a tutorialban teljesítendő feladatokat. Egyszerre mindig csak egy adott tutorial task részleteit jeleníti meg: név és leírás. Emellett ha játék módban ez az éppen aktív feladat, akkor középen megjelenik egy "Done" gomb is, amely megnyomhatóvá változik, ha teljesültek a feladat követelményei. Továbbá az már elkészült taskok is egy ikonnal vannak jelezve. A felhasználó az ablak alján található gombokkal tud a feladatokon lépkedni.
    - #### Egyedi ablakok
      További egyedi ablakok.
      - #### Tutorial Detail View
        Az InfoHub egyik központi oldala. A felhasználó itt tud létrehozni új tutorialt, illetve szerkeszteni annak címét és leírását. Ha az oldal már egy létrehozott tutorialt dolgoz fel további akciógombokat is megjeleníthet. Továbbá ezen gombok megjelenítése jelenettől is függő.
      - #### Tutorial Object Detail View
        Ezen az oldalon szerkeszthető egy már lerakott objektum konfigurációja. Megadható a neve, a címkéje, illetve egyébb beállításai.
      - #### Tutorial Play Mode View
        Ezen az oldalon egy elindított tutorial legfontosabb adatai találhatóak, mint például: cím, leírás, taszkok száma, stb.
      - #### Tutorial Task Detail View
        Ezen az oldalon szerkeszthető egy már létrehozott task konfigurációja. Megadható a neve, leírása, a címkéje, illetve egyébb beállításai.

  - #### Switch View Button
    Egy gomb komponens. Felparaméterezhető egy View-val, amelyet a komponens gombnyomásra betölt.

  - #### Custom Input Field
    Az ablakokon megjelenített bemeneti mezők ezt a komponenst használják. Segítségével belekattintásra egy virtuális billentyűzet jelenik meg.

### Szkriptek
  - #### InfoHub.cs
    Az ***Info Hub*** eszköz irányításáért felel. Felelőssége az ablakok kezelése:
    hívások továbbítása a ViewHandler felé.

  - #### ObservableList.cs
    Egy generikus osztály, amely a List osztályból származik le. Kiegészítésként rendelkezik egy Changed eventtel, amely a legtöbb módosítás esetén (pl: Add, Remove) kiváltódik, így értesítve a feliratkozottakat.

  - #### ObservableValue.cs
    Egy generikus osztály, amely eltárol egy T értéket, illetve rendelkezik egy Changed eventtel. Ezentúl rendelkezik egy C# property-vel is, amely set-eléskor, ha változott az érték, kiváltja a Changed eventet, így értesíti a feliratkozottakat a változásról.

  - #### InfoHubMenu.cs
    Az InfoHubhoz tartozó menüpanelért felel. Létrejöttekor a megadott View prefabekhez egyenként létrehoz egy SwitchViewButton-t, amelyet felparaméterez a megadott View típussal.

  - #### InfoHubView.cs
    Az InfoHubon megjelenő összes ablak absztrakt ősosztálya. Több fontos életciklus fügvénnyel is rendelkezik
    - BuildView függvényében megadható az ablak felépítése. A felületen megjelenített IHViewElement adatok itt kerülnek a View számára átadásra.
    - InitListeners függvényben fel lehet iratkozni különböző eseményekre.
    - DisposeListeners függvényében megszüntethetőek a feliratkozások. Automatikusan lefut az ablak törlésekor.

  - #### InfoHubViewHandler.cs
    A megjelenített ablakok váltásáért és azok életciklus függvényeinek kezeléséért felelős. A SetView függvényét meghívva lehet megjeleníteni egy paraméterként megadott ablakot. Elsőként DestroyView függvénnyel törlésre kerül a jelenleg megjelenített ablak, majd létrehozásra kerül a betölteni kívánt. Létrehozás után az újonnan betöltött ablakon meghívásra kerül a BuildView és az InitListeners függvény. További felelőssége, hogy InfoHubonként mindig egyszerre csak egy  virtuális billentyűzet lehessen aktív.
    
  - #### IHListView.cs
    A listás nézet osztálya. Az ablak felépítésekor a paraméterként kapott IHViewElementek alapján létrehozza a sorokat a megadott IHListViewRow prefab segítségével, majd minden soron meghívja a BuildRow függvényt.

  - #### IHListViewRow.cs
    A listás nézethez tartozó sorok absztrakt főosztálya. Fő függvénye a BuildRow, amelyben a paraméterként kapott IHViewElement alapján felépíti a nézet egy sorát.
    Illetve megadja a listanézetnek, hogy milyen elemeket jelenítsen meg.
    
  - #### IHPlacedTutorialObjectRow.cs
    Lerakott tutorial objektumok listázásához megadja, hogy egy sor hogyan épüljön fel. Az ObjectManagerben számon tartott lerakott objektumok kerülnek minden sorba (IHTutorialObject-ek).

  - #### IHTutorialRow.cs
    Az elérhető tutorialok listázásához megadja, hogy egy sor hogyan épüljön fel. A HTTP klienstől lekéri az összes tutorialt és ezek kerülnek minden sorba (IHTutorialList-ek). A letöltés és részletes nézeg gomb megjelenítése attól függ, hogy letöltött tutorialt kezel-e az adott sor. A letöltés gomb megnyomására a HTTP kliensen keresztül ID alapján letöltésre kerül a tutorial, majd újraépítésre kerül a sor.

  - #### IHTutorialObjectPrefabRow.cs
    A lerakható objektumok listázásához megadja, hogy egy sor hogyan épüljön fel. Az ObjectManagerben számon tartott lerakható objektum prefabek kerülnek minden sorba (IHTutorialObject-ek). A lerakás gomb megnyomására a játékos kamerája elé kerül az objektum.

  - #### IHTutorialTaskRow.cs
    A létrehozott taskok listázásához megadja, hogy egy sor hogyan épüljön fel. A TutorialEditorManagerben számon tartott taskok kerülnek minden sorba (IHTask-ok). A fel és le gombok nyomására a TutorialEditorManager listájában kerülnek módosításra a taskok sorrendje.

  - #### IHTutorialTasksView.cs
    A játékmódban teljesítendő taskok lépéses ablak felépítését adja meg. Rendelkezik egy BuildStep függvénnyel, amely a jelenlegi oldalhoz tartozó task adatait jeleníti meg. Az előre hátra gombok megnyomására pedig a Step függvénye hívódik meg, amely változtatja a megfelelő irányba a jelenleg kiválasztott task indexét. Az oldal feliratkozik a TutorialPlayModeManager isCurrentTaskCompleted ObservableValue eseményére, amely akkor változik, ha a Task teljesítve lett, vagy elrontva. A változás hatására az oldal újraépül.

  - #### Custom Views
    A többi ablak is az InfoHubView ősosztályból került leszármaztatásra, de felépítésül többnyire egyedi. Létrehozásukhoz azonban az előzőleg már felsorolt komponenseket használtuk: ObservableValue és ObservableList eseményeire feliratkozás, SwitchViewButton komponens, HTTP kliens irányába függvényhívás.

    - #### IHInteractiveObjectDetailView.cs
    - #### IHTaskDetailView.cs
    - #### IHTutorialDetailView.cs
    - #### IHTutorialPlayModeView.cs

  - #### InfoHubGrabHandler.cs
    Azért felel, hogy az ***InfoHub*** megfogásakor megjelenítse a UI felületét, de csak akkor, ha nem egy socket fogta meg.

  - #### SocketRespawner.cs
    Ez egy általános célú szkript, amely objektumok automatikus létrehozására szolgál. Egy megadott prefab alapján új példányt hoz létre, valahányszor az aktuális példány eltávolításra kerül. Beállítható, hogy mekkora távolságra kell kerülnie a meglévő példánynak, vagy mennyi időnek kell eltelnie az elvétel után az új példány létrehozásához. A socket meg is fogja az objektumot, tehát ha egy olyan prefab van megadva, ami akciót hajt végre megfogásra, akkor arra külön figyelni kell.

## HTTPService.cs
Egy Singleton mintát megvalósító szolgáltatásosztály, amely a tutorialok kezeléséért felel. Feladata a tutorialok lokális mentése és betöltése, a JSON és ZIP alapú fájlkezelés, valamint a lokális és felhőben elérhető tutorialok összehangolása. Kezeli a tutorialok listázását, letöltött állapotuk nyilvántartását, illetve a csak lokálisan létező tutorialok felismerését is.
Azokon a pontokon, ahol jelenleg fájlalapú működés található (Backend API megjelöléssel), a későbbiekben egyszerűen integrálható valódi backend API-hívás, például tutorialok lekérésére, feltöltésére vagy frissítésére.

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