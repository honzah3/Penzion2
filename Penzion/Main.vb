Module Main

    ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
    ' Úprava   DataPenzionDataSet.Designer.vb
    ''''''''''''''''''''''''''''''''''''''''''
    ' Me._connection.ConnectionString = con
    ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''

    Public NazevProgramu As String = "Penzion"
    Public NazevDatabaze As String = "DataPenzion.accdb"
    Public strSettings As String = "Settings.txt"

    Public TypPisma As String = "Microsoft Sans Serif"            '  typ písma
    Public strPismo As Single = 0                           ' velikost písma

    Public VerzeOld As String = ""
    Public VerzeAkt As String = ""

    'Public OpakAPP As Integer                    ' příznak, zda je spuštěn program opakovaně

    Public PracovniAdresar As String        ' cesta k adresáři projektu v C:\ProgramData
    Public PracovniDatabaze As String       ' celá cesta k databázi v C:\ProgramData

    Public HlavniAdresar As String         ' cesta k adresáři projektu v Disk Google G
    Public HlavniDatabaze As String        ' celá cesta k databázi v Disk Google G

    Public SaveTrue As Boolean = False      ' příznak, zda se podařilo uložení dat do databáze

    Public mdbCesta As String      ' cesta k souboru DataPenzion.accdb

    Public PracovniAdresarHelp As String         ' cesta k souborům Help v adresáři C:/ProgramData
    Public HlavniAdresarHelp As String         ' cesta k souborům Help v adresáři Dropbox

    Public AdresarZaloha As String
    Public strJmenoZaloha As String

    Public CopyFromDiskG As Boolean = False     ' určuje, zda se podařilo zkopírovat datový soubor z úložiště Disk Google G do adresáře ProgramData
    Public CopyToDiskG As Boolean = False        ' určuje, zda se podařilo zkopírovat datový soubor z adresáře ProgramData do úložiště Disk Google G

    Public con As String                               ' připojovací řetězec databáze 

    Public DruhPisma As String = "Microsoft Sans Serif"                     ' druh písma pro tisk
    Public VelikostPisma As Integer = 10                      ' velikost písma pro tisk

    Public strLogin As String                          ' Login uživatele
    Public admLite As Boolean                          ' odlehčená verze programu

    ' Administrace
    Public admAdministrace As Boolean                  ' přístupová práva
    Public admZakaznik As Integer
    Public admObjednavka As Integer
    Public admSluzby As Integer
    Public admCiselniky As Integer
    Public admCeniky As Integer
    Public admIdentifikace As Integer
    Public admZalohovani As Integer
    Public admPrepinace As Integer
    Public admLogy As Integer
    Public admKontrolaDatProUbytKnihu As Integer
    Public admVyberProStatVykaz As Integer
    Public admTrzby As Integer
    Public admKontrolaDatCelkova As Integer

    ' Zálohování
    Public prgLastBackupFile As String                ' jméno souboru poslední zálohy
    Public prgLastBackupDate As String                ' datum pořízení poslední zálohy

    ' Zákazník
    Public strPrijmeniNove As String
    Public strNovyZakaznik As Boolean = False         ' rozlišuje, zda se jedná o nový záznam Zákazníka
    Public strNovaObjednavka As Boolean = False       ' rozlišuje, zda se jedná o nový záznam Objednávky
    Public strNovaObsazenost As Boolean = False       ' rozlišuje, zda se jedná o nový záznam Obsazenost
    Public strNovaPlatba As Boolean = False           ' rozlišuje, zda se jedná o nový záznam Platba

    Public strID_Zakaznik As Integer                  ' pracovní ID zákazníka
    Public strID_NewZakaznik As Integer               ' pracovní ID nového zákazníka
    Public strID_Objednavka As Integer                ' pracovní ID objednávky
    Public strID_Log As Integer                       ' pracovní ID Logu pro vyhledání záznamu
    Public strID_ProtokolZmen As Integer              ' pracovní ID řádku v protokolu změn
    Public strID_ZakaznikOld As Integer               ' pracovní ID zákazníka  pro Hledání zákazníků
    Public strID_ObjednavkaOld As Integer             ' pomocné ID objednávky
    Public strVarovani As Boolean = False
    Public strCloseToPrehled As Boolean = True        ' Po Close se otevře okno PrehledObjednavek

    ' Poznámka
    Public strPoznamka As String                      ' pomocný záznam řetězce Poznámky
    Public strPocetZadaniHesla As Integer = 0         ' počítání špatného zadání hesla
    Public strPoznamkaClose As String                 ' pomocná proměnná řídí uzavírání Poznámky

    ' DGV
    Public strRadek As Integer                        ' číslo řádku v DGV
    Public strRadekPrehled As Integer
    Public strRadekObsazenost As Integer
    Public strRadekObjednavka As Integer
    Public strRadekPlatba As Integer
    Public strRadekAdministrace As Integer
    Public strRadekUbytovaciKniha As Integer
    Public strRadekKontrolaDat As Integer
    Public strRadekLogy As Integer
    Public strRadekProtokolZmen As Integer
    Public strRadekStatistickyVykaz As Integer
    Public strRadekCenik As Integer
    Public strSloupecCenik As Integer
    'Public strRadekOld As Integer
    'Public strRadekPrehledOld As Integer
    Public strSloupec As Integer                      ' číslo sloupce v DGV

    Public boolFormExitShow As Boolean = True

    Public strKontrolaRadek As Integer = -1           ' číslo řádku, ve kterém se kontroluje zda je položka číslo (Integer)
    Public strPokoj As Integer                        ' ID pokoje v DGV
    'Public strEnter As Boolean                        ' testuje zda byla naposledy stisknuta klávesa ENTER
    Public strZakaznik As String                      ' příjmení a jméno zákazníka
    Public strDelete As Boolean                       ' příznak, zda je vymazáván aktuální záznam v tbl Zakaznik
    Public strJmenoZakaznika As String = ""           ' pracovní jméno zákazníka
    Public strStorno As Boolean = False                 ' příznak zda bylo stisknuto Storno

    Public strObj As String                            ' ID objednávky pro logování
    Public strZak As String                            ' ID zákazníka pro logování
    Public strOld As String                           ' původní záznam pro logování
    Public strNew As String                           ' nový záznam pro logování
    Public strJmenoLog As String                      ' jméno pro logování

    Public strOldEnter As String                      ' původní záznam v položce

    Public strPravoAdmina As Boolean                  ' pracovní ukládání proměnné boolean

    'Public strBackKod As String = "A"                 ' pomocná proměnná pro řízení návratů
    'Public strBackKodArc As String = "A"              ' pomocná proměnná pro ukládání strBackKod
    'Public strBackKodZmena As Boolean = False         ' pomocná proměnná povoluje změnu v strBackKod

    ' Ceníky
    Public strPlatneCeniky As Boolean = False         ' pomocná proměnná pro zaznamenání, zda výpočet probíhal podle platných ceníků
    Public strJednotnaCena As Boolean = False         ' pomocná proměnná pro zaznamenání, zda výpočet probíhal podle jednotné ceny
    Public strCenaZaDum As Boolean = False            ' pomocná proměnná pro zaznamenání, zda výpočet probíhal podle celkové ceny za dům  
    Public strZaplaceno As Boolean = False            ' pomocná proměnná pro zaznamenání, zda bylo zaplaceno
    Public strPlatbaCelkem As Double = 0
    Public strZruseno As Boolean                      ' pomocná proměnná pro zaznamenání, zda byla objednávka zrušena
    Public strZbyvaDoplatitOld As Double = 0
    Public strZbyvaDoplatit As Double = 0

    Public strID_Ceniku As Integer = 0
    Public strCenikyVyber As Boolean = False

    ' Výpočet poplatku za pobyt
    Public strPocetDospeli As Integer = 0
    Public strPocetNoci As Integer = 0
    Public strPoplatekZaOsobu As Integer = 0
    Public strPoplatekCelkem As Integer = 0


    ' Kontrola obsazení pokojů
    Public strKontrolaObsazenostiPokoju As Boolean = False      ' pomocná proměnná určuje odkud se spouští ModuleKontrola.vb 
    Public strKontrolaObsazenostiPokojuVysledek As Integer = 1  ' pomocná proměnná určuje výsledek kontroly obsazenosti pokojů
    Public strPrehledTrzebNadpis As String = ""                 ' obsahuje část nadpisu pro přehled tržeb
    Public strVysledekKontrolyUbytovani As Integer = 1          ' výsledek kontroly ubytování v pokojích procedurou subKontrolaPoctuUbytovanych
    Public strStringChybaUbytovani As String = ""               ' chybový řetězec pro hlášení Výsledku kontroly ubytování 
    Public strPokojeClosed As String = ""                       ' pomocná proměnná pro uzavření form Pokoje
    Public strUklidDatum As Date                                ' počáteční datum pro úklid
    Public strVyberBudovy As Integer = 123                       ' výběr budovy pro kontrolu a plán úklidu
    Public strVybraneObjednavky As Boolean = True               ' značí zda jsou ve zvoleném termínu nějaké vybrané objednávky

    Public DOd As Date                                          ' pomocná proměnná Datum Od
    Public DDo As Date                                          ' pomocná proměnná Datum Do

    Public datVybObjedOd As Date = Format(datVybObjedOd, "d")            ' pomocná proměnná Datum Od pro výběr objednávek
    Public datVybObjedDo As Date = Format(datVybObjedDo, "d")            ' pomocná proměnná Datum Do pro výběr objednávek
    Public datObsPokOd As Date = Format(datObsPokOd, "d")                ' pomocná proměnná Datum Od pro kontrolu obsazení pokojů
    Public datObsPokDo As Date = Format(datObsPokDo, "d")                ' pomocná proměnná Datum Do pro kontrolu obsazení pokojů
    Public datKontrDatOd As Date = Format(datKontrDatOd, "d")            ' pomocná proměnná Datum Od pro kontrolu dat
    Public datKontrDatDo As Date = Format(datKontrDatDo, "d")            ' pomocná proměnná Datum Do pro kontrolu dat
    Public datTrzbyOd As Date = Format(datTrzbyOd, "d")                  ' pomocná proměnná Datum Od pro výpočet tržeb
    Public datTrzbyDo As Date = Format(datTrzbyDo, "d")                  ' pomocná proměnná Datum Do pro výpočet tržeb
    Public datZdrojObjOd As Date = Format(datZdrojObjOd, "d")            ' pomocná proměnná Datum Od pro statistiku zdroje objednávek
    Public datZdrojObjDo As Date = Format(datZdrojObjDo, "d")            ' pomocná proměnná Datum Do pro statistiku zdroje objednávek

    Public datUbytKnihaOd As Date = Format(datUbytKnihaOd, "d")            ' pomocná proměnná Datum Od pro tisk Ubytovací knihy
    Public datUbytKnihaDo As Date = Format(datUbytKnihaDo, "d")            ' pomocná proměnná Datum Do pro tisk Ubytovací knihy

    Public PrintPoplatek As Integer = 0                       ' nastaví tisk přehledu Poplatku buď z Ubytovací knihy nebo Z kontrola dat pro Ubytovací knihu

    ' Statistický výkaz
    Public datStatVykazOdeslani As Date = Format(datStatVykazOdeslani, "d")  ' datum odeslání posledního Statistického výkazu

    Public strMonth_1 As Integer                     ' první měsíc čtvrtletí statistckého výkazu
    Public strMonth_2 As Integer                     ' druhý měsíc čtvrtletí statistckého výkazu
    Public strMonth_3 As Integer                     ' třetí měsíc čtvrtletí statistckého výkazu
    Public strMonth As Integer                       ' měsíc statistckého výkazu
    Public strRokStat As Integer                     ' rok statistckého výkazu
    Public MonthOd As Date                      ' první den měsíce
    Public MonthDo As Date                      ' poslední den měsíce

    'Public boDateChange As Boolean = False           ' pomocná proměnná řídí zda se Datum Do změní podle Datum Od

    Public prg2 As String = "YYYYY"                  ' rezerva v souboru Settings.txt
    Public prg3 As String = "XXXXX"
    Public prg4 As String = "WWWWW"

    ' Přepínače
    Public strZobrazeniKontrolaPozadavkuZavazne As String = "NE"     ' řídí provedení kontroly požadavku na potvrzení Závazného ubytování
    Public strZobrazeniOkna As Integer = 1                          ' zajistí, aby se okno pro potvrzení závazné objednávky otevřelo jen jednou při startu programu
    Public strProjednanoSLiborem As String = "ANO"
    Public KontrolaDuplicitySpusteni As String = "ANO"                     ' neobsazená položka v Přepínače
    Public strNavratovyKod As String = "NE"                         ' zobrazení zprávy návratového kódu
    Public strProtokolNK As String = "NE"                           ' vytvoření protokolu kontroly návratového kódu
    Public strMessageObsazeniPokoju As String = "NE"                ' zpráva o obsazení pokojů
    Public strCenaZaDumBarva As String = "ANO"                       ' podbarvit v Přehled objednávek záznamy s Cena Za Dům
    Public strAdresyMailKopie As String = "ANO"                      ' zobrazit v mailech adresy pro odeslání kopií 
    Public strRok As Integer                                        ' rok od kterého se porovnává UK a Zak

    ' Přepínání pohledu na Přehled objednávek
    Public strFilterObjednavek As String = ""
    Public strFilterObjednavekOld As String = ""


    ' Proměnné pro Filter Přehledu objednávek podle datumů
    Public boolUbyt As Boolean = True
    Public boolRest As Boolean = True
    Public boolZruseno As Boolean = True
    Public boolBudova1 As Boolean = True
    Public boolBudova2 As Boolean = True
    Public boolBudova3 As Boolean = True

    Public strOpenObj_Obs As Boolean = False         ' pomocná proměnná určuje, zda se při FormClose otevře Objednávka
    Public strOpenObj_Pla As Boolean = False         ' pomocná proměnná určuje, zda se při FormClose otevře Objednávka

    Public strOpenPla_JedCen As Boolean = False      ' pomocná proměnná určuje, zda se při FormClose otevře Jednotná cena

    Public strOpenObs_Pla As Boolean = False         ' pomocná proměnná určuje, zda se při FormClose otevře Obsazenost

    'Public strChybaObsazenost As Boolean = False    ' pomocná proměnná určuje, zda vznikla chyba při výpočtu souběžně obsazených pokojů

    Public strPrijmeniVyber As String = ""          ' pomocná proměnná pro výběr záznamů z ubytovací knihy
    Public strJmenoVyber As String = ""             ' pomocná proměnná pro výběr záznamů z ubytovací knihy
    Public strRadekVyber As Integer = 0             ' pomocná proměnná pro výběr záznamů z ubytovací knihy
    Public strPocetSmazanychZaznamu As Integer = 0 ' počet smazaných záznamů při kontrole UK

    Public strEnd As Boolean                         ' pomocná proměnná určuje, zda je Konec programu
    Public strCalendarAutoOrMan As Boolean = False   ' pomocná proměnná určuje, zda je výstup do kalendáře generován automaticky nebo manuálně
    Public strPrirustkovyCalendar As Boolean         ' pomocná proměnná určuje, zda je generován přírůstkový výstup do kalendáře
    Public strZmenaDat As Boolean = False            ' pomocná proměnná určuje, zda došlo ke změně dat nebo se data jenom prohlížela
    Public strCestaSlozkaCalendarSouhrnny As String  ' celá cesta k ukládání souboru .ics
    Public strNazevSlozkyProKalendar As String       ' název cílové složky pro kalendář
    Public strSlozkaUser As String                   ' složka uživatele

    Public strKontrolaDatProvedena As Boolean = False      ' pomocná proměnná určuje, zda byl proveden výpočet kontroly dat
    Public strVysledekKontrolyDat As Boolean         ' pomocná proměnná udává výsledek kontroly dat
    Public strOpakovaniKontrolyDat As Boolean = False        ' opakování kontroly dat
    Public strRezimOpravyChybKontrolyDat As Boolean = False      ' probíhá režim opravy chyb 

    Public strCenySDPH As Boolean = True              ' určuje zda v Ceníky jsou ceny s DPH
    Public strOtevreniCeniku As String = "Vse"       ' určuje, jak otevřít pohled do ceníku

    ' Ubytovací kniha
    Public strUbytovaciKapacita As Boolean = False      ' Určuje zda je otevřen Form Ubytovací kapacita
    Public strProvozovna As Integer                  ' určuje provozovnu pro zpracování ubytovací knihy
    Public strVyber As Integer = 0                      ' určuje výběr záznamů pro zpracování ubytovací knihy ve volbě Výběr v UbytovaciKnihaNastaveni
    Public bolVyber As Boolean                          ' určuje výběr záznamů pro zpracování ubytovací knihy podle položky v Objednávka
    Public strUKVyplneni As Boolean = False         ' pomocná proměnná ukazuje, že proběhlo automatické vyplnění ubytovací knihy

    Public strPrintSestava As String                 ' určuje jaká sestava se bude tisknout

    Public config() As String                        ' pole pro načtení dat z textového souboru Settings.txt

    Public strTest As Integer = 0                    ' pomocná proměnná

    ' Zdrojový a cílový adresář zálohování projektu
    Public strProjectSource As String = ""
    Public strProjectDestination As String = ""

    ' MAIL
    Public strEmailKomu As String = "0"               ' emailová adresa Zákazníka (adresáta)
    Public strPredmet As String = ""                  ' text mailu Předmět
    Public strTextPotvrzeni1 As String = ""
    Public strTextPotvrzeni2 As String = ""
    Public strTextZruseni As String = ""
    Public strSMTP As String = ""
    Public strPort As Integer = 0
    Public strMailLogin As String = ""
    Public strMailPassword As String = ""
    Public strCisloMailu As String = 0
    Public strID_Mailu As Integer = 0
    Public strOd As String = ""
    Public strOdJmeno As String = ""
    Public strSMTP_ID As Integer = 0

    Public strZkontrolovanoUK As Integer = 0        ' Počet záznamů zkontrolovaných v Ubytovací knoze při porovnání se Zákazníky
    'Public bolUKKontrolaBudovy As Boolean = False   ' Povolí nebo zakáže Kontrolu budovy v UK

    Public intVyberBudovu As Integer = 0

    Public strPrepocetTrzebButton As Boolean = False        ' určuje, zda byl přepočet tržeb vyvolán tlačítkem nebo pouze při otevření okna Tržby

    Public strTextNadpisu As String = ""            ' text nadpisu při výběru objednávek podle datumů

    'Public Function VratCestuSlozkyHelp()

    '    'Dim slozkaMdbSouboru As String = System.IO.Path.GetDirectoryName(mdbCesta)
    '    'Return System.IO.Path.Combine(slozkaMdbSouboru, "Help")
    '    Return PracovniAdresarHelp

    'End Function

End Module

