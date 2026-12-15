
*** Settings ***
Library    Process
Library    OperatingSystem

Test Setup    Valmistele testiymparisto

*** Variables ***
${TEST_ROOT}    ${OUTPUT DIR}${/}robot-test-run
${APP_DIR}      ${TEST_ROOT}${/}src${/}bin${/}Debug${/}net11.0
${DATA_DIR}     ${TEST_ROOT}${/}data
${DATA_FILE}    ${DATA_DIR}${/}lahteet.txt
${SOURCE_APP_DIR}    ${CURDIR}${/}..${/}..${/}src${/}bin${/}Debug${/}net11.0

*** Test Cases ***
Lahteen nimen muuttaminen onnistuu
    ${syote}=    Set Variable
    ...    M${\n}1${\n}${\n}Uusi nimi${\n}${\n}${\n}

    ${tulos}=    Run Process
    ...    dotnet
    ...    ${DLL}
    ...    stdin=${syote}
    ...    cwd=${APP_DIR}

    Should Be Equal As Integers    ${tulos.rc}    0
    Should Contain    ${tulos.stdout}    Lähde päivitetty.

    ${sisalto}=    Get File    ${DATA_FILE}
    Should Contain    ${sisalto}    1|Kirja|Uusi nimi|Vanha tekija|2020

Tyhjat kentat sailyttavat vanhat tiedot
    ${syote}=    Set Variable
    ...    M${\n}1${\n}${\n}${\n}${\n}${\n}

    ${tulos}=    Run Process
    ...    dotnet
    ...    ${DLL}
    ...    stdin=${syote}
    ...    cwd=${APP_DIR}

    Should Be Equal As Integers    ${tulos.rc}    0

    ${sisalto}=    Get File    ${DATA_FILE}
    Should Contain    ${sisalto}    1|Kirja|Vanha kirja|Vanha tekija|2020

Virheellinen ID ei muuta lahdetta
    ${syote}=    Set Variable
    ...    M${\n}999${\n}

    ${tulos}=    Run Process
    ...    dotnet
    ...    ${DLL}
    ...    stdin=${syote}
    ...    cwd=${APP_DIR}

    Should Be Equal As Integers    ${tulos.rc}    0
    Should Contain    ${tulos.stdout}    Annettua ID:tä ei löytynyt.

    ${sisalto}=    Get File    ${DATA_FILE}
    Should Contain    ${sisalto}    1|Kirja|Vanha kirja|Vanha tekija|2020

Lahteen tyypin tekijan ja vuoden muuttaminen onnistuu
    ${syote}=    Set Variable
    ...    M${\n}1${\n}Artikkeli${\n}${\n}Uusi tekija${\n}2024${\n}

    ${tulos}=    Run Process
    ...    dotnet
    ...    ${DLL}
    ...    stdin=${syote}
    ...    cwd=${APP_DIR}

    Should Be Equal As Integers    ${tulos.rc}    0
    Should Contain    ${tulos.stdout}    Lähde päivitetty.

    ${sisalto}=    Get File    ${DATA_FILE}
    Should Contain    ${sisalto}    1|Artikkeli|Vanha kirja|Uusi tekija|2024

*** Keywords ***
Valmistele testiymparisto
    ${source_dll}=    Normalize Path
    ...    ${SOURCE_APP_DIR}${/}miniproji.dll
    File Should Exist    ${source_dll}

    Remove Directory    ${TEST_ROOT}    recursive
    Create Directory    ${APP_DIR}
    Copy Files    ${SOURCE_APP_DIR}${/}*    ${APP_DIR}
    Create Directory    ${DATA_DIR}

    ${dll}=    Normalize Path    ${APP_DIR}${/}miniproji.dll
    Set Suite Variable    ${DLL}    ${dll}
    File Should Exist    ${DLL}

    Create File    ${DATA_FILE}
    ...    1|Kirja|Vanha kirja|Vanha tekija|2020${\n}
