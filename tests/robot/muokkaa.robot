
*** Settings ***
Library    Process
Library    OperatingSystem

Test Setup    Valmistele Testiymparisto

*** Variables ***
${TEST_ROOT}    ${OUTPUT DIR}${/}robot-test-run
${APP_DIR}      ${TEST_ROOT}${/}src${/}bin${/}Debug${/}net11.0
${DATA_DIR}     ${TEST_ROOT}${/}data
${DATA_FILE}    ${DATA_DIR}${/}lahteet.txt

*** Test Cases ***
Lahteen Nimen Muuttaminen Onnistuu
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

Tyhjat Kentat Sailyttavat Vanhat Tiedot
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

Virheellinen ID Ei Muuta Lahdetta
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

*** Keywords ***
Valmistele Testiymparisto
    ${dll}=    Normalize Path
    ...    ${CURDIR}${/}..${/}..${/}src${/}bin${/}Debug${/}net11.0${/}miniproji.dll
    Set Suite Variable    ${DLL}    ${dll}

    File Should Exist    ${DLL}

    Remove Directory    ${TEST_ROOT}    recursive
    Create Directory    ${APP_DIR}
    Create Directory    ${DATA_DIR}

    Create File    ${DATA_FILE}
    ...    1|Kirja|Vanha kirja|Vanha tekija|2020${\n}
