*** Settings ***
Library    Process
Library    OperatingSystem

Test Setup    Valmistele testiymparisto

*** Variables ***
${TEST_ROOT}    ${OUTPUT DIR}${/}lue-test-run
${APP_DIR}      ${TEST_ROOT}${/}src${/}bin${/}Debug${/}net11.0
${DATA_DIR}     ${TEST_ROOT}${/}data
${DATA_FILE}    ${DATA_DIR}${/}lahteet.txt
${SOURCE_APP_DIR}    ${CURDIR}${/}..${/}..${/}src${/}bin${/}Debug${/}net11.0

*** Test Cases ***
Lahteiden lukeminen tulostaa lahteet
    ${syote}=    Set Variable
    ...    L${\n}${\n}${\n}${\n}

    ${tulos}=    Run Process
    ...    dotnet
    ...    ${DLL}
    ...    stdin=${syote}
    ...    cwd=${APP_DIR}

    Should Be Equal As Integers    ${tulos.rc}    0
    Should Contain    ${tulos.stdout}    Clean Code
    Should Contain    ${tulos.stdout}    No Silver Bullet
    Should Contain    ${tulos.stdout}    Refactoring

Putkimerkit eivat nay tulosteessa
    ${syote}=    Set Variable
    ...    L${\n}${\n}${\n}${\n}

    ${tulos}=    Run Process
    ...    dotnet
    ...    ${DLL}
    ...    stdin=${syote}
    ...    cwd=${APP_DIR}

    Should Be Equal As Integers    ${tulos.rc}    0
    Should Not Contain    ${tulos.stdout}    |

Hakusanalla suodattaminen onnistuu
    ${syote}=    Set Variable
    ...    L${\n}Refactoring${\n}${\n}${\n}

    ${tulos}=    Run Process
    ...    dotnet
    ...    ${DLL}
    ...    stdin=${syote}
    ...    cwd=${APP_DIR}

    Should Be Equal As Integers    ${tulos.rc}    0
    Should Contain    ${tulos.stdout}    Refactoring
    Should Not Contain    ${tulos.stdout}    Clean Code

Tyypilla suodattaminen onnistuu
    ${syote}=    Set Variable
    ...    L${\n}${\n}Kirja${\n}${\n}

    ${tulos}=    Run Process
    ...    dotnet
    ...    ${DLL}
    ...    stdin=${syote}
    ...    cwd=${APP_DIR}

    Should Be Equal As Integers    ${tulos.rc}    0
    Should Contain    ${tulos.stdout}    Clean Code
    Should Contain    ${tulos.stdout}    Refactoring
    Should Not Contain    ${tulos.stdout}    No Silver Bullet

Vuosirajalla suodattaminen onnistuu
    ${syote}=    Set Variable
    ...    L${\n}${\n}${\n}2000${\n}

    ${tulos}=    Run Process
    ...    dotnet
    ...    ${DLL}
    ...    stdin=${syote}
    ...    cwd=${APP_DIR}

    Should Be Equal As Integers    ${tulos.rc}    0
    Should Contain    ${tulos.stdout}    Clean Code
    Should Contain    ${tulos.stdout}    C# opas
    Should Not Contain    ${tulos.stdout}    No Silver Bullet
    Should Not Contain    ${tulos.stdout}    Refactoring

Lahteet jarjestyvat tekijan sukunimen mukaan
    ${syote}=    Set Variable
    ...    L${\n}${\n}${\n}${\n}

    ${tulos}=    Run Process
    ...    dotnet
    ...    ${DLL}
    ...    stdin=${syote}
    ...    cwd=${APP_DIR}

    Should Be Equal As Integers    ${tulos.rc}    0

    ${eka}=    Evaluate    $tulos.stdout.index("Liisa Aalto")
    ${toka}=    Evaluate    $tulos.stdout.index("Frederick Brooks")
    ${kolmas}=    Evaluate    $tulos.stdout.index("Martin Fowler")
    ${neljas}=    Evaluate    $tulos.stdout.index("Robert Martin")

    Should Be True    ${eka} < ${toka}
    Should Be True    ${toka} < ${kolmas}
    Should Be True    ${kolmas} < ${neljas}

Hakuehdoilla ei loydy tuloksia
    ${syote}=    Set Variable
    ...    L${\n}TallaistaLahdettaEiOle${\n}${\n}${\n}

    ${tulos}=    Run Process
    ...    dotnet
    ...    ${DLL}
    ...    stdin=${syote}
    ...    cwd=${APP_DIR}

    Should Be Equal As Integers    ${tulos.rc}    0
    Should Contain    ${tulos.stdout}    Tiedosto on tyhjä tai hakuehdoilla ei löytynyt yhtäkään lähdettä

Hakusanalla tagin perusteella hakeminen onnistuu
    ${syote}=    Set Variable
    ...    L${\n}ohjelmointi${\n}${\n}${\n}

    ${tulos}=    Run Process
    ...    dotnet
    ...    ${DLL}
    ...    stdin=${syote}
    ...    cwd=${APP_DIR}

    Should Be Equal As Integers    ${tulos.rc}    0
    Should Contain    ${tulos.stdout}    Clean Code
    Should Contain    ${tulos.stdout}    Refactoring
    Should Not Contain    ${tulos.stdout}    No Silver Bullet
    Should Not Contain    ${tulos.stdout}    C# opas

*** Keywords ***
Valmistele testiymparisto
    ${source_dll}=    Normalize Path
    ...    ${SOURCE_APP_DIR}${/}miniproji.dll
    File Should Exist    ${source_dll}

    Create Directory    ${APP_DIR}
    Copy Files    ${SOURCE_APP_DIR}${/}*    ${APP_DIR}
    Create Directory    ${DATA_DIR}

    ${dll}=    Normalize Path    ${APP_DIR}${/}miniproji.dll
    Set Suite Variable    ${DLL}    ${dll}
    File Should Exist    ${DLL}

    ${olemassa}=    Run Keyword And Return Status
    ...    File Should Exist    ${DATA_FILE}

    IF    ${olemassa}
        Remove File    ${DATA_FILE}
    END

    Create File    ${DATA_FILE}
    ...    1|Kirja|Clean Code|Robert Martin|2008|#ohjelmointi${\n}2|Artikkeli|No Silver Bullet|Frederick Brooks|1986|#ohjelmistokehitys${\n}3|Kirja|Refactoring|Martin Fowler|1999|#ohjelmointi${\n}4|Verkkosivu|C# opas|Liisa Aalto|2022|#csharp${\n}