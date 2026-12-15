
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
Lahteen poistaminen onnistuu
    ${syote}=    Set Variable
    ...    P${\n}1${\n}
    ${tulos}=    Run Process
    ...    dotnet
    ...    ${DLL}
    ...    stdin=${syote}
    ...    cwd=${APP_DIR}

    Should Be Equal As Integers    ${tulos.rc}    0
    Should Contain    ${tulos.stdout}    Lähde poistettu

    ${sisalto}=    Get File    ${DATA_FILE}
    Should Not Contain    ${sisalto}    1|Kirja|Vanha kirja|Vanha tekija|2020
    Should Contain    ${sisalto}    2|Artikkeli|Toinen lahde|Toinen tekija|2021

Tyhja ID ei poista lahdetta
    ${syote}=    Set Variable
    ...    P${\n}${\n}
    ${tulos}=    Run Process
    ...    dotnet
    ...    ${DLL}
    ...    stdin=${syote}
    ...    cwd=${APP_DIR}

    Should Be Equal As Integers    ${tulos.rc}    0
    Should Contain    ${tulos.stdout}    Virheellinen syöte, mitään ei poistettu.

    ${sisalto}=    Get File    ${DATA_FILE}
    Should Contain    ${sisalto}    1|Kirja|Vanha kirja|Vanha tekija|2020
    Should Contain    ${sisalto}    2|Artikkeli|Toinen lahde|Toinen tekija|2021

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
    ...    1|Kirja|Vanha kirja|Vanha tekija|2020${\n}2|Artikkeli|Toinen lahde|Toinen tekija|2021${\n}
