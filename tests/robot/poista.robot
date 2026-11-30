
*** Settings ***
Library    Process
Library    OperatingSystem
Test Setup    Valmistele testiymparisto

*** Variables ***
${TEST_ROOT}    ${OUTPUT DIR}${/}robot-test-run
${APP_DIR}      ${TEST_ROOT}${/}src${/}bin${/}Debug${/}net11.0
${DATA_DIR}     ${TEST_ROOT}${/}data
${DATA_FILE}    ${DATA_DIR}${/}lahteet.txt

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
    ${dll}=    Normalize Path
    ...    ${CURDIR}${/}..${/}..${/}src${/}bin${/}Debug${/}net11.0${/}miniproji.dll
    Set Suite Variable    ${DLL}    ${dll}
    File Should Exist    ${DLL}

    Remove Directory    ${TEST_ROOT}    recursive
    Create Directory    ${APP_DIR}
    Create Directory    ${DATA_DIR}
    Create File    ${DATA_FILE}
    ...    1|Kirja|Vanha kirja|Vanha tekija|2020${\n}2|Artikkeli|Toinen lahde|Toinen tekija|2021${\n}
